# Guía de revisión del proyecto final

## Plataforma de Gestión de Servicios TI y Activos Tecnológicos con Implementación DevOps en Microsoft Azure

**Modalidad:** Proyecto individual  
**Estudiante:** Felipe Santiago Reyes Sanchez  
**Instituto:** DMC Institute

## 1. Presentación del proyecto

Este proyecto desarrolla una plataforma de gestión de servicios TI (ITSM) para centralizar la atención de incidencias, administrar activos tecnológicos y registrar mantenimientos.

La solución se desarrolla individualmente e integra prácticas DevOps para el control de versiones, compilación, pruebas, contenedorización, orquestación y monitoreo.

## 2. Guía de revisión según los criterios de evaluación

| Criterio | Contenido | Ubicación para la revisión |
|---|---|---|
| 1. Presentación de integrantes | Identificación del estudiante, modalidad individual y responsabilidades técnicas. | Este documento y el informe final. |
| 2. Problema de negocio | Situación actual de soporte TI, objetivos, justificación y alcance. | `docs/01-definicion-proyecto.md` y `docs/11-informe-final.md`. |
| 3. Solución técnica DevOps | Arquitectura, tecnologías, infraestructura, CI/CD y monitoreo. | `docs/05-diseno-tecnico.md`, `docs/06-plan-infraestructura-devops.md` y `docs/10-monitoreo-prometheus-grafana.md`. |
| 4. Ejecución del proyecto | Aplicación, API, base de datos, Docker, Kubernetes, Terraform y pipeline. | Repositorio, carpeta `src/`, carpeta `terraform/`, carpeta `.github/workflows/` y `evidencias/`. |
| 5. Resultados e insights | Pruebas, resultados, dificultades y evidencias de funcionamiento. | `docs/07-plan-pruebas-seguridad.md`, `docs/11-informe-final.md` y `evidencias/`. |
| 6. Conclusiones y recomendaciones | Impacto de la solución, limitaciones y mejoras futuras. | `docs/11-informe-final.md`. |

## 3. Enlaces de consulta

- **Página principal del proyecto:** https://felipe2393.github.io/clase_devops/
- **Repositorio de código fuente:** https://github.com/Felipe2393/clase_devops
- **Ejecuciones de integración continua:** https://github.com/Felipe2393/clase_devops/actions
- **Informe final:** `docs/11-informe-final.md`

## 4. Tecnologías implementadas

- .NET 10 y ASP.NET Core Web API.
- C# y arquitectura por capas.
- PostgreSQL y Entity Framework Core.
- Docker y Docker Compose.
- Kubernetes mediante Minikube en entorno local.
- Terraform para definición y validación de infraestructura.
- GitHub Actions para integración continua.
- Prometheus y Grafana para monitoreo.

## 5. Alcance real del despliegue

Para interpretar correctamente los resultados:

- La aplicación y la base de datos se ejecutan localmente mediante Docker Compose.
- La orquestación con Kubernetes se validó en un entorno local mediante Minikube.
- Terraform fue inicializado y validado, pero no se ejecutó el aprovisionamiento de recursos en Azure.
- GitHub Actions ejecuta el proceso de integración continua.
- GitHub Pages publica la página de presentación del proyecto.
- Las pruebas automatizadas incluyen una prueba unitaria aprobada; las demás verificaciones funcionales documentadas fueron manuales.

## 6. Entregables

El repositorio contiene el código fuente, documentación técnica, informe final, configuración DevOps y evidencias de las verificaciones realizadas.

**Nota final:** Este proyecto se presenta como una entrega individual. La documentación, el repositorio y los enlaces indicados permiten revisar los componentes y resultados sin requerir una exposición oral.