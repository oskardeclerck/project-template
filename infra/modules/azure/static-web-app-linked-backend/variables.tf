variable "name" {
  description = "The name of the Static Web App Linked Backend."
  type        = string
}

variable "parent_id" {
  description = "The ID of the parent Static Web App."
  type        = string
}

variable "backend_resource_id" {
  description = "The ID of the App Service to link to the parent Static Web App."
  type        = string
}

variable "region" {
  description = "The region where the Static Web App Linked Backend and its associated resources will be created in."
  type        = string
}
