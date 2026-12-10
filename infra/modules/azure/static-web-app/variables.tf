variable "resource_group_name" {
  description = "The existing Resource Group where the Static Web App and its associated resources will be created in."
  type        = string
}

variable "location" {
  description = "The region where the Static Web App and its associated resources will be created in."
  type        = string
}

variable "tags" {
  description = "The tags of the Static Web App and its associated resources."
  type        = map(string)
  default     = {}
}

variable "name" {
  description = "The name of the Static Web App."
  type        = string
}

variable "sku_tier" {
  description = "The SKU tier of the Static Web App"
  type        = string
}

variable "sku_size" {
  description = "The SKU size of the Static Web App."
  type        = string
}