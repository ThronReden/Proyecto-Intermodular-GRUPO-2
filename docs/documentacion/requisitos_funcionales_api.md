# Requisitos funcionales — API REST · III Feria Virtual La Salle Business Match 2027

**Proyecto:** Intermodular Grupo 2
**Stack:** ASP.NET Core · Entity Framework Core (MySql.EntityFrameworkCore, modelo generado con Scaffold) · MySQL · OpenAPI + Swagger UI
**Cliente:** Front web (HTML, CSS, JavaScript) que consume la API por HTTP/JSON

## 1. Alcance y fases

| Fase | Contenido | Plazo | 
| ----- | ----- | ----- | 
| **Fase 1 (MVP)** | Autenticación: inicio de sesión (+ registro y consulta del usuario actual para poder probarlo) | **Jueves** | 
| Fase 2 | Directorio de empresas, catálogos y productos | Posterior | 
| Fase 3 | Zona de concursos: participaciones y publicaciones | Posterior | 
| Fase 4 | Evaluaciones del jurado y ranking | Posterior | 

Este documento detalla la **Fase 1** y deja las siguientes a nivel de resumen.

## 2. Roles

El rol **no es una columna**; se deduce de las tablas relacionadas con `usuarios`:

| Rol | Cómo se determina | 
| ----- | ----- | 
| `Visitante` | Existe fila en `visitantes` con `usuario_id` = id del usuario | 
| `Jurado` | Es visitante y además existe fila en `jurados` con su `visitante_id` | 
| `Empresa` | Existe fila en `empresas` con `usuario_id` = id del usuario | 
| `Administrador` | Existe fila en `administradores` con `usuario_id` = id del usuario. Promociona visitantes a jurado | 

Un usuario sin fila en ninguna de esas tablas se considera inválido (error de datos).

## 3. Requisitos funcionales — Fase 1 (Autenticación)

### RF-01 · Inicio de sesión  `[Prioridad: CRÍTICA]`

* **Endpoint:** `POST /api/auth/login`

* **Entrada:** `email`, `contrasena`

* **Proceso:**

  1. Buscar el usuario por `Email`.

  2. Verificar la contraseña contra el hash almacenado.

  3. Determinar el rol (sección 2).

  4. Generar un token JWT con `id_usuario` y `rol` (minimizando la exposición de datos personales en el *payload*).

* **Salida (200):** `token`, fecha de expiración y datos básicos del usuario (`id`, `nombre`, `email`, `rol`).

* **Errores:**

  * `400` — faltan campos o el formato es inválido.

  * `401` — credenciales incorrectas. Mensaje **genérico**; no revelar si falló el email o la contraseña.

### RF-02 · Registro de visitante  `[Prioridad: ALTA]`

* **Endpoint:** `POST /api/auth/registro/visitante`

* **Entrada:** `nombre`, `apellidos`, `email`, `contrasena`, `confirmarContrasena`

* **Proceso:** crear `usuarios` + `visitantes` en **una sola transacción**.

* **Salida:** `201` con los datos del usuario creado (sin contraseña).

* **Errores:** `400` validación · `409` email ya registrado.

* Los visitantes se autorregistran desde el front web.

### RF-03 · Registro de empresa  `[Prioridad: ALTA]`

* **Endpoint:** `POST /api/auth/registro/empresa`

* **Entrada:** `nombre`, `email`, `contrasena`, `confirmarContrasena` (+ opcional: `telefono`).

* **Proceso:** crear `usuarios` + `empresas` en una transacción. Otros datos del perfil de empresa (`descripcion`, `logo_dir`, `video_dir`, `enlace_meet`) se añadirán posteriormente en la Fase 2.

* **Salida / errores:** igual que RF-02.

* Las empresas se autorregistran desde el front web.

### RF-04 · Consulta del usuario autenticado  `[Prioridad: ALTA]`

* **Endpoint:** `GET /api/auth/me` (requiere token)

* **Salida:** datos del usuario y su rol.

* **Errores:** `401` sin token, token inválido o expirado.

* **Utilidad:** el front lo usa para comprobar que la sesión sigue activa; también sirve para probar la autorización en Swagger.

### RF-05 · Cierre de sesión  `[Prioridad: BAJA]`

* Con JWT sin estado, el cierre de sesión se hace **en el front** (borrar el token). No requiere endpoint en la Fase 1.

## 4. Reglas de validación (Fase 1)

Se aplican **en la API** (la BBDD actúa como segunda barrera):

| Campo | Regla | 
| ----- | ----- | 
| `nombre` | Obligatorio, mínimo 2 caracteres, máx. 50 | 
| `apellidos` | Obligatorio (visitantes), máx. 100 | 
| `email` | Obligatorio, formato válido (contiene `@`), único, máx. 100 | 
| `contrasena` | Mínimo 8 caracteres, al menos una mayúscula, una minúscula y un número | 

