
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
  name     = "rg-itsm-devops"
  location = "East US"
}

resource "azurerm_virtual_network" "itsm" {
  name                = "vnet-itsm-devops"
  address_space       = ["10.10.0.0/16"]
  location            = azurerm_resource_group.itsm.location
  resource_group_name = azurerm_resource_group.itsm.name
}

resource "azurerm_subnet" "aks" {
  name                 = "snet-aks"
  resource_group_name  = azurerm_resource_group.itsm.name
  virtual_network_name = azurerm_virtual_network.itsm.name
  address_prefixes     = ["10.10.1.0/24"]
}

resource "azurerm_container_registry" "itsm" {
  name                = "itsmdevopsacr2026"
  resource_group_name = azurerm_resource_group.itsm.name
  location            = azurerm_resource_group.itsm.location
  sku                 = "Basic"
  admin_enabled       = false
}

resource "azurerm_storage_account" "itsm" {
  name                     = "itsmdevopsstorage2026"
  resource_group_name      = azurerm_resource_group.itsm.name
  location                 = azurerm_resource_group.itsm.location
  account_tier             = "Standard"
  account_replication_type = "LRS"
}
