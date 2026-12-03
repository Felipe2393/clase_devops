
# Backlog del Proyecto ITSM & Asset Management DevOps

## 1. Introducción

El presente documento establece el backlog inicial del proyecto denominado "Plataforma de Gestión de Servicios TI y Activos Tecnológicos con Implementación DevOps en Microsoft Azure".

El backlog representa el conjunto organizado y priorizado de funcionalidades, actividades técnicas y entregables necesarios para desarrollar, validar y desplegar progresivamente la solución.

La gestión del backlog se realizará mediante Jira, permitiendo organizar el trabajo por épicas, historias de usuario y tareas técnicas, así como realizar seguimiento al avance y cumplimiento de los objetivos del proyecto.

## 2. Objetivo del backlog

Establecer una planificación estructurada del trabajo que permita:

- Organizar las funcionalidades de la plataforma.
- Identificar las actividades necesarias para cada módulo.
- Priorizar las tareas según su importancia y dependencias.
- Definir criterios de aceptación para validar los resultados.
- Asignar responsables y fechas estimadas.
- Realizar seguimiento al avance mediante Jira.
- Mantener trazabilidad entre los requisitos, las actividades y los entregables.

## 3. Organización del backlog

El backlog se organizará mediante los siguientes niveles de trabajo:

- **Épicas:** representan grandes áreas funcionales o técnicas del proyecto.
- **Historias de usuario:** describen funcionalidades o necesidades desde la perspectiva de los usuarios.
- **Tareas técnicas:** representan actividades de implementación, configuración, integración y documentación.
- **Subtareas:** permiten dividir actividades complejas en trabajos más pequeños y verificables.

Cada elemento tendrá una prioridad, un responsable, un estado y criterios de aceptación según corresponda.

## 4. Roles y responsabilidades

El proyecto será desarrollado individualmente. Una misma persona asumirá los diferentes roles necesarios para su ejecución.

| Rol | Responsabilidades |
|---|---|
| Product Owner | Definir necesidades, alcance y prioridades del producto. |
| Desarrollador | Diseñar e implementar las funcionalidades de la aplicación. |
| Ingeniero DevOps | Configurar automatización, contenedores e infraestructura. |
| Administrador de infraestructura | Preparar y administrar los entornos de ejecución. |
| Responsable de pruebas | Ejecutar pruebas funcionales, técnicas y de integración. |
| Responsable de documentación | Registrar decisiones, configuraciones, resultados y evidencias. |

## 5. Épicas del proyecto

El backlog estará organizado en las siguientes épicas:

| Código | Épica | Descripción | Prioridad |
|---|---|---|---|
| EP-01 | Planificación y gestión | Organización, seguimiento y documentación del proyecto. | Alta |
| EP-02 | Usuarios y autenticación | Administración de usuarios, roles y acceso. | Alta |
| EP-03 | Help Desk y Mesa de Ayuda | Registro, asignación y seguimiento de incidencias y solicitudes. | Alta |
| EP-04 | Gestión de activos | Administración del inventario de activos tecnológicos. | Alta |
| EP-05 | Mantenimiento e historial | Gestión de mantenimientos y trazabilidad de activos. | Media |
| EP-06 | Reportes e indicadores | Visualización de información e indicadores de gestión TI. | Media |
| EP-07 | Desarrollo e integración | Estructura del backend, frontend y base de datos. | Alta |
| EP-08 | Contenerización | Construcción y ejecución de contenedores mediante Docker. | Alta |
| EP-09 | Infraestructura como código | Aprovisionamiento y administración de infraestructura con Terraform. | Alta |
| EP-10 | Integración y entrega continua | Automatización de compilación, pruebas y despliegues con GitHub Actions. | Alta |
| EP-11 | Orquestación y despliegue | Configuración y despliegue de la solución en Kubernetes y Azure AKS. | Alta |
| EP-12 | Monitoreo y observabilidad | Supervisión de métricas mediante Prometheus y Grafana. | Media |
| EP-13 | Seguridad y calidad | Análisis de vulnerabilidades y validaciones con Trivy y Checkov. | Alta |
| EP-14 | Pruebas y entrega final | Validación integral, evidencias e informe final. | Alta |

## 6. Definición de prioridades

Las prioridades se establecerán considerando la importancia funcional, las dependencias técnicas y el impacto sobre los objetivos del proyecto.

- **Alta:** actividades indispensables para construir la solución y cumplir los principales entregables.
- **Media:** actividades importantes que complementan las funcionalidades y mejoran la operación de la plataforma.
- **Baja:** mejoras adicionales que podrán realizarse si el tiempo y los recursos disponibles lo permiten.

## 7. Estados de trabajo

Para realizar el seguimiento de las actividades se utilizarán los siguientes estados:

- **Pendiente:** actividad registrada que todavía no ha comenzado.
- **En progreso:** actividad actualmente en ejecución.
- **En revisión:** actividad implementada que requiere validación.
- **Completado:** actividad finalizada y verificada.

## 8. Criterios de gestión y seguimiento

El backlog será revisado y actualizado durante el desarrollo del proyecto.

Cada historia de usuario deberá contar con una descripción clara y criterios de aceptación verificables. Las tareas técnicas deberán estar relacionadas con las funcionalidades o entregables correspondientes.

Las fechas estimadas se establecerán considerando el cronograma general del proyecto y las dependencias entre actividades.

El avance registrado en Jira deberá corresponder con el trabajo efectivamente realizado. Una actividad no se considerará completada únicamente por haber sido planificada o documentada.

Se conservarán evidencias de las actividades relevantes para respaldar el cumplimiento de los entregables y facilitar la elaboración del informe final.
