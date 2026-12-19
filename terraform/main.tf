# Azure environment for the demo:
#   Customer API (App Service) --> Service Bus queue --> Azure Function --> Order DB
#   Order API (App Service)    --> Order DB
# Both APIs and the Function run as containers pulled from GitHub Container Registry.

locals {
  name     = "${var.prefix}-microservice-demo"
  registry = "https://ghcr.io"
  sql_base = "Server=tcp:${azurerm_mssql_server.sql.fully_qualified_domain_name},1433;User ID=sqladmin;Password=${var.sql_admin_password};Encrypt=True;"
}

resource "azurerm_resource_group" "rg" {
  name     = "rg-${local.name}"
  location = var.location
}

# ---------- Data: Azure SQL (one server, one database per service) ----------

resource "azurerm_mssql_server" "sql" {
  name                         = "${local.name}-sql"
  resource_group_name          = azurerm_resource_group.rg.name
  location                     = azurerm_resource_group.rg.location
  version                      = "12.0"
  administrator_login          = "sqladmin"
  administrator_login_password = var.sql_admin_password
  minimum_tls_version          = "1.2"
}

resource "azurerm_mssql_firewall_rule" "azure_services" {
  name             = "allow-azure-services"
  server_id        = azurerm_mssql_server.sql.id
  start_ip_address = "0.0.0.0"
  end_ip_address   = "0.0.0.0"
}

resource "azurerm_mssql_database" "customer" {
  name      = "Customer"
  server_id = azurerm_mssql_server.sql.id
  sku_name  = "Basic"
}

resource "azurerm_mssql_database" "order" {
  name      = "Order"
  server_id = azurerm_mssql_server.sql.id
  sku_name  = "Basic"
}

# ---------- Messaging: Service Bus ----------

resource "azurerm_servicebus_namespace" "bus" {
  name                = "${local.name}-bus"
  resource_group_name = azurerm_resource_group.rg.name
  location            = azurerm_resource_group.rg.location
  sku                 = "Basic"
}

resource "azurerm_servicebus_queue" "customer" {
  name         = "CustomerQueue"
  namespace_id = azurerm_servicebus_namespace.bus.id
}

# ---------- Compute: App Service plan, 2 web apps, 1 function app ----------

resource "azurerm_service_plan" "plan" {
  name                = "${local.name}-plan"
  resource_group_name = azurerm_resource_group.rg.name
  location            = azurerm_resource_group.rg.location
  os_type             = "Linux"
  sku_name            = "B1"
}

resource "azurerm_linux_web_app" "customer_api" {
  name                = "${local.name}-customer-api"
  resource_group_name = azurerm_resource_group.rg.name
  location            = azurerm_resource_group.rg.location
  service_plan_id     = azurerm_service_plan.plan.id
  https_only          = true

  site_config {
    health_check_path                 = "/health"
    health_check_eviction_time_in_min = 5
    application_stack {
      docker_image_name   = "${var.image_owner}/customer-api:${var.image_tag}"
      docker_registry_url = local.registry
    }
  }

  app_settings = {
    WEBSITES_PORT                       = "8080"
    ConnectionStrings__CustomerDatabase = "${local.sql_base}Database=Customer;"
    BaseServiceSettings__UserabbitMq    = "false"
    AzureServiceBus__ConnectionString   = azurerm_servicebus_namespace.bus.default_primary_connection_string
  }
}

resource "azurerm_linux_web_app" "order_api" {
  name                = "${local.name}-order-api"
  resource_group_name = azurerm_resource_group.rg.name
  location            = azurerm_resource_group.rg.location
  service_plan_id     = azurerm_service_plan.plan.id
  https_only          = true

  site_config {
    health_check_path                 = "/health"
    health_check_eviction_time_in_min = 5
    application_stack {
      docker_image_name   = "${var.image_owner}/order-api:${var.image_tag}"
      docker_registry_url = local.registry
    }
  }

  app_settings = {
    WEBSITES_PORT                    = "8080"
    ConnectionStrings__OrderDatabase = "${local.sql_base}Database=Order;"
    RabbitMq__Enabled                = "false" # in Azure, the Function handles customer updates
  }
}

resource "azurerm_storage_account" "functions" {
  name                     = substr(replace("${var.prefix}msdemofunc", "-", ""), 0, 24)
  resource_group_name      = azurerm_resource_group.rg.name
  location                 = azurerm_resource_group.rg.location
  account_tier             = "Standard"
  account_replication_type = "LRS"
  min_tls_version          = "TLS1_2"
}

resource "azurerm_linux_function_app" "order_function" {
  name                       = "${local.name}-order-function"
  resource_group_name        = azurerm_resource_group.rg.name
  location                   = azurerm_resource_group.rg.location
  service_plan_id            = azurerm_service_plan.plan.id
  storage_account_name       = azurerm_storage_account.functions.name
  storage_account_access_key = azurerm_storage_account.functions.primary_access_key
  https_only                 = true

  site_config {
    application_stack {
      docker {
        registry_url = local.registry
        image_name   = "${var.image_owner}/order-function"
        image_tag    = var.image_tag
      }
    }
  }

  app_settings = {
    QueueConnectionString    = azurerm_servicebus_namespace.bus.default_primary_connection_string
    DatabaseConnectionString = "${local.sql_base}Database=Order;"
  }
}
