# Estructura del Informe Final – Plataforma ITSM & Asset Management DevOps

## Portada

**Título del proyecto:**

Plataforma de Gestión de Servicios TI y Activos Tecnológicos con Implementación DevOps en Microsoft Azure.

**Modalidad:** Proyecto individual.

**Autor:** Reyes Sanchez, Felipe Santiago.

**Programa:** Diplomado DevOps.

**Institución:** DMC INSTITUTE.

**Docente:** Brandon Araujo.

**Fecha:** 04-12-2026.

---

## Resumen ejecutivo

El proyecto propone el diseño e implementación de una plataforma para la gestión de servicios de tecnología de información y activos tecnológicos, incorporando prácticas y herramientas DevOps.

La solución busca centralizar la gestión de incidencias, solicitudes de soporte, inventario tecnológico y mantenimientos, mediante una aplicación web integrada con una base de datos relacional.

El proyecto contempla una arquitectura basada en ASP.NET Core Web API, PostgreSQL y tecnologías de contenerización, automatización, infraestructura como código y monitoreo.

La implementación considera herramientas como Docker, Kubernetes, Terraform, Microsoft Azure, GitHub Actions, Prometheus y Grafana.

El objetivo es desarrollar una solución funcional y demostrar la aplicación de prácticas DevOps durante el ciclo de vida del software.

**Palabras clave:** DevOps, ITSM, Help Desk, gestión de activos, Docker, Kubernetes, Terraform, Azure, CI/CD, monitoreo.

## 1. Introducción

### 1.1. Contexto

Descripción del contexto de los servicios de TI y la necesidad de gestionar de manera centralizada las incidencias, solicitudes y activos tecnológicos.

### 1.2. Planteamiento del problema

Descripción de la situación observada en el área de TI, donde las solicitudes de soporte se reciben mediante diferentes canales y no existe una plataforma centralizada para administrar tickets e inventario tecnológico.

### 1.3. Propuesta de solución

Presentación de la plataforma ITSM & Asset Management y de las herramientas DevOps seleccionadas.

### 1.4. Organización del informe

Descripción breve del contenido de cada capítulo.

## 2. Descripción del proyecto

### 2.1. Objetivo general

Diseñar e implementar una plataforma de gestión de servicios TI y activos tecnológicos, incorporando prácticas DevOps que permitan automatizar procesos de construcción, validación, despliegue y monitoreo de la solución.

### 2.2. Objetivos específicos

- Implementar un módulo de Help Desk para registrar y administrar incidencias.
- Desarrollar un módulo de gestión de activos tecnológicos.
- Incorporar el registro y seguimiento de mantenimientos.
- Implementar indicadores funcionales para la gestión de TI.
- Contenerizar la aplicación mediante Docker.
- Definir infraestructura como código utilizando Terraform.
- Automatizar procesos CI/CD con GitHub Actions.
- Incorporar monitoreo técnico mediante Prometheus y Grafana.
- Aplicar controles de seguridad y pruebas automatizadas.

### 2.3. Alcance

Descripción de los módulos, funcionalidades y componentes tecnológicos incluidos en el proyecto.

### 2.4. Limitaciones

Descripción de las limitaciones técnicas, económicas, temporales y de infraestructura que puedan afectar la implementación.

## 3. Organización y planificación del proyecto

### 3.1. Organización del equipo

El proyecto se desarrolla bajo modalidad individual. El estudiante asume las responsabilidades de planificación, análisis, diseño, desarrollo, infraestructura, automatización, pruebas y documentación.

### 3.2. Gestión del proyecto

Descripción de la metodología de trabajo y seguimiento de actividades mediante Jira.

### 3.3. Backlog

Presentación de las épicas, historias de usuario, prioridades y criterios de aceptación.

### 3.4. Cronograma

Descripción de las etapas y actividades planificadas.

### 3.5. Herramientas de gestión y colaboración

- Jira.
- Git.
- GitHub.
- Visual Studio Code.

## 4. Diseño y arquitectura de la solución

### 4.1. Arquitectura general

Presentación del diagrama de arquitectura y descripción de los componentes principales.

### 4.2. Arquitectura de software

Descripción de la arquitectura modular monolítica, las capas y las responsabilidades de cada componente.

### 4.3. Diseño funcional

Descripción de los módulos:

- Autenticación y usuarios.
- Help Desk y mesa de ayuda.
- Gestión de activos.
- Mantenimiento.
- Reportes e indicadores.

### 4.4. Diseño de base de datos

Presentación del modelo entidad-relación, entidades principales, relaciones y restricciones.

### 4.5. Tecnologías seleccionadas

| Componente | Tecnología |
|---|---|
| Backend | ASP.NET Core Web API |
| Lenguaje | C# |
| Framework | .NET 10 LTS |
| Base de datos | PostgreSQL |
| ORM | Entity Framework Core |
| Frontend | HTML, CSS, Bootstrap y JavaScript |
| Contenedores | Docker |
| Orquestación | Kubernetes / AKS |
| Infraestructura como código | Terraform |
| Nube | Microsoft Azure |
| CI/CD | GitHub Actions |
| Monitoreo | Prometheus y Grafana |
| Seguridad | Trivy y Checkov |
| Gestión | Jira |
| Control de versiones | Git y GitHub |

## 5. Implementación de la solución

### 5.1. Preparación del entorno

Descripción del entorno de desarrollo, herramientas instaladas y configuración inicial.

### 5.2. Implementación del backend

Descripción de la estructura de la solución, servicios, controladores, endpoints y reglas de negocio.

### 5.3. Implementación del frontend

Descripción de las interfaces y funcionalidades disponibles para los usuarios.

### 5.4. Implementación de la base de datos

Descripción de la configuración de PostgreSQL, entidades, migraciones y persistencia mediante Entity Framework Core.

### 5.5. Implementación de Docker

Descripción de los Dockerfiles, imágenes y configuración de Docker Compose.

### 5.6. Infraestructura como código con Terraform

Descripción de los módulos, variables, ambientes y recursos definidos.

### 5.7. Implementación en Microsoft Azure

Descripción de los servicios Azure configurados y del procedimiento de despliegue, diferenciando los recursos planificados de los realmente aprovisionados.

### 5.8. Implementación de Kubernetes

Descripción de deployments, pods, services, configuraciones y mecanismos de disponibilidad.

### 5.9. Implementación de CI/CD

Descripción de los workflows de GitHub Actions, etapas de compilación, pruebas, análisis y despliegue.

### 5.10. Implementación del monitoreo

Descripción de Prometheus, Grafana, métricas, paneles y mecanismos de supervisión.

### 5.11. Seguridad

Descripción de los controles de autenticación, autorización, protección de secretos y análisis con Trivy y Checkov.

## 6. Pruebas y validación

### 6.1. Estrategia de pruebas

Descripción de los niveles de prueba y herramientas utilizadas.

### 6.2. Pruebas unitarias

Presentación de los escenarios y resultados de xUnit.

### 6.3. Pruebas de integración

Validación de la comunicación entre los componentes.

### 6.4. Pruebas funcionales

Validación de los módulos de Help Desk, activos, mantenimiento y reportes.

### 6.5. Pruebas de API

Validación de endpoints, respuestas HTTP y manejo de errores.

### 6.6. Pruebas de contenedores y Kubernetes

Validación de construcción, ejecución, comunicación y disponibilidad de los servicios.

### 6.7. Validación de Terraform

Presentación de los resultados de formato, validación y planificación de infraestructura.

### 6.8. Análisis de seguridad

Presentación de los resultados obtenidos con Trivy y Checkov.

### 6.9. Resultados de las pruebas

Tabla consolidada de escenarios ejecutados, resultados obtenidos, defectos encontrados y estado de resolución.

## 7. Resultados e insights

Este capítulo presentará únicamente resultados obtenidos durante la implementación y validación.

### 7.1. Resultados funcionales

Descripción de las funcionalidades implementadas y verificadas.

### 7.2. Resultados de infraestructura

Descripción de los componentes de infraestructura configurados y desplegados.

### 7.3. Resultados de CI/CD

Descripción de los pipelines ejecutados, automatizaciones logradas y resultados de compilación y pruebas.

### 7.4. Resultados de monitoreo

Presentación de métricas, paneles y comportamiento observado en los servicios supervisados.

### 7.5. Resultados de seguridad

Descripción de los hallazgos identificados y las correcciones aplicadas.

### 7.6. Dificultades encontradas y soluciones

Registro de problemas técnicos, causas identificadas, acciones correctivas y resultados.

### 7.7. Aprendizajes obtenidos

Descripción de los conocimientos y habilidades desarrollados durante el proyecto.

## 8. Conclusiones y recomendaciones

### 8.1. Conclusiones

Evaluación del cumplimiento de los objetivos y del resultado final del proyecto.

### 8.2. Recomendaciones

Propuestas de mejora técnica, funcional y operativa.

### 8.3. Trabajo futuro

Posibles ampliaciones:

- Integración con servicios de directorio corporativo.
- Notificaciones automáticas por correo electrónico.
- Ampliación de indicadores de gestión.
- Integración con herramientas de monitoreo adicionales.
- Mejoras de alta disponibilidad.
- Automatización de respaldos y recuperación.
- Integración con servicios cloud adicionales.

## 9. Referencias bibliográficas

Se incluirán las fuentes oficiales y documentación técnica consultada durante el proyecto.

Fuentes previstas:

- Microsoft Learn.
- Documentación oficial de .NET y ASP.NET Core.
- Documentación oficial de PostgreSQL.
- Documentación oficial de Docker.
- Documentación oficial de Kubernetes.
- Documentación oficial de Terraform.
- Documentación oficial de Microsoft Azure.
- Documentación oficial de GitHub Actions.
- Documentación oficial de Prometheus.
- Documentación oficial de Grafana.
- Documentación oficial de Trivy.
- Documentación oficial de Checkov.

Las referencias definitivas se incorporarán conforme a las fuentes efectivamente utilizadas, siguiendo el formato bibliográfico solicitado por la institución.

## 10. Anexos

Se incluirán materiales complementarios que respalden el desarrollo y los resultados.

Anexos previstos:

- Anexo A: Backlog del proyecto.
- Anexo B: Diagramas de arquitectura.
- Anexo C: Modelo entidad-relación.
- Anexo D: Estructura del repositorio.
- Anexo E: Configuraciones Terraform.
- Anexo F: Archivos Docker y Kubernetes.
- Anexo G: Workflows GitHub Actions.
- Anexo H: Evidencias de pruebas.
- Anexo I: Paneles de Grafana.
- Anexo J: Reportes de seguridad.
- Anexo K: Evidencias de despliegue.

## Consideraciones para la elaboración del informe

El informe final se completará progresivamente durante el desarrollo del proyecto.

Los apartados de implementación, pruebas y resultados deberán contener información comprobable y evidencias reales.

Se diferenciarán claramente las actividades planificadas, implementadas, validadas localmente y desplegadas en Microsoft Azure.

No se presentarán resultados ficticios como resultados obtenidos ni se afirmará que un servicio se encuentra desplegado si no existe evidencia de su ejecución.

El documento final se ajustará a las indicaciones de formato, extensión y citación establecidas por la institución.