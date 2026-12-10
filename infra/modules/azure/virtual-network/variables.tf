variable "resource_group_name" {
  description = "The existing Resource Group where the Virtual Network and its associated resources will be created in."
  type        = string
}

variable "location" {
  description = "The region where the Virtual Network and its associated resources will be created in."
  type        = string
}

variable "tags" {
  description = "The tags of the Virtual Network and its associated resources."
  type        = map(string)
  default     = {}
}

variable "name" {
  description = "The name of the Virtual Network."
  type        = string
}

variable "address_space" {
  description = "The address space of the Virtual Network."
  type        = string
}

variable "web_app_subnet_name" {
  description = "The name of the web app Virtual Network subnet."
  type        = string
}

variable "web_app_subnet_address_prefix" {
  description = "The address prefix of the web app Virtual Network subnet."
  type        = string
}

variable "postgresql_subnet_name" {
  description = "The name of the postgresql Virtual Network subnet."
  type        = string
}

variable "postgresql_subnet_address_prefix" {
  description = "The address prefix of the postgresql Virtual Network subnet."
  type        = string
}

variable "postgresql_private_dns_zone_name" {
  description = "The name of the postgresql private DNS zone in the Virtual Network."
  type        = string
}