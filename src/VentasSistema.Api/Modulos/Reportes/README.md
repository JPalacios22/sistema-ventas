# Módulo de reportes

Página: `/reportes`. Conserva `GET /api/reportes` y `GET /api/reportes/{id}` del contrato original.
Los cambios están limitados a las carpetas `Modulos/Reportes` de API y Web.

## Puesta en marcha

1. Configurar MySQL y ejecutar API/Web como indica el README principal. Nunca guardar contraseñas en Git.
2. RRHH debe cargar `modulo_sistema`, `rol`, `persona` y `usuario`, incluyendo un usuario activo con rol `ADMINISTRADOR`. Reportes no crea ni modifica usuarios de otros módulos.
3. Ejecutar `Datos/InicializarCatalogo.sql` en Workbench, sobre `sistema_ventas`. Requiere los nombres de módulos indicados en el script (la comparación ignora acentos). Es idempotente y escribe solo en el catálogo. Deben aparecer siete reportes.
4. En desarrollo, mientras el equipo conecta el inicio de sesión común, configurar **en el servidor** el id de un usuario real existente:

   ```powershell
   $env:Reportes__UsuarioDesarrollo = 'ID_USUARIO_EXISTENTE'
   dotnet run --project src/VentasSistema.Api --launch-profile https
   ```

   Esta opción funciona exclusivamente en `Development`; no acepta usuarios o roles enviados por el navegador. En producción se exige una identidad autenticada con el claim `NameIdentifier` o `sub` igual a `usuario.id_usuario`. El coordinador debe conectar la autenticación común y el token al HttpClient de Web: el repositorio original todavía no incluye ese flujo. Una petición sin identidad devuelve 401.
5. Desde Seguridad, el administrador asigna reglas por reporte y rol. Los otros roles no acceden sin una regla activa. El administrador tiene acceso inicial de 366 días y exportación si no tiene una regla específica; una regla desactivada también bloquea al administrador para ese reporte.

## Datos y cálculos

| Código | Fuente de lectura | Fecha filtrada | Valor mostrado |
|---|---|---|---|
| REP-VTA-001 | venta, detalle_venta, cliente, persona | venta.fecha | Suma por línea de cantidad × precio × (1 − descuento/100) × (1 + IVA/100), redondeada a 2 decimales |
| REP-FAC-001 | factura y venta asociada | factura.fecha_emision | Total de las líneas de la venta asociada, con descuento e IVA |
| REP-INV-001 | movimiento_inventario, kardex, producto | fecha_movimiento | Cantidad × costo unitario, con signo negativo en salidas |
| REP-CON-001 | operacion_contable | fecha | Monto registrado |
| REP-TES-001 | movimiento_dinero | fecha_hora | Monto registrado; se conserva el tipo de operación |
| REP-CLI-001 | cliente, persona | fecha_registro | Límite de crédito, no ventas ni saldo pendiente |
| REP-RRH-001 | empleado, persona | fecha_ingreso | Salario mensual, no nómina pagada; cero cuando está protegido |

El resultado incluye todos los estados si no se especifica uno. El total de tesorería suma los montos seleccionados: no representa un saldo neto de caja. El kardex presenta movimientos y su variación física/valorada del período, sin inventar saldos iniciales. Los códigos no implementados se rechazan; no se asigna una fuente arbitraria según el nombre del reporte.

Filtros: período inclusivo, estado/tipo, referencia/descripción, cliente y turno (Ventas/Facturación), producto y almacén (Inventario). Máximo de 5000 filas; se rechaza la consulta si lo supera para evitar totales parciales. La tabla pagina de 25 en 25 y las descargas incluyen todo el resultado. Se admiten hasta 30 generaciones/exportaciones por usuario y minuto, por instancia de API.

## Persistencia, privacidad y exportación

