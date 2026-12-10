variable "resource_group_name" {
  description = "The existing Resource Group where the PostgreSQL Flexible Server and its associated resources will be created in."
  type        = string
}

variable "location" {
  description = "The region where the PostgreSQL Flexible Server and its associated resources will be created in."
  type        = string
}

variable "tags" {
  description = "The tags of the PostgreSQL Flexible Server and its associated resources."
  type        = map(string)
  default     = {}
}

variable "name" {
  description = "The name of the PostgreSQL Flexible Server."
  type        = string
}

variable "postgresql_version" {
  description = "The postgresql version of the PostgreSQL Flexible Server."
  type        = string
}

variable "sku_name" {
  description = "The SKU name of the PostgreSQL Flexible Server."
  type        = string
}

variable "storage_mb" {
  description = "The storage (in mb) of the PostgreSQL Flexible Server."
  type        = number
}

variable "backup_retention_days" {
  description = "The number of backup retention days for the PostgreSQL Flexible Server."
  type        = number
}

variable "database_name" {
  description = "The database name of the PostgreSQL Flexible Server."
  type        = string
}

variable "administrator_login" {
  description = "The administrator login of the PostgreSQL Flexible Server."
  type        = string
}

variable "administrator_password_wo" {
  description = "The write-only administrator password of the PostgreSQL Flexible Server."
  type        = string
  sensitive   = true
  ephemeral   = true
}

variable "administrator_password_wo_version" {
  description = "The write-only version used to notify Terraform that the password of the PostgreSQL Flexible Server has been changed."
  type        = number
}

variable "delegated_subnet_id" {
  description = "The ID of the delegated postgresql Virtual Network subnet where the PostgreSQL Flexible Server will be deployed in."
  type        = string
}

variable "private_dns_zone_id" {
  description = "The ID of the postgresql private DNS zone in the Virtual Network where the PostgreSQL Flexible Server will have a record in."
  type        = string
}
