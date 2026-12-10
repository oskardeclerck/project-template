azure_resource_group_name = "project-template-staging-rg"
azure_location            = "westeurope"
azure_tags = {
  project     = "project-template"
  environment = "staging"
  managed_by  = "terraform"
}

azure_static_web_app_name     = "project-template-staging-swa"
azure_static_web_app_sku_tier = "Standard"
azure_static_web_app_sku_size = "Standard"

azure_virtual_network_name                             = "project-template-staging-vn"
azure_virtual_network_address_space                    = "10.10.0.0/16"
azure_virtual_network_web_app_subnet_name              = "web-app"
azure_virtual_network_web_app_subnet_address_prefix    = "10.10.1.0/26"
azure_virtual_network_postgresql_subnet_name           = "postgresql"
azure_virtual_network_postgresql_subnet_address_prefix = "10.10.2.0/27"
azure_virtual_network_postgresql_private_dns_zone_name = "staging.postgres.database.azure.com"

azure_postgresql_flexible_server_name                              = "project-template-staging-pfs"
azure_postgresql_flexible_server_postgresql_version                = "18"
azure_postgresql_flexible_server_sku_name                          = "B_Standard_B1ms"
azure_postgresql_flexible_server_storage_mb                        = 32768
azure_postgresql_flexible_server_backup_retention_days             = 7
azure_postgresql_flexible_server_database_name                     = "project_template_staging"
azure_postgresql_flexible_server_administrator_login               = "project_template_admin"
azure_postgresql_flexible_server_administrator_password_wo_version = 1

azure_key_vault_secret_reader_user_assigned_identity_name                               = "project-template-staging-kv-secret-reader"
azure_key_vault_name_prefix                                                             = "pt-staging-kv"
azure_key_vault_sku_name                                                                = "standard"
azure_key_vault_soft_delete_retention_days                                              = 7
azure_key_vault_postgresql_flexible_server_administrator_password_key_vault_secret_name = "postgresql-flexible-server-administrator-password"

azure_linux_web_app_service_plan_name     = "project-template-staging-sp"
azure_linux_web_app_service_plan_sku_name = "B1"
azure_linux_web_app_name                  = "project-template-staging-lwa"
azure_linux_web_app_dotnet_version        = "10.0"
