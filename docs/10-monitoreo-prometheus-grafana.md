# 10. Implementación de Monitoreo con Prometheus y Grafana

## 10.1. Objetivo

Implementar un sistema de monitoreo para la Plataforma de Gestión de Servicios TI y Activos Tecnológicos, que permita observar el comportamiento de la API, registrar solicitudes HTTP y visualizar indicadores operativos.

## 10.2. Herramientas utilizadas

- **Prometheus:** herramienta de monitoreo y recopilación de métricas.
- **Grafana:** plataforma de visualización de indicadores y creación de dashboards.
- **prometheus-net.AspNetCore:** biblioteca de instrumentación para exponer métricas de la aplicación ASP.NET Core.
- **Docker Compose:** administración de los contenedores de monitoreo y aplicación.

## 10.3. Arquitectura de monitoreo

La API ITSM expone métricas mediante el endpoint `/metrics`. Prometheus consulta periódicamente este endpoint y almacena las métricas recopiladas.

Grafana utiliza Prometheus como fuente de datos para construir paneles de visualización.

Flujo de monitoreo:

1. La API recibe solicitudes HTTP.
2. La biblioteca de instrumentación registra métricas.
3. Prometheus recopila las métricas cada 15 segundos.
4. Grafana consulta Prometheus.
5. El dashboard presenta los indicadores de operación.

## 10.4. Indicadores implementados

Se configuraron cuatro paneles en Grafana:

| Indicador | Descripción |
|---|---|
| Solicitudes HTTP | Cantidad de solicitudes recibidas por la API. |
| Disponibilidad API | Estado de disponibilidad del objetivo monitoreado por Prometheus. |
| Latencia API - Percentil 95 | Tiempo de respuesta estimado para el percentil 95 de las solicitudes. |
| Consumo de Memoria API | Memoria utilizada por el proceso de la aplicación, expresada en MB. |

## 10.5. Configuración de Prometheus

Se configuró un intervalo de recopilación de 15 segundos y el objetivo de monitoreo corresponde al servicio API dentro de la red de Docker Compose.

Endpoint de métricas:

`http://api:8080/metrics`

## 10.6. Despliegue mediante Docker Compose

El entorno incorpora cuatro servicios:

- API ITSM.
- PostgreSQL.
- Prometheus.
- Grafana.

Los servicios se ejecutan en contenedores independientes y se comunican mediante la red interna de Docker Compose.

## 10.7. Validación

Se verificó que los cuatro contenedores estuvieran activos, que Prometheus reconociera el objetivo de la API y que las consultas de métricas devolvieran respuestas satisfactorias.

También se comprobó el funcionamiento del dashboard de Grafana con los cuatro indicadores definidos.

## 10.8. Evidencias

Las evidencias de implementación se encuentran en:

`evidencias/monitoring/`

- `01-dashboard-grafana.png`: dashboard de monitoreo.
- `02-contenedores.txt`: estado de los contenedores.
- `03-prometheus-targets.json`: objetivos de monitoreo registrados.
- `04-metricas-http.json`: consulta de métricas HTTP.

## 10.9. Consideraciones

La implementación de monitoreo se encuentra validada en el entorno local mediante Docker Compose. No se ha realizado todavía un despliegue de Prometheus y Grafana en Azure ni en Kubernetes.