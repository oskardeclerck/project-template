resource "time_sleep" "this" {
  create_duration = var.time_sleep_duration
}

resource "azurerm_static_web_app_custom_domain" "this" {
  depends_on = [time_sleep.this]

  static_web_app_id = var.static_web_app_id
  domain_name       = var.domain_name
  validation_type   = var.validation_type
}
