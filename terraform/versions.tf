terraform {
  required_version = ">= 1.9"

  required_providers {
    azurerm = {
      source  = "hashicorp/azurerm"
      version = "~> 5.16"
    }
  }

  # Remote state in Azure Storage. Settings are passed at init time:
  # terraform init -backend-config="storage_account_name=..." -backend-config="container_name=tfstate" -backend-config="key=microservice-demo.tfstate"
  backend "azurerm" {}
}

# Authentication comes from ARM_CLIENT_ID / ARM_CLIENT_SECRET / ARM_TENANT_ID / ARM_SUBSCRIPTION_ID env vars.
provider "azurerm" {
  features {}
}
