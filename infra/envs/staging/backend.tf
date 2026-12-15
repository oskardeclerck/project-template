terraform {
  backend "azurerm" {
    use_oidc             = true
    use_azuread_auth     = true
    resource_group_name  = "project-template-shared-rg"
    storage_account_name = "projecttemplatetfstate"
    container_name       = "tfstate"
    key                  = "staging.tfstate"
  }
}
