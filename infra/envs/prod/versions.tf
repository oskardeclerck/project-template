terraform {
  required_version = "~> 1.17.2"

  required_providers {
    azurerm = {
      source  = "hashicorp/azurerm"
      version = "~> 5.15.0"
    }

    azapi = {
      source  = "Azure/azapi"
      version = "~> 2.14.0"
    }

    cloudflare = {
      source  = "cloudflare/cloudflare"
      version = "~> 5.29.0"
    }

    time = {
      source  = "hashicorp/time"
      version = "~> 0.14.2"
    }
  }
}
