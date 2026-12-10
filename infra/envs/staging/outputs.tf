output "azure_static_web_app_default_host_name" {
  description = "The default host name of the Azure Static Web App."
  value       = module.azure_static_web_app.default_host_name
}

output "azure_static_web_app_api_key" {
  description = "The API key of the Azure Static Web App."
  value       = module.azure_static_web_app.api_key
  sensitive   = true
}

output "azure_linux_web_app_name" {
  description = "The name of the Azure Linux Web App."
  value       = module.azure_linux_web_app.name
}
