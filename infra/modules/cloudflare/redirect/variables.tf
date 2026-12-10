variable "zone_id" {
  description = "The zone ID of the domain."
  type        = string
  nullable    = false
}

variable "source_hostname" {
  description = "The source hostname to redirect from."
  type        = string
  nullable    = false
}

variable "target_hostname" {
  description = "The target hostname to redirect to."
  type        = string
  nullable    = false
}
