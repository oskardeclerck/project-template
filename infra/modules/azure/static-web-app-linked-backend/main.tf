resource "azapi_resource" "this" {
  type      = "Microsoft.Web/staticSites/linkedBackends@2025-03-01"
  name      = var.name
  parent_id = var.parent_id

  body = {
    properties = {
      backendResourceId = var.backend_resource_id
      region            = var.region
    }
  }
}
