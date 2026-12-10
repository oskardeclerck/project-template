variable "time_sleep_duration" {
  description = "The duration to wait before creating the Static Web App Custom Domain."
  type        = string
}

variable "static_web_app_id" {
  description = "The ID of the Static Web App."
  type        = string
}

variable "domain_name" {
  description = "The domain name of the Static Web App Custom Domain."
  type        = string
}

variable "validation_type" {
  description = "The validation type of the Static Web App Custom Domain."
  type        = string
}
