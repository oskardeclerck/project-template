output "web_app_subnet_id" {
  description = "The ID of the web app Virtual Network subnet."
  value       = azurerm_subnet.web_app.id
}

output "postgresql_subnet_id" {
  description = "The ID of the postgresql Virtual Network subnet."
  value       = azurerm_subnet.postgresql.id
}

output "postgresql_private_dns_zone_id" {
  description = "The ID of the postgresql private DNS zone in the Virtual Network."
  value       = azurerm_private_dns_zone.postgresql.id
  depends_on  = [azurerm_private_dns_zone_virtual_network_link.postgresql]
}
