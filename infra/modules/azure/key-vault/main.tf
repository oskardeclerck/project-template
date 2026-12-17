data "azurerm_client_config" "current" {}

resource "azurerm_user_assigned_identity" "secret_reader" {
  name                = var.secret_reader_user_assigned_identity_name
  resource_group_name = var.resource_group_name
  location            = var.location
  tags                = var.tags
}

resource "azurerm_key_vault" "this" {
  name                       = "${var.name_prefix}-${substr(replace(azurerm_user_assigned_identity.secret_reader.principal_id, "-", ""), 0, 10)}"
  resource_group_name        = var.resource_group_name
  location                   = var.location
  tenant_id                  = data.azurerm_client_config.current.tenant_id
  sku_name                   = var.sku_name
  rbac_authorization_enabled = false
  soft_delete_retention_days = var.soft_delete_retention_days
  tags                       = var.tags

  access_policy {
    tenant_id          = data.azurerm_client_config.current.tenant_id
    object_id          = coalesce(var.deployment_principal_object_id, data.azurerm_client_config.current.object_id)
    secret_permissions = ["Get", "Set", "Delete"]
  }

  access_policy {
    tenant_id          = data.azurerm_client_config.current.tenant_id
    object_id          = azurerm_user_assigned_identity.secret_reader.principal_id
    secret_permissions = ["Get"]
  }
}

resource "azurerm_key_vault_secret" "postgresql_flexible_server_administrator_password" {
  name             = var.postgresql_flexible_server_administrator_password_key_vault_secret_name
  key_vault_id     = azurerm_key_vault.this.id
  value_wo         = var.postgresql_flexible_server_administrator_password_key_vault_secret_value_wo
  value_wo_version = var.postgresql_flexible_server_administrator_password_key_vault_secret_value_wo_version
  tags             = var.tags
}
