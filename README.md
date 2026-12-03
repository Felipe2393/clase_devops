
# Plataforma de Gestión de Servicios TI y Activos Tecnológicos

**Proyecto individual – Diploma de Especialización DevOps Engineer**

## Descripción

Plataforma de gestión de servicios de TI (ITSM) orientada a centralizar la atención de incidencias, administrar activos tecnológicos y mantener la trazabilidad de las operaciones de soporte técnico.

El proyecto aborda un problema habitual en las áreas de TI: las solicitudes de soporte se reciben por distintos canales, dificultando su seguimiento, priorización y control.

## Objetivos

- Centralizar el registro y seguimiento de incidencias.
- Gestionar usuarios, roles y categorías.
- Asignar incidencias a técnicos y controlar su ciclo de vida.
- Administrar el inventario de activos tecnológicos.
- Registrar el historial de cambios de las incidencias.
- Aplicar prácticas DevOps para construcción, pruebas, contenedorización e infraestructura como código.

## Tecnologías

| Área | Tecnología |
|---|---|
| Backend | .NET 10, ASP.NET Core Web API, C# |
| Arquitectura | Arquitectura por capas |
| Base de datos | PostgreSQL 17 |
| ORM | Entity Framework Core |
| Contenedores | Docker y Docker Compose |
| Orquestación | Kubernetes y Minikube |
| Infraestructura como código | Terraform |
| CI | GitHub Actions |
| Cloud objetivo | Microsoft Azure |
| Pruebas | xUnit |

## Arquitectura

La solución está organizada en los siguientes proyectos:

- `ITSM.API`: API REST y aplicación web.
- `ITSM.Application`: lógica de aplicación y servicios.
- `ITSM.Domain`: entidades y reglas del dominio.
- `ITSM.Infrastructure`: persistencia y acceso a datos.
- `ITSM.Tests`: pruebas automatizadas.

## Funcionalidades implementadas

- Gestión de usuarios y roles.
- Gestión de categorías.
- Registro y consulta de incidencias.
- Asignación de incidencias a técnicos.
- Transiciones de estado y registro histórico.
- Registro y consulta de activos tecnológicos.
- Indicador de salud de la API.
- Interfaz web básica con indicadores y tablas.
- Persistencia en PostgreSQL.
- Ejecución mediante Docker Compose.
- Despliegue local de la API en Kubernetes con Minikube.

## Automatización y DevOps

El repositorio incorpora un flujo de integración continua con GitHub Actions para:

1. Restaurar dependencias.
2. Compilar la solución en configuración Release.
3. Ejecutar las pruebas automatizadas.

También incluye manifiestos Kubernetes y configuración Terraform para validar la infraestructura prevista en Microsoft Azure.

## Ejecución local

Requisitos:

- Docker Desktop.
- Docker Compose.
- Git.

Desde la raíz del repositorio:

```bash
docker compose up -d --build
```

La aplicación estará disponible en:

- Aplicación web: http://localhost:5000
- API de activos: http://localhost:5000/api/activos
- API de incidencias: http://localhost:5000/api/incidencias
- Salud de la API: http://localhost:5000/api/health

La configuración de credenciales se gestiona mediante variables de entorno. No publiques archivos `.env` ni secretos.

## Estructura del repositorio

```text
.
├── .github/workflows/
├── docs/
├── evidencias/
├── k8s/
├── src/
├── tests/
├── terraform/
├── Dockerfile
├── docker-compose.yml
└── ITSM.slnx
```

## Alcance de la infraestructura cloud

La infraestructura de Azure se encuentra definida mediante Terraform y validada estáticamente. No se declara un despliegue productivo en Azure.

La ejecución de Kubernetes demostrada corresponde a un entorno local con Minikube.

## Documentación y evidencias

La carpeta `docs/` contiene la definición, diseño funcional, diseño técnico, base de datos, infraestructura DevOps, pruebas y estructura del informe final.

La carpeta `evidencias/` reúne resultados de validación, compilación, pruebas y ejecución de los componentes implementados.

## Estado del proyecto

Proyecto académico individual desarrollado como implementación práctica de una plataforma ITSM y aplicación de prácticas DevOps.
