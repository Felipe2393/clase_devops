
variable "location" {
  description = "Region de Azure"
  type        = string
  default     = "Central US"
}

variable "resource_group_name" {
  description = "Grupo de recursos del proyecto"
  type        = string
  default     = "rg-itsm-devops"
}

variable "acr_name" {
  description = "Nombre global del Azure Container Registry"
  type        = string
  default     = "itsmdevopsacr2026"
}

variable "postgres_server_name" {
  description = "Nombre global del servidor PostgreSQL"
  type        = string
  default     = "itsm-postgres-devops-2026"
}

variable "postgres_admin_login" {
  description = "Usuario administrador de PostgreSQL"
  type        = string
  default     = "itsmadmin"
}

variable "postgres_admin_password" {
  description = "Contrasena del administrador PostgreSQL"
  type        = string
  sensitive   = true
}

variable "postgres_database_name" {
  description = "Base de datos de la aplicacion"
  type        = string
  default     = "itsm_db"
}
