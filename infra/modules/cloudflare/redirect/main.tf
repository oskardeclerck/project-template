resource "cloudflare_ruleset" "this" {
  zone_id     = var.zone_id
  name        = "Redirect"
  description = "Redirect requests from the source hostname to the target hostname."
  kind        = "zone"
  phase       = "http_request_dynamic_redirect"

  rules = [
    {
      ref         = "redirect-${var.source_hostname}-to-${var.target_hostname}"
      description = "Redirect ${var.source_hostname} to ${var.target_hostname}."
      expression  = "(http.host eq ${jsonencode(var.source_hostname)})"
      action      = "redirect"
      enabled     = true

      action_parameters = {
        from_value = {
          status_code           = 301
          preserve_query_string = true

          target_url = {
            expression = "concat(${jsonencode("https://${var.target_hostname}")}, http.request.uri.path)"
          }
        }
      }
    }
  ]
}
