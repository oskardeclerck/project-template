variable "azure_deployment_principal_object_id" {
  description = "The deployment service principal object ID when planning with a separate identity."
  type        = string
  default     = null
}

variable "azure_resource_group_name" {
  description = "The existing Azure Resource Group where the Azure resources will be created in."
  type        = string
  nullable    = false
}

variable "azure_location" {
  description = "The region where the Azure resources will be created in."
  type        = string
  nullable    = false
}

variable "azure_tags" {
  description = "The tags of the Azure resources."
  type        = map(string)
  nullable    = false
}

variable "azure_static_web_app_name" {
  description = "The name of the Azure Static Web App."
  type        = string
  nullable    = false
}

variable "azure_static_web_app_sku_tier" {
  description = "The SKU tier of the Azure Static Web App"
  type        = string
  nullable    = false
}

variable "azure_static_web_app_sku_size" {
  description = "The SKU size of the Azure Static Web App."
  type        = string
  nullable    = false
}

variable "azure_virtual_network_name" {
  description = "The name of the Azure Virtual Network."
  type        = string
  nullable    = false
}

variable "azure_virtual_network_address_space" {
  description = "The address space of the Azure Virtual Network."
  type        = string
  nullable    = false
}

variable "azure_virtual_network_web_app_subnet_name" {
  description = "The name of the web app Azure Virtual Network subnet."
  type        = string
  nullable    = false
}

variable "azure_virtual_network_web_app_subnet_address_prefix" {
  description = "The subnet address prefix of the web app Azure Virtual Network subnet."
  type        = string
  nullable    = false
}

variable "azure_virtual_network_postgresql_subnet_name" {
  description = "The name of the postgresql Azure Virtual Network subnet."
  type        = string
  nullable    = false
}

variable "azure_virtual_network_postgresql_subnet_address_prefix" {
  description = "The subnet address prefix of the postgresql Azure Virtual Network subnet."
  type        = string
  nullable    = false
}

variable "azure_virtual_network_postgresql_private_dns_zone_name" {
  description = "The name of the postgresql private DNS zone in the Azure Virtual Network."
  type        = string
  nullable    = false
}

variable "azure_postgresql_flexible_server_name" {
  description = "The name of the Azure PostgreSQL Flexible Server."
  type        = string
  nullable    = false
}

variable "azure_postgresql_flexible_server_postgresql_version" {
  description = "The postgresql version of the Azure PostgreSQL Flexible Server."
  type        = string
  nullable    = false
}

variable "azure_postgresql_flexible_server_sku_name" {
  description = "The SKU name of the Azure PostgreSQL Flexible Server."
  type        = string
  nullable    = false
}

variable "azure_postgresql_flexible_server_storage_mb" {
  description = "The storage (in mb) of the Azure PostgreSQL Flexible Server."
  type        = number
  nullable    = false
}

variable "azure_postgresql_flexible_server_backup_retention_days" {
  description = "The number of backup retention days for the Azure PostgreSQL Flexible Server."
  type        = number
  nullable    = false
}

variable "azure_postgresql_flexible_server_database_name" {
  description = "The database name of the Azure PostgreSQL Flexible Server."
  type        = string
  nullable    = false
}

variable "azure_postgresql_flexible_server_administrator_login" {
  description = "The administrator login of the Azure PostgreSQL Flexible Server."
  type        = string
  nullable    = false
}

variable "azure_postgresql_flexible_server_administrator_password_wo" {
  description = "The write-only administrator password of the Azure PostgreSQL Flexible Server."
  type        = string
  sensitive   = true
  ephemeral   = true
  nullable    = false
}

variable "azure_postgresql_flexible_server_administrator_password_wo_version" {
  description = "The write-only version used to notify Terraform that the password of the Azure PostgreSQL Flexible Server has been changed."
  type        = number
  nullable    = false
}

variable "azure_key_vault_secret_reader_user_assigned_identity_name" {
  description = "The name of the Azure User Assigned Identity that is allowed to read secrets from the Azure Key Vault."
  type        = string
  nullable    = false
}

variable "azure_key_vault_name_prefix" {
  description = "The name prefix of the Azure Key Vault."
  type        = string
  nullable    = false
}

variable "azure_key_vault_sku_name" {
  description = "The SKU name of the Azure Key Vault."
  type        = string
  nullable    = false
}

variable "azure_key_vault_soft_delete_retention_days" {
  description = "The number of retention days for the Azure Key Vault after it is soft-deleted."
  type        = number
  nullable    = false
}

variable "azure_key_vault_postgresql_flexible_server_administrator_password_key_vault_secret_name" {
  description = "The name of the Azure Key Vault secret that will store the administrator password of the Azure PostgreSQL Flexible Server."
  type        = string
  nullable    = false
}

variable "azure_linux_web_app_service_plan_name" {
  description = "The name of the Azure Service Plan."
  type        = string
  nullable    = false
}

variable "azure_linux_web_app_service_plan_sku_name" {
  description = "The SKU name of the Azure Service Plan."
  type        = string
  nullable    = false
}

variable "azure_linux_web_app_name" {
  description = "The name of the Azure Linux Web App."
  type        = string
  nullable    = false
}

variable "azure_linux_web_app_dotnet_version" {
  description = "The .NET version of the Azure Linux Web App."
  type        = string
  nullable    = false
}

variable "cloudflare_api_token" {
  description = "The API token to authenticate with Cloudflare."
  type        = string
  sensitive   = true
  ephemeral   = true
  nullable    = false
}

variable "cloudflare_zone_id" {
  description = "The zone ID of the domain in Cloudflare."
  type        = string
  nullable    = false
}

variable "cloudflare_subdomain_name" {
  description = "The subdomain name in Cloudflare."
  type        = string
  nullable    = false
}
