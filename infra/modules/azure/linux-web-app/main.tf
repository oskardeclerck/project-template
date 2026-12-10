resource "azurerm_service_plan" "this" {
  name                = var.service_plan_name
  resource_group_name = var.resource_group_name
  location            = var.location
  os_type             = "Linux"
  sku_name            = var.service_plan_sku_name
  tags                = var.tags
}

resource "azurerm_linux_web_app" "this" {
  name                            = var.name
  resource_group_name             = var.resource_group_name
  location                        = var.location
  service_plan_id                 = azurerm_service_plan.this.id
  https_only                      = true
  virtual_network_subnet_id       = var.virtual_network_subnet_id
  key_vault_reference_identity_id = var.key_vault_reference_identity_id
  app_settings                    = var.app_settings
  tags                            = var.tags

  identity {
    type         = "UserAssigned"
    identity_ids = [var.key_vault_reference_identity_id]
  }

  site_config {
    always_on               = true
    minimum_tls_version     = "1.2"
    scm_minimum_tls_version = "1.2"
    ftps_state              = "Disabled"

    application_stack {
      dotnet_version = var.dotnet_version
    }
  }

  lifecycle {
    ignore_changes = [auth_settings, auth_settings_v2]
  }
}
