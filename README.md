# Sistema de Ventas

Ocho módulos (Ventas, Inventario, Facturación, Clientes, Contabilidad, Tesorería, RRHH y Reportes) en dos proyectos:

| Proyecto | Qué es |
|---|---|
| `src/VentasSistema.Api` | API REST en ASP.NET Core (.NET 10) con EF Core sobre la base MySQL existente `sistema_ventas` |
| `src/VentasSistema.Web` | Frontend Blazor WebAssembly que consume la API |

Diseño:
- [docs/casos-de-uso.md](docs/casos-de-uso.md): actores, casos de uso por módulo (`CU-VEN-01`…) y los casos de integración en detalle.
- [docs/diagrama-clases.md](docs/diagrama-clases.md): tablas por módulo, dependencias entre módulos y el diagrama de clases de cada uno.

Cada módulo lo desarrolla un grupo.

## Requisitos

- SDK de .NET 10 y Visual Studio 2026, VS Code (C# Dev Kit) o Rider. Visual Studio 2022 no abre proyectos .NET 10.
- MySQL 8 con la base `sistema_ventas` cargada desde `SistemaVentasUnificado.sql` (está en el repositorio del equipo, `sistema-de-ventas`). En MySQL Workbench: crea el esquema `sistema_ventas` y ejecuta el script con *File → Run SQL Script*. Desde la consola:

```powershell
mysql -u root -p -e "CREATE DATABASE IF NOT EXISTS sistema_ventas"
```
```powershell
cmd /c "mysql -u root -p sistema_ventas < SistemaVentasUnificado.sql"
```

## Cómo correrlo

1. Cadena de conexión (queda en tu máquina, no en el repositorio):

```powershell
dotnet user-secrets set "ConnectionStrings:SistemaVentas" "server=localhost;port=3306;database=sistema_ventas;user=root;password=TU_CLAVE" --project src/VentasSistema.Api
```

2. Confiar en el certificado HTTPS de desarrollo (solo la primera vez):

```powershell
dotnet dev-certs https --trust
```

3. Levantar la API (https://localhost:7181; la especificación OpenAPI está en `/openapi/v1.json`):

```powershell
dotnet run --project src/VentasSistema.Api --launch-profile https
```

4. En otra terminal, levantar la web (https://localhost:7113):

```powershell
dotnet run --project src/VentasSistema.Web --launch-profile https
```

`src/VentasSistema.Api/VentasSistema.Api.http` tiene una petición de ejemplo por módulo.

## Estructura

```
src/VentasSistema.Api/
├── Program.cs                  ← ya registra los 8 módulos (solo lo edita el coordinador)
├── GlobalUsings.cs             ← las entidades de todos los módulos se ven en todo el proyecto
├── Compartido/
│   ├── SistemaVentasDbContext.cs   ← contexto único, partial
│   └── Entidades/                  ← auditoria_espejo, importacion_pendiente
└── Modulos/<Módulo>/           ← un grupo por carpeta
    ├── <Módulo>Modulo.cs       ← registra los servicios del módulo
    ├── Entidades/              ← una clase por tabla del módulo (generadas desde el .sql)
    ├── Datos/<Módulo>DbSets.cs ← los DbSet del módulo (parte del contexto)
    ├── Dtos/
    ├── Servicios/I<Módulo>Service.cs   ← contrato público: lo único que usan los otros módulos
    ├── Servicios/<Módulo>Service.cs
    └── Controladores/

src/VentasSistema.Web/
├── Program.cs                  ← HttpClient apuntando a ApiUrl (wwwroot/appsettings.json)
├── Layout/NavMenu.razor        ← los 8 módulos ya enlazados
└── Modulos/<Módulo>/
    ├── Paginas/                ← páginas Blazor del módulo
    └── Modelos/                ← copia de los DTO de la API
```

Lo que ya funciona en cada módulo: listar y obtener por id su recurso principal, de punta a punta (por ejemplo `GET /api/ventas` → página `/ventas`).
Los métodos de integración entre módulos están declarados en cada `I<Módulo>Service` y lanzan `NotImplementedException` hasta que su grupo los implemente.

| Módulo | Ruta API | Página |
|---|---|---|
| Ventas | `api/ventas` (`?idCliente=&idTurno=`) | `/ventas` |
| Inventario | `api/productos` | `/inventario` |
| Facturación | `api/facturas` | `/facturacion` |
| Clientes | `api/clientes` | `/clientes` |
| Contabilidad | `api/cuentas-contables` | `/contabilidad` |
| Tesorería | `api/cajas` | `/tesoreria` |
| RRHH | `api/empleados` | `/rrhh` |
| Reportes | `api/reportes` | `/reportes` |

## Reglas para los grupos

1. **Cada grupo trabaja solo en `Modulos/<SuMódulo>/`**, en la API y en la web. `Program.cs`, `GlobalUsings.cs`, `Compartido/`, `NavMenu.razor` y la solución los cambia solo el coordinador.
2. **La base de datos es el contrato.** No hay migraciones: las entidades replican `SistemaVentasUnificado.sql`. Un cambio de esquema se acuerda entre grupos, se aplica al `.sql` y se actualiza la entidad a mano.
3. **Cada tabla tiene un dueño** ([docs/diagrama-clases.md §1](docs/diagrama-clases.md#1-tablas-por-módulo)). Cualquier módulo puede **leer** cualquier tabla con `db.<DbSet>`; solo el dueño **escribe** en ella. Para escribir en una tabla ajena se llama al servicio de su dueño.
4. **Entre módulos solo se usan los contratos `I<Módulo>Service`, y siempre hacia un nivel inferior** (así no se forman ciclos):

   | Nivel | Módulo | Puede llamar a |
   |---|---|---|
   | 4 | Ventas | todos los de niveles inferiores |
   | 3 | Facturación | Inventario, RRHH, Tesorería, Contabilidad |
   | 2 | Inventario | Tesorería, Contabilidad |
   | 2 | RRHH | Clientes, Tesorería, Contabilidad |
   | 1 | Tesorería | Contabilidad |
   | 0 | Contabilidad, Clientes, Reportes | nadie (Reportes solo lee) |

   El permiso (`IRrhhService.TienePermisoAsync`) se valida en el **controlador** de cada módulo, no dentro de los servicios.
5. **Una operación, una transacción.** Quien orquesta (por ejemplo Ventas al confirmar) abre la transacción y llama a los demás servicios. Todos comparten el mismo `SistemaVentasDbContext` de la petición, así que todo se confirma o se revierte junto:

   ```csharp
   await using var tx = await db.Database.BeginTransactionAsync();
   await inventario.RegistrarSalidaVentaAsync(idVenta);
   var idFactura = await facturacion.EmitirAsync(idVenta, idEncargado);
   await tx.CommitAsync();
   ```
6. **Las firmas de los contratos son acuerdos.** El dueño implementa el método sin cambiar su firma; si necesita cambiarla, avisa a los grupos que lo usan.
7. **Git:** una rama por grupo (`ventas`, `inventario`…) y un pull request a `main`.

## Agregar algo a tu módulo

- **Nuevo endpoint:** agrega el método a tu servicio (y a tu interfaz si otro módulo lo necesita), luego la acción en tu controlador.
- **Nueva página:** `Modulos/<Módulo>/Paginas/<Nombre>.razor` con `@page "/<módulo>/<algo>"`, y copia en `Modelos/` el DTO que devuelve la API.
- **Nuevo servicio:** regístralo en tu `<Módulo>Modulo.cs`.

## Datos iniciales pendientes

La base solo trae el rol `ADMINISTRADOR` y `permiso_sistema` está vacía. RRHH debe cargar los roles de [docs/casos-de-uso.md §1](docs/casos-de-uso.md#1-actores) (`CAJERO`, `SUPERVISOR_VENTAS`…) y las acciones que cada módulo defina en `permiso_sistema` (CU-RRH-10).

## Problemas comunes

- **"Falta la cadena de conexión 'SistemaVentas'"**: falta el paso 1 de *Cómo correrlo*.
- **La página muestra "Failed to fetch"**: el certificado no es de confianza (paso 2) o la API devolvió un error 500. Los errores 500 llegan al navegador sin cabeceras CORS, así que el detalle real aparece en la consola de la API.
