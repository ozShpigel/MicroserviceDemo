output "customer_api_url" {
  value = "https://${azurerm_linux_web_app.customer_api.default_hostname}/swagger"
}

output "order_api_url" {
  value = "https://${azurerm_linux_web_app.order_api.default_hostname}/swagger"
}
