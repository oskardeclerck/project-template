output "id" {
  description = "The ID of the Linux Web App."
  value       = azurerm_linux_web_app.this.id
}

output "name" {
  description = "The name of the Linux Web App."
  value       = azurerm_linux_web_app.this.name
}
