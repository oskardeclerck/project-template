variable "zone_id" {
  description = "The zone ID of the domain."
  type        = string
}

variable "name" {
  description = "The name of the DNS record."
  type        = string
}

variable "type" {
  description = "The type of the DNS record."
  type        = string
}

variable "content" {
  description = "The content of the DNS record."
  type        = string
}

variable "ttl" {
  description = "The TTL of the DNS record."
  type        = number
}

variable "proxied" {
  description = "Whether the DNS record is proxied or not."
  type        = bool
}

variable "tags" {
  description = "The tags of the DNS record (name:value)."
  type        = set(string)
  default     = null
}
