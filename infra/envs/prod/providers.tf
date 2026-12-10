provider "azurerm" {
  features {
    key_vault {
      purge_soft_delete_on_destroy          = false
      purge_soft_deleted_secrets_on_destroy = false
    }
  }

  resource_provider_registrations = "none"
}

provider "azapi" {
  skip_provider_registration = true
}

provider "cloudflare" {
  api_token = var.cloudflare_api_token
}