- Cada generación guarda reporte, filtros, detalle, auditoría y log de empleado (si el usuario tiene uno) en una transacción. Solo se leen tablas de otros módulos.
- `filtro_reporte.criterios_extra` guarda `{ Consulta, Filas }` como instantánea para conservar fechas, estados y valores del resultado al reabrirlo. Los reportes antiguos sin ese formato deben regenerarse.
- Historial y documentos solo se entregan a su propietario; se vuelven a comprobar el rol activo, las reglas actuales, la exportación y el enmascaramiento al descargarlos. Una regla nueva más restrictiva protege también el historial. Las instantáneas creadas ya enmascaradas no recuperan datos ocultos al ampliar permisos.
- Caché de 10 minutos, separada por usuario, rol, filtros y enmascaramiento. Los cambios de reglas invalidan la caché del reporte. Los administradores pueden invalidarla manualmente; el trabajador elimina entradas vencidas.
- Exportaciones PDF paginado, Excel `.xlsx` real (valores numéricos, filtros y cabecera inmovilizada), CSV UTF-8 y HTML. Texto escapado en HTML/XML; las fórmulas de CSV se neutralizan. Los documentos se generan bajo demanda sin archivos permanentes en el servidor. `ruta_documento` almacena la ruta protegida de descarga.
- La adaptación `DATE`/`TIME` del proveedor MySQL está declarada en el partial `ReportesDbSets.cs`, exclusivamente para `FiltroReporte` y `EjecucionAutomatica`; no cambia el esquema ni genera migraciones.

## Programación

El trabajador consulta cada 60 segundos. La API debe permanecer encendida. Usa la hora local del servidor: configurarlo en la zona horaria deseada antes de programar.

- Diaria: día completo anterior.
- Semanal: últimos siete días completos; siguiente ejecución tras siete días.
- Mensual: mes calendario anterior completo; siguiente ejecución después de un mes desde la anterior.
- Una programación nueva se ejecuta a partir de su hora del día actual. Si ya pasó, se procesa en el siguiente ciclo. Al fallar queda en ERROR y el administrador puede reactivarla; no se reintenta cada minuto indefinidamente.
- Se respetan rol, usuario activo y reglas vigentes. El resultado aparece en el historial de su creador. No se envían correos.
- Ejecutar el trabajador en **una sola instancia** de API para evitar duplicados entre réplicas. Puede desactivarse en las otras con `Reportes__ProgramadorHabilitado=false`. La recuperación tras un fallo entre guardar el reporte y registrar la última ejecución puede generar otro reporte, sin modificar movimientos de negocio.

## Endpoints adicionales

| Método | Ruta bajo `/api/reportes` | Acceso |
|---|---|---|
| GET | sesion | Usuario activo |
| POST | consultar | Regla por catálogo/rol |
| GET | historial, historial/{id} | Propietario |
| GET | historial/{id}/documento?formato=PDF\|EXCEL\|CSV\|HTML | Propietario con exportación |
| GET | auditoria?desde=AAAA-MM-DD&hasta=AAAA-MM-DD | Administrador |
| GET | roles, seguridad, cache, programaciones | Administrador |
| PUT | seguridad | Administrador |
| DELETE | cache | Administrador |
| POST | programaciones | Administrador |
| PUT | programaciones/{id}/estado | Administrador propietario |

## Validación

Para repetir las 33 verificaciones, establecer `REPORTES_TEST_CONNECTION` en el entorno del proceso (sin guardarla en Git) con una conexión a un MySQL de pruebas que tenga el esquema unificado, y ejecutar `Pruebas/Integracion.ps1`. Requiere permiso para crear y eliminar una base temporal propia. Replica la estructura en `codex_reportes_test_<guid>`, usa datos ficticios y elimina esa base en `finally`; no modifica el esquema de origen. Los proyectos y documentos de prueba quedan en la carpeta temporal indicada por el script.

Compilación de la solución completa sin errores ni advertencias. Integración sobre MySQL 8 local con esquema temporal independiente y datos ficticios: siete fuentes, importes independientes (253 de ventas/facturas, +30 de inventario), límite inclusivo del último día, filtros combinados, persistencia de instantáneas, caché, aislamiento por usuario, enmascaramiento, denegaciones por exportación/rango/regla y auditoría. Exportaciones XLSX/PDF reabiertas con lectores independientes. Flujo de navegador: selección, generación, historial y descarga PDF.

La base local original revisada tenía el esquema pero carecía de datos, incluyendo módulos, roles, usuarios y catálogo; no se insertaron datos ficticios allí. La integración de autenticación y los datos iniciales de RRHH siguen siendo responsabilidad de su módulo/coordinador.
