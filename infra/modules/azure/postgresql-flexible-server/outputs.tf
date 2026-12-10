output "fqdn" {
  description = "The fully qualified domain name of the PostgreSQL Flexible Server."
  value       = azurerm_postgresql_flexible_server.this.fqdn
}

output "database_name" {
  description = "The database name of the PostgreSQL Flexible Server."
  value       = azurerm_postgresql_flexible_server_database.this.name
}