**Seguridad de contraseñas**

* Nunca se guarda ni se devuelve la contraseña en claro; se almacena un **hash** (BCrypt) en `Contrasena` (VARCHAR 255 es suficiente).

* La regla de mínimo 8 caracteres + mayúscula + minúscula + número se valida **sobre la contraseña en claro, antes de hashear**.

> ⚠️ **Conflicto con el esquema actual:** el `CHECK chk_contrasena` de la tabla `usuarios` evalúa el valor *almacenado*. Con un hash, esa comprobación deja de tener sentido (puede fallar o pasar por casualidad). Hay que **eliminar ese CHECK** y mover la regla a la API.

## 5. Requisitos no funcionales (Fase 1)

| ID | Requisito | 
| ----- | ----- | 
| RNF-01 | API REST con JSON; verbos y códigos HTTP correctos (200, 201, 400, 401, 409, 500) | 
| RNF-02 | Documentación OpenAPI generada automáticamente y visible en Swagger UI (entorno Development), con soporte para introducir el token JWT | 
| RNF-03 | Acceso a datos con EF Core sobre MySQL (`feriaempleo_grupo2`) mediante el proveedor `MySql.EntityFrameworkCore`; entidades y `DbContext` generados con `Scaffold-DbContext` (Database First, el SQL es la fuente de verdad); cadena de conexión fuera del código (`appsettings`) | 
| RNF-04 | Uso de **DTOs** en entradas y salidas; nunca exponer las entidades de EF directamente | 
| RNF-05 | CORS configurado para el origen del front web | 
| RNF-06 | Errores con formato uniforme (`ProblemDetails`) y sin trazas internas hacia el cliente | 
| RNF-07 | Clave JWT y credenciales de BBDD **no** se suben al repositorio | 
| RNF-08 | Despliegue: el front compilado se sirve desde `wwwroot` de la misma aplicación (ver `EstructuraPublish.txt`) | 

## 6. Criterios de aceptación — Jueves

* \[ \] `POST /api/auth/login` con credenciales correctas devuelve `200` y un token válido.

* \[ \] Con credenciales incorrectas devuelve `401` con mensaje genérico.

* \[ \] `GET /api/auth/me` con el token devuelve el usuario y su rol; sin token devuelve `401`.

* \[ \] Existe al menos un usuario de cada rol utilizable (Visitante, Jurado, Empresa, Administrador), por registro o seed.

* \[ \] Todo se puede probar desde Swagger UI.

* \[ \] La página de login del front web inicia sesión contra la API y guarda el token.

## 7. Fases posteriores (resumen)

**Fase 2 — Administración (promoción a jurado)**

* Solo el rol `Administrador` puede usar estos endpoints (`403` para el resto).

* `GET /api/admin/visitantes`: listar visitantes y si ya son jurado.

* `POST /api/admin/jurados/{visitanteId}`: promocionar un visitante a jurado (crea fila en `jurados`). `404` si el visitante no existe, `409` si ya es jurado.

* `DELETE /api/admin/jurados/{visitanteId}`: revocar la condición de jurado (opcional; las evaluaciones del jurado se borran en cascada, así que conviene confirmarlo).

**Fase 2 — Directorio, perfil de empresa y catálogos**

* La empresa completa/actualiza los datos de su perfil (`descripcion`, `logo_dir`, `video_dir`, `enlace_meet`).

* Listar empresas con búsqueda por nombre, logo y enlace a sala (`enlace_meet`).

* Consultar catálogo y productos de una empresa.

* La empresa gestiona (CRUD) sus catálogos y productos.

**Fase 3 — Concursos**

* Listar categorías (PITCH, BEHIND, SPOT, SOCIO) con su hashtag y tipo de evaluación.

* La empresa se inscribe en categorías (una participación por empresa y categoría).

* La empresa añade su publicación (Instagram y/o TikTok, una por plataforma y participación).

**Fase 4 — Evaluación**

* El jurado puntúa las participaciones de tipo JURADO (mensaje 40 %, creatividad 40 %, audiovisual 20 %; notas de 0 a 10). Una evaluación por jurado y participación.

* Consulta del ranking por categoría.

* La categoría PITCH se resuelve por métricas (compartidos en redes), no por jurado.

## 8. Fuera de alcance (por ahora)

Recuperación de contraseña · verificación de email · refresh tokens · administración general de usuarios (la promoción a jurado sí está prevista, Fase 2) · subida de ficheros (logos, vídeos, fotos) · panel de administración.