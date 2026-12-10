output "postgresql_flexible_server_administrator_password_key_vault_secret_versionless_id" {
  description = "The versionless ID of the Key Vault secret that stores the administrator password of the PostgreSQL Flexible Server."
  value       = azurerm_key_vault_secret.postgresql_flexible_server_administrator_password.versionless_id
}

output "secret_reader_user_assigned_identity_id" {
  description = "The ID of the User Assigned Identity that is allowed to read secrets from the Key Vault."
  value       = azurerm_user_assigned_identity.secret_reader.id
}
