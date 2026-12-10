variable "resource_group_name" {
  description = "The existing Resource Group where the Azure Linux Web App and its associated resources will be created in."
  type        = string
}

variable "location" {
  description = "The region where the Azure Linux Web App and its associated resources will be created in."
  type        = string
}

variable "tags" {
  description = "The tags of the Azure Linux Web App and its associated resources."
  type        = map(string)
  default     = {}
}

variable "service_plan_name" {
  description = "The name of the Service Plan."
  type        = string
}

variable "service_plan_sku_name" {
  description = "The SKU name of the Service Plan."
  type        = string
}

variable "name" {
  description = "The name of the Linux Web App."
  type        = string
}

variable "virtual_network_subnet_id" {
  description = "The ID of the web app Virtual Network subnet where the Linux Web App will be deployed in."
  type        = string
}

variable "key_vault_reference_identity_id" {
  description = "The ID of the User Assigned Identity that is allowed to read secrets from the Key Vault."
  type        = string
}

variable "app_settings" {
  description = "The app settings of the Linux Web App."
  type        = map(string)
}

variable "dotnet_version" {
  description = "The .NET version of the Linux Web App."
  type        = string
}
