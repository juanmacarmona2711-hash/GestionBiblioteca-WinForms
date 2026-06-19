# TallerProgramacion — Biblioteca La Analfabeta (Escritorio + Web)

## Proyectos

| Proyecto        | Tipo                              | URL / Puerto              |
|------------------|------------------------------------|----------------------------|
| Conector         | Librería de clases (Modelo EF6, Database First) | —             |
| TallerApi        | ASP.NET MVC / Web API (.NET Framework 4.7.2) | http://localhost:50648 |
| SitioWeb         | ASP.NET Web Forms (.NET Framework 4.7.2) | http://localhost:49676 |
| Escritorio       | WinForms (.NET Framework 4.7.2)   | — (app de escritorio)     |

## Base de datos

- **BibliotecaEscritorio** — exclusiva de esta solución (Escritorio, SitioWeb y TallerApi). No se comparte con el proyecto Blazor.
- La base **BibliotecaAnalfabeta** quedó reservada únicamente para el proyecto Blazor (`BiblioSolucion`); **no tocar desde acá**.

### Tablas usadas (ya existen en BibliotecaEscritorio)
- **usuarios** (`usuario`, `clave`, `rol`) — login
- **libros** ↔ **prestamos**
- **lectores** ↔ **prestamos**

## Pasos para ejecutar

### 1. Abrir solución
Abrir `TallerProgramacion.slnx` en Visual Studio 2022.

### 2. Restaurar paquetes NuGet
Clic derecho en la solución → **Restaurar paquetes NuGet**.

### 3. Verificar cadenas de conexión

**`TallerApi/Web.config`** (EF6 Database First, vía Conector):
```xml
<add name="BibliotecaAnalfabetaEntities1" connectionString="...initial catalog=BibliotecaEscritorio;integrated security=True;..." />
```

**`SitioWeb/Web.config`**:
```xml
<add name="BibliotecaConn" connectionString="Data Source=localhost\SQLEXPRESS;Initial Catalog=BibliotecaEscritorio;Integrated Security=SSPI;..." />
```

**`Escritorio` (ADO.NET directo, sin Web.config)** — en `ConexionDB.cs` y en cada formulario (`LoginForm.cs`, `PrestamoLibro.cs`, `Actualizar.cs`, `EliminarLibro.cs`, `IngresarLibro.cs`, `ReintegrarLibro.cs`, `ConsultaLibro*.cs`) se conecta así:
```csharp
ConexionDB.conectar("BibliotecaEscritorio");
```
> Si tu instancia SQL no es `localhost\SQLEXPRESS`, hay que ajustar el `Data Source` dentro de `ConexionDB.cs` (Escritorio) y `BibliotecaConn` (SitioWeb).

### 4. Login: API primero, BD local como respaldo
Tanto `Escritorio/LoginForm.cs` como `SitioWeb/Login.aspx.cs` intentan primero loguear contra el API (`http://localhost:50648/api/usuarios/login`). Si el API no responde (caído, timeout), caen automáticamente al modo local contra `BibliotecaEscritorio`.

### 5. Ejecutar
Para probar todo junto: clic derecho en la solución → **Establecer proyectos de inicio** → **Varios proyectos** → iniciar `TallerApi`, `SitioWeb` y `Escritorio`.

- TallerApi (Swagger/Help): `http://localhost:50648/help`
- SitioWeb: `http://localhost:49676`
- Escritorio: se abre como ventana de Windows

## NuGet requeridos

**TallerApi**
- EntityFramework 6.5.2
- Microsoft.AspNet.WebApi 5.2.9 (+ Client, Core, WebHost, HelpPage)
- Microsoft.AspNet.Mvc 5.2.9
- Newtonsoft.Json 13.0.3
- bootstrap 5.2.3, jQuery 3.7.0

**SitioWeb**
- Microsoft.AspNet.Mvc 5.2.9
- Microsoft.AspNet.WebApi 5.2.9 (+ Client, Core, WebHost)
- Microsoft.AspNet.FriendlyUrls 1.0.2
- Newtonsoft.Json 13.0.3
- bootstrap 5.2.3, jQuery 3.7.0

**Escritorio**
- EntityFramework 6.5.2
- Newtonsoft.Json 13.0.4

**Conector**
*(ninguno — solo librería de clases, modelo EDMX Database First)*
