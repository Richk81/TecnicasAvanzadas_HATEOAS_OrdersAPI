# HATEOAS API - ASP.NET Core Web API

## Descripción

Este proyecto es una **API RESTful** desarrollada en **ASP.NET Core** que implementa el principio **HATEOAS (Hypermedia As The Engine Of Application State)**.  
Incluye dos recursos principales:

- **Order (Orden de Compra)**
- **Product (Producto)**

La API devuelve **enlaces dinámicos** según el estado o contexto de cada recurso, permitiendo a los clientes descubrir qué acciones son posibles sin conocer previamente las rutas.

## Funcionalidades

### Order

- Consultar una orden específica (`GET /api/orders/{id}`) con enlaces HATEOAS según el `Status`:
  - `Pending`: `pay (POST)` y `cancel (DELETE)`
  - `Paid`: `track_shipment (GET)` y `refund (POST)`
  - `Cancelled`: solo `self` y `list_all`
- Listar todas las órdenes (`GET /api/orders`)
- Simulación de acciones sobre órdenes:
  - `POST /api/orders/{id}/pay`
  - `DELETE /api/orders/{id}/cancel`
  - `GET /api/orders/{id}/track`
  - `POST /api/orders/{id}/refund`

### Product

- Consultar un producto específico (`GET /api/products/{id}`) con enlaces HATEOAS:
  - `self`: Detalle del producto
  - `list_all`: Volver a la lista de todos los productos
  - `add_to_cart (POST)`: Agregar producto al carrito
- Listar todos los productos (`GET /api/products`)

## Estructura del Proyecto

HATEOAS_API/
│
├─ Controllers/
│ ├─ OrdersController.cs
│ └─ ProductsController.cs
│
├─ Models/
│ ├─ OrderDto.cs
│ ├─ ProductDto.cs
│ └─ LinkDto.cs
│
├─ Program.cs
└─ HATEOAS_API.csproj

---

### Cómo ejecutar
- Abrir HATEOAS_API.sln en Visual Studio 2022.

Ejecutar la API con F5.

- Abrir Swagger en:

https://localhost:{puerto}/swagger
Probar endpoints de Orders y Products y observar los enlaces HATEOAS generados dinámicamente.

- Explicación
La API implementa HATEOAS, devolviendo hipervínculos que indican las acciones posibles según el estado del recurso.

En Orders, los enlaces dependen del Status (Pending, Paid, Cancelled).

En Products, siempre se devuelven enlaces de navegación y acción (add_to_cart).

Los enlaces se generan con Url.Link y se encapsulan en objetos LinkDto dentro de los DTOs respectivos.

Esto hace que la API sea autodescriptiva, mejorando la experiencia de consumo del cliente.

---

### AUTOR:

**Alumno**: Arroyo Juan José Ricardo

- ISET - Instituto Superior de Educación Tecnológica
- Técnicas Avanzadas de programación - Año 2025
- Docente: Prof. Ingeniero Ríos Pedro.