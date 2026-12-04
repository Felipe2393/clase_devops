
output "resource_group_name" {
  description = "Grupo de recursos del proyecto"
  value       = azurerm_resource_group.itsm.name
}

output "acr_login_server" {
  description = "Direccion del registro de contenedores"
  value       = azurerm_container_registry.itsm.login_server
}

output "postgres_server_fqdn" {
  description = "Direccion del servidor PostgreSQL"
  value       = azurerm_postgresql_flexible_server.itsm.fqdn
}

output "postgres_database_name" {
  description = "Nombre de la base de datos"
  value       = azurerm_postgresql_flexible_server_database.itsm.name
}