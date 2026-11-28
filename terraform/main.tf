terraform {
  required_version = ">= 1.6"
  required_providers {
    azurerm = {
      source = "hashicorp/azurerm"
      version = "~> 4.0"
    }
  }
}
provider "azurerm" {
  features {}
}
variable "prefix" { type = string }
variable "location" {
  type = string
  default = "uksouth"
}
resource "azurerm_resource_group" "retail" {
  name = "${var.prefix}-rg"
  location = var.location
}
resource "azurerm_container_registry" "retail" {
  name = var.prefix
  resource_group_name = azurerm_resource_group.retail.name
  location = azurerm_resource_group.retail.location
  sku = "Basic"
  admin_enabled = false
}
resource "azurerm_log_analytics_workspace" "retail" {
  name = "${var.prefix}-logs"
  location = azurerm_resource_group.retail.location
  resource_group_name = azurerm_resource_group.retail.name
  sku = "PerGB2018"
  retention_in_days = 30
}
resource "azurerm_container_app_environment" "retail" {
  name = "${var.prefix}-env"
  location = azurerm_resource_group.retail.location
  resource_group_name = azurerm_resource_group.retail.name
  log_analytics_workspace_id = azurerm_log_analytics_workspace.retail.id
}
resource "azurerm_user_assigned_identity" "retail" {
  name = "${var.prefix}-identity"
  location = azurerm_resource_group.retail.location
  resource_group_name = azurerm_resource_group.retail.name
}
resource "azurerm_role_assignment" "pull" {
  scope = azurerm_container_registry.retail.id
  role_definition_name = "AcrPull"
  principal_id = azurerm_user_assigned_identity.retail.principal_id
}
output "registry" { value = azurerm_container_registry.retail.login_server }
output "environment_id" { value = azurerm_container_app_environment.retail.id }
