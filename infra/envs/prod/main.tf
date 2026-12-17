data "cloudflare_zone" "production" {
  zone_id = var.cloudflare_zone_id
}

locals {
  cloudflare_hostname = "${var.cloudflare_subdomain_name}.${data.cloudflare_zone.production.name}"
}

module "azure_static_web_app" {
  source = "../../modules/azure/static-web-app"

  resource_group_name = var.azure_resource_group_name
  location            = var.azure_location
  tags                = var.azure_tags
  name                = var.azure_static_web_app_name
  sku_tier            = var.azure_static_web_app_sku_tier
  sku_size            = var.azure_static_web_app_sku_size
}

data "azapi_resource" "azure_static_web_app" {
  type                   = "Microsoft.Web/staticSites@2025-03-01"
  resource_id            = module.azure_static_web_app.id
  response_export_values = ["properties.defaultHostname"]
}

module "azure_virtual_network" {
  source = "../../modules/azure/virtual-network"

  resource_group_name              = var.azure_resource_group_name
  location                         = var.azure_location
  tags                             = var.azure_tags
  name                             = var.azure_virtual_network_name
  address_space                    = var.azure_virtual_network_address_space
  web_app_subnet_name              = var.azure_virtual_network_web_app_subnet_name
  web_app_subnet_address_prefix    = var.azure_virtual_network_web_app_subnet_address_prefix
  postgresql_subnet_name           = var.azure_virtual_network_postgresql_subnet_name
  postgresql_subnet_address_prefix = var.azure_virtual_network_postgresql_subnet_address_prefix
  postgresql_private_dns_zone_name = var.azure_virtual_network_postgresql_private_dns_zone_name
}

module "azure_postgresql_flexible_server" {
  source = "../../modules/azure/postgresql-flexible-server"

  resource_group_name               = var.azure_resource_group_name
  location                          = var.azure_location
  tags                              = var.azure_tags
  name                              = var.azure_postgresql_flexible_server_name
  postgresql_version                = var.azure_postgresql_flexible_server_postgresql_version
  sku_name                          = var.azure_postgresql_flexible_server_sku_name
  storage_mb                        = var.azure_postgresql_flexible_server_storage_mb
  backup_retention_days             = var.azure_postgresql_flexible_server_backup_retention_days
  database_name                     = var.azure_postgresql_flexible_server_database_name
  administrator_login               = var.azure_postgresql_flexible_server_administrator_login
  administrator_password_wo         = var.azure_postgresql_flexible_server_administrator_password_wo
  administrator_password_wo_version = var.azure_postgresql_flexible_server_administrator_password_wo_version
  delegated_subnet_id               = module.azure_virtual_network.postgresql_subnet_id
  private_dns_zone_id               = module.azure_virtual_network.postgresql_private_dns_zone_id
}

module "azure_key_vault" {
  source = "../../modules/azure/key-vault"

  deployment_principal_object_id                                                      = var.azure_deployment_principal_object_id
  resource_group_name                                                                 = var.azure_resource_group_name
  location                                                                            = var.azure_location
  tags                                                                                = var.azure_tags
  secret_reader_user_assigned_identity_name                                           = var.azure_key_vault_secret_reader_user_assigned_identity_name
  name_prefix                                                                         = var.azure_key_vault_name_prefix
  sku_name                                                                            = var.azure_key_vault_sku_name
  soft_delete_retention_days                                                          = var.azure_key_vault_soft_delete_retention_days
  postgresql_flexible_server_administrator_password_key_vault_secret_name             = var.azure_key_vault_postgresql_flexible_server_administrator_password_key_vault_secret_name
  postgresql_flexible_server_administrator_password_key_vault_secret_value_wo         = var.azure_postgresql_flexible_server_administrator_password_wo
  postgresql_flexible_server_administrator_password_key_vault_secret_value_wo_version = var.azure_postgresql_flexible_server_administrator_password_wo_version
}

module "azure_linux_web_app" {
  source = "../../modules/azure/linux-web-app"

  resource_group_name             = var.azure_resource_group_name
  location                        = var.azure_location
  tags                            = var.azure_tags
  service_plan_name               = var.azure_linux_web_app_service_plan_name
  service_plan_sku_name           = var.azure_linux_web_app_service_plan_sku_name
  name                            = var.azure_linux_web_app_name
  virtual_network_subnet_id       = module.azure_virtual_network.web_app_subnet_id
  key_vault_reference_identity_id = module.azure_key_vault.secret_reader_user_assigned_identity_id
  app_settings = {
    ASPNETCORE_ENVIRONMENT     = "Production"
    Database__Provider         = "PostgreSQL"
    Database__ConnectionString = "Host=${module.azure_postgresql_flexible_server.fqdn};Database=${module.azure_postgresql_flexible_server.database_name};Username={username};Password='{password}';SSL Mode=VerifyFull"
    Database__Username         = var.azure_postgresql_flexible_server_administrator_login
    Database__Password         = "@Microsoft.KeyVault(SecretUri=${module.azure_key_vault.postgresql_flexible_server_administrator_password_key_vault_secret_versionless_id})"
  }
  dotnet_version = var.azure_linux_web_app_dotnet_version
}

module "azure_static_web_app_linked_backend" {
  source = "../../modules/azure/static-web-app-linked-backend"

  name                = module.azure_linux_web_app.name
  parent_id           = module.azure_static_web_app.id
  backend_resource_id = module.azure_linux_web_app.id
  region              = var.azure_location
}

module "cloudflare_dns_record_www_hostname" {
  source = "../../modules/cloudflare/dns-record"

  zone_id = var.cloudflare_zone_id
  name    = "www.${local.cloudflare_hostname}"
  type    = "CNAME"
  content = data.azapi_resource.azure_static_web_app.output.properties.defaultHostname
  ttl     = 1
  proxied = false
}

module "cloudflare_redirect_hostname_to_www_hostname" {
  source = "../../modules/cloudflare/redirect"

  zone_id         = var.cloudflare_zone_id
  source_hostname = local.cloudflare_hostname
  target_hostname = "www.${local.cloudflare_hostname}"
}

module "cloudflare_dns_record_hostname" {
  depends_on = [module.cloudflare_redirect_hostname_to_www_hostname]

  source = "../../modules/cloudflare/dns-record"

  zone_id = var.cloudflare_zone_id
  name    = local.cloudflare_hostname
  type    = "A"
  content = "192.0.2.1"
  ttl     = 1
  proxied = true
}

module "azure_static_web_app_custom_domain" {
  depends_on = [module.cloudflare_dns_record_www_hostname]

  source = "../../modules/azure/static-web-app-custom-domain"

  time_sleep_duration = "90s"
  static_web_app_id   = module.azure_static_web_app.id
  domain_name         = "www.${local.cloudflare_hostname}"
  validation_type     = "cname-delegation"
}
