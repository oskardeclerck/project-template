variable "deployment_principal_object_id" {
  description = "The principal object ID granted deployment access to Key Vault. Defaults to the authenticated deployment identity."
  type        = string
  default     = null
}

variable "resource_group_name" {
  description = "The existing Resource Group where Key Vault and its associated resources will be created in."
  type        = string
}

variable "location" {
  description = "The region where the Key Vault and its associated resources will be created in."
  type        = string
}

variable "tags" {
  description = "The tags of the Key Vault and its associated resources."
  type        = map(string)
  default     = {}
}

variable "secret_reader_user_assigned_identity_name" {
  description = "The name of the User Assigned Identity that is allowed to read secrets from the Key Vault."
  type        = string
}

variable "name_prefix" {
  description = "The name prefix of the Key Vault."
  type        = string
}

variable "sku_name" {
  description = "The SKU name of the Key Vault."
  type        = string
}

variable "soft_delete_retention_days" {
  description = "The number of retention days for the Key Vault after it is soft-deleted."
  type        = number
}

variable "postgresql_flexible_server_administrator_password_key_vault_secret_name" {
  description = "The name of the Key Vault secret that will store the administrator password of the PostgreSQL Flexible Server."
  type        = string
}


variable "postgresql_flexible_server_administrator_password_key_vault_secret_value_wo" {
  description = "The write-only value of the Key Vault secret that will store the administrator password of the PostgreSQL Flexible Server."
  type        = string
  sensitive   = true
  ephemeral   = true
}

variable "postgresql_flexible_server_administrator_password_key_vault_secret_value_wo_version" {
  description = "The write-only version of the Key Vault secret that will store the administrator password of the PostgreSQL Flexible Server."
  type        = number
}
