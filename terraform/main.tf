
terraform {
  required_version = ">= 1.5.0"

  required_providers {
    azurerm = {
      source  = "hashicorp/azurerm"
      version = "~> 4.0"
    }
  }
}

provider "azurerm" {
  features {}
}

resource "azurerm_resource_group" "itsm" {
  name     = var.resource_group_name
  location = var.location
}

resource "azurerm_container_registry" "itsm" {
  name                = var.acr_name
  resource_group_name = azurerm_resource_group.itsm.name
  location            = azurerm_resource_group.itsm.location
  sku                 = "Basic"
  admin_enabled       = false
}

resource "azurerm_postgresql_flexible_server" "itsm" {
  name                          = var.postgres_server_name
  resource_group_name           = azurerm_resource_group.itsm.name
  location                      = azurerm_resource_group.itsm.location
  version                       = "17"
  administrator_login           = var.postgres_admin_login
  administrator_password        = var.postgres_admin_password
  sku_name                      = "B_Standard_B1ms"
  storage_mb                    = 32768
  backup_retention_days         = 7
  geo_redundant_backup_enabled  = false
  public_network_access_enabled = true

  authentication {
    active_directory_auth_enabled = false
    password_auth_enabled         = true
  }
}

resource "azurerm_postgresql_flexible_server_database" "itsm" {
  name      = var.postgres_database_name
  server_id = azurerm_postgresql_flexible_server.itsm.id
  charset   = "UTF8"
  collation = "en_US.utf8"
}
