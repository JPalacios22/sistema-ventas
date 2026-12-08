# Casos de uso — Sistema de Ventas

Fuentes: *Matriz de conexión e integración de procesos* y base de datos `sistema_ventas` (`SistemaVentasUnificado.sql`, MySQL 8).
Cada caso de uso tiene un código `CU-<MÓDULO>-<NN>`; el código se usa en los comentarios del código fuente para ubicar dónde se implementa.

Módulos: `INV` Inventario · `VEN` Ventas · `FAC` Facturación · `CLI` Clientes · `TES` Tesorería · `CON` Contabilidad · `RRH` RRHH · `REP` Reportes.

## 1. Actores

| Actor | Rol en `rol.nombre` | Qué hace |
|---|---|---|
| Administrador | `ADMINISTRADOR` (ya existe, id 9001) | Todo el sistema; configura negocio, roles y límites |
| Cajero / Vendedor | `CAJERO` (propuesto) | Vende y cobra dentro de su turno |
| Supervisor de ventas | `SUPERVISOR_VENTAS` (propuesto) | Aprueba descuentos, anula ventas y aprueba devoluciones |
| Encargado de inventario | `INVENTARIO` (propuesto) | Catálogo, almacenes, kardex, reposiciones y devoluciones |
| Encargado de facturación | `FACTURACION` (propuesto) | Emite, entrega y anula facturas; controla cuentas por cobrar |
| Tesorero | `TESORERO` (propuesto) | Cajas, turnos, bancos, cobros, pagos y cartera |
| Contador | `CONTADOR` (propuesto) | Plan de cuentas, períodos y asientos |
| Jefe de RRHH | `RRHH` (propuesto) | Empleados, asistencia, nómina |
| Empleado | cualquiera | Marca asistencia, solicita permisos y vacaciones |
| Auditor / Gerente | `AUDITOR` (propuesto) | Solo lectura y reportes |
| Sistema | — | Tareas automáticas: expirar reservas, generar asientos, ejecutar reportes programados |

Hoy la base solo tiene el rol `ADMINISTRADOR` y `permiso_sistema` está vacío: RRHH debe cargar los demás roles y permisos (CU-RRH-10).

## 2. Vista general

```mermaid
flowchart LR
  CAJ{{Cajero}}
  SUP{{Supervisor de ventas}}
  ENI{{Encargado de inventario}}
  ENF{{Encargado de facturación}}
  TES{{Tesorero}}
  CON{{Contador}}
  JRH{{Jefe de RRHH}}
  AUD{{Auditor}}
  ADM{{Administrador}}

  CAJ --- VEN[Ventas] & CLI[Clientes] & TESm[Tesorería]
  SUP --- VEN & INV[Inventario]
  ENI --- INV
  ENF --- FAC[Facturación]
  TES --- TESm
  CON --- CONm[Contabilidad]
  JRH --- RRH[RRHH]
  AUD --- REP[Reportes]
  ADM --- RRH & REP & FAC

  VEN -->|reserva y salida de stock| INV
  VEN -->|descuento del cliente| CLI
  VEN -->|emite factura| FAC
  VEN -->|turno abierto| TESm
  FAC -->|cobro| TESm
  FAC -->|venta| CONm
  TESm -->|cobros, pagos, devoluciones| CONm
  INV -->|compras y devoluciones| CONm
  INV -->|devolver dinero| TESm
  RRH -->|nómina| CONm
  RRH -->|pago de sueldos| TESm
  RRH -.->|roles y permisos| VEN & INV & CLI & FAC
  REP -.->|lee| VEN & FAC & CLI & INV & CONm & TESm & RRH
```

Las flechas indican qué módulo **llama** a cuál. Las líneas punteadas son lecturas o validaciones.

---

## 3. Casos de uso por módulo

En los diagramas, los casos con borde punteado pertenecen a otro módulo; `include` significa que el caso del módulo llama a ese otro caso.

### 3.1 Inventario (`INV`)

Tablas: `producto`, `almacen`, `kardex`, `movimiento_inventario`, `reserva`, `detalle_reserva`, `devolucion`, `detalle_devolucion`, `reposicion`, `detalle_reposicion`, `proveedor`, `cuenta_proveedor`.

```mermaid
flowchart LR
  ENI{{Encargado de inventario}}
  CAJ{{Cajero}}
  SUP{{Supervisor de ventas}}
  ADM{{Administrador}}
  SIS{{Sistema}}
  subgraph INV[Inventario]
    INV01([CU-INV-01 Registrar producto])
    INV02([CU-INV-02 Modificar producto])
    INV03([CU-INV-03 Categorizar productos])
    INV04([CU-INV-04 Desactivar producto])
    INV05([CU-INV-05 Gestionar almacenes])
    INV06([CU-INV-06 Consultar existencias])
    INV07([CU-INV-07 Gestionar reservas])
    INV08([CU-INV-08 Registrar salida por venta])
    INV09([CU-INV-09 Devolver producto])
    INV10([CU-INV-10 Aprobar devolución])
    INV11([CU-INV-11 Solicitar reposición])
    INV12([CU-INV-12 Aprobar y recibir reposición])
    INV13([CU-INV-13 Crear kardex])
    INV14([CU-INV-14 Gestionar proveedores])
  end
  TES05([CU-TES-05 Devolver dinero al cliente]):::ext
  FAC07([CU-FAC-07 Gestionar garantías]):::ext
  CON06([CU-CON-06 Registrar operaciones]):::ext
  ENI --- INV01 & INV02 & INV03 & INV04 & INV05 & INV06 & INV09 & INV11 & INV13 & INV14
  CAJ --- INV06 & INV07
  SUP --- INV10
  ADM --- INV12
  SIS --- INV07 & INV08
  INV09 -.->|include| TES05
  INV09 -.->|extend| FAC07
  INV12 -.->|include| CON06
  classDef ext stroke-dasharray: 5 5
```

| Código | Caso de uso | Actor | Tablas | Conexión con otros módulos |
|---|---|---|---|---|
| CU-INV-01 | Registrar producto | Enc. inventario | `producto` | Catálogo único que usan Ventas (CU-VEN-01) y Facturación (CU-FAC-02) |
| CU-INV-02 | Modificar producto | Enc. inventario | `producto` | Precio, costo e IVA se copian a la línea de venta |
| CU-INV-03 | Categorizar productos | Enc. inventario | `producto.tipo` (`BIEN` / `SERVICIO`) | Un `SERVICIO` no mueve stock. No hay tabla de categorías de producto |
| CU-INV-04 | Desactivar producto | Enc. inventario | `producto.esta_activo` | Ventas y Facturación dejan de ofrecerlo |
| CU-INV-05 | Gestionar almacenes | Enc. inventario | `almacen` | — |
| CU-INV-06 | Consultar existencias | Enc. inventario, Cajero | `kardex`, `movimiento_inventario` (vista `v_stock`) | La usan CU-VEN-01 y CU-FAC-09 |
| CU-INV-07 | Gestionar reservas | Cajero; Sistema (expira) | `reserva`, `detalle_reserva` | La pide CU-VEN-05; la reserva es de un cliente (CU-CLI-06) |
| CU-INV-08 | Registrar salida por venta | Sistema | `movimiento_inventario` (`SALIDA`) | La llama CU-VEN-06 |
| CU-INV-09 | Devolver producto | Enc. inventario | `devolucion`, `detalle_devolucion`, `movimiento_inventario` (`ENTRADA`) | Incluye CU-TES-05; si es por garantía, CU-FAC-07; también la llama CU-VEN-07 |
| CU-INV-10 | Aprobar devolución | Supervisor de ventas | `devolucion.estado`, `id_usuario_aprueba` | — |
| CU-INV-11 | Solicitar reposición | Enc. inventario | `reposicion`, `detalle_reposicion` | Proveedor de CU-INV-14 |
| CU-INV-12 | Aprobar y recibir reposición | Administrador | `reposicion`, `movimiento_inventario` (`ENTRADA`) | Incluye CU-CON-06 (registrar compra) |
| CU-INV-13 | Crear kardex | Enc. inventario | `kardex` (uno por producto y almacén) | Lo leen CU-REP-09 y CU-CON-06 |
| CU-INV-14 | Gestionar proveedores | Enc. inventario | `proveedor`, `cuenta_proveedor` | La persona se registra con CU-CLI-01 |

### 3.2 Ventas (`VEN`)

Tablas: `venta`, `detalle_venta`.

```mermaid
flowchart LR
  CAJ{{Cajero}}
  SUP{{Supervisor de ventas}}
  TES{{Tesorero}}
  subgraph VEN[Ventas]
    VEN01([CU-VEN-01 Crear venta])
    VEN02([CU-VEN-02 Modificar venta])
    VEN03([CU-VEN-03 Aprobar descuento])
    VEN04([CU-VEN-04 Calcular totales])
    VEN05([CU-VEN-05 Reservar stock temporal])
    VEN06([CU-VEN-06 Confirmar venta])
    VEN07([CU-VEN-07 Anular venta])
    VEN08([CU-VEN-08 Buscar ventas por cliente])
    VEN09([CU-VEN-09 Obtener detalle de venta])
    VEN10([CU-VEN-10 Obtener ventas por turno])
    VEN11([CU-VEN-11 Generar reporte de ventas])
  end
  INV07([CU-INV-07 Gestionar reservas]):::ext
  INV08([CU-INV-08 Registrar salida por venta]):::ext
  INV09([CU-INV-09 Devolver producto]):::ext
  FAC01([CU-FAC-01 Generar factura]):::ext
  FAC03([CU-FAC-03 Anular factura]):::ext
  TES04([CU-TES-04 Cobrar a clientes]):::ext
  TES05([CU-TES-05 Devolver dinero]):::ext
  CON06([CU-CON-06 Registrar operaciones]):::ext
  CON09([CU-CON-09 Revertir operación]):::ext
  CLI05([CU-CLI-05 Cliente fiel: descuentos]):::ext
  REP02([CU-REP-02 Solicitar reporte]):::ext
  CAJ --- VEN01 & VEN02 & VEN04 & VEN05 & VEN06 & VEN08 & VEN09
  SUP --- VEN03 & VEN07 & VEN08 & VEN09 & VEN10 & VEN11
  TES --- VEN10
  VEN01 -.->|include| VEN04
  VEN03 -.->|include| CLI05
  VEN05 -.->|include| INV07
  VEN06 -.->|include| INV08 & FAC01 & TES04 & CON06
  VEN07 -.->|include| FAC03 & INV09 & TES05 & CON09
  VEN11 -.->|include| REP02
  classDef ext stroke-dasharray: 5 5
```

| Código | Caso de uso | Actor | Tablas | Conexión con otros módulos |
|---|---|---|---|---|
| CU-VEN-01 | Crear venta (borrador) | Cajero | `venta`, `detalle_venta` | Exige turno abierto (CU-TES-02), cliente activo (CU-CLI-06) y productos activos con stock (CU-INV-06) |
| CU-VEN-02 | Modificar venta | Cajero | `venta`, `detalle_venta` | Solo en `BORRADOR` y sin reserva activa |
| CU-VEN-03 | Aprobar descuento | Supervisor de ventas | `detalle_venta.porcentaje_descuento` | Si el descuento supera el de la categoría del cliente (CU-CLI-05) |
| CU-VEN-04 | Calcular totales | Cajero | vistas `v_detalle_venta`, `v_totales_venta` | Misma fórmula que CU-FAC-02 |
| CU-VEN-05 | Reservar stock temporal | Cajero | — | Incluye CU-INV-07 |
| CU-VEN-06 | Confirmar venta | Cajero | `venta.estado` → `CONFIRMADA` | Incluye CU-INV-08, CU-FAC-01, CU-TES-04 y CU-CON-06 (detalle en §4.1) |
| CU-VEN-07 | Anular venta | Supervisor de ventas | `venta.estado` → `ANULADA` | Incluye CU-FAC-03, CU-INV-09, CU-TES-05 y CU-CON-09 (detalle en §4.2) |
| CU-VEN-08 | Buscar ventas por cliente | Cajero, Supervisor | `venta` | Datos del cliente de CU-CLI-06 |
| CU-VEN-09 | Obtener detalle de venta | Cajero, Supervisor | `venta`, `detalle_venta` | Lo usa CU-INV-09 para validar devoluciones |
| CU-VEN-10 | Obtener ventas por turno | Tesorero, Supervisor | `venta` | Insumo del arqueo CU-TES-03 |
| CU-VEN-11 | Generar reporte de ventas | Supervisor, Auditor | — | Incluye CU-REP-02 con `REP-VTA-001` |

### 3.3 Facturación (`FAC`)

Tablas: `factura`, `factura_emisor`, `factura_receptor`, `garantia`, `cuenta_por_cobrar`, `negocio`.

```mermaid
flowchart LR
  ENF{{Encargado de facturación}}
  CAJ{{Cajero}}
  ADM{{Administrador}}
  AUD{{Auditor}}
  subgraph FAC[Facturación]
    FAC01([CU-FAC-01 Generar factura])
    FAC02([CU-FAC-02 Calcular valores, impuestos y descuentos])
    FAC03([CU-FAC-03 Anular factura])
    FAC04([CU-FAC-04 Registrar pagos])
    FAC05([CU-FAC-05 Entregar factura])
    FAC06([CU-FAC-06 Controlar cuentas por cobrar])
    FAC07([CU-FAC-07 Gestionar garantías])
    FAC08([CU-FAC-08 Registrar datos del negocio])
    FAC09([CU-FAC-09 Consultar inventario])
    FAC10([CU-FAC-10 Generar reportes de facturación])
  end
  TES04([CU-TES-04 Cobrar a clientes]):::ext
  TES07([CU-TES-07 Clasificar cartera]):::ext
  CON06([CU-CON-06 Registrar operaciones]):::ext
  INV06([CU-INV-06 Consultar existencias]):::ext
  REP02([CU-REP-02 Solicitar reporte]):::ext
  ENF --- FAC01 & FAC03 & FAC05 & FAC06 & FAC07 & FAC09 & FAC10
  CAJ --- FAC04
  ADM --- FAC08
  AUD --- FAC10
  FAC01 -.->|include| FAC02
  FAC01 -.->|include| CON06
  FAC04 -.->|include| TES04
  FAC06 -.->|include| TES07
  FAC09 -.->|include| INV06
  FAC10 -.->|include| REP02
  classDef ext stroke-dasharray: 5 5
```

| Código | Caso de uso | Actor | Tablas | Conexión con otros módulos |
|---|---|---|---|---|
| CU-FAC-01 | Generar factura | Enc. facturación; Sistema desde CU-VEN-06 | `factura`, `factura_emisor`, `factura_receptor`, `cuenta_por_cobrar` | El receptor se copia del cliente (CU-CLI-01, "Registrar clientes" en la matriz); incluye CU-CON-06 |
| CU-FAC-02 | Calcular valores, impuestos y descuentos | Sistema | vista `v_totales_venta` | No recalcula: usa la misma fórmula que CU-VEN-04 y los descuentos de CU-CLI-05 |
| CU-FAC-03 | Anular factura | Enc. facturación | `factura.estado_factura` → `ANULADA` | La llama CU-VEN-07 |
| CU-FAC-04 | Registrar pagos | Cajero, Enc. facturación | — (el pago lo escribe Tesorería) | Incluye CU-TES-04 |
| CU-FAC-05 | Entregar factura | Enc. facturación | vista `v_factura_impresion` | — |
| CU-FAC-06 | Controlar cuentas por cobrar | Enc. facturación | `cuenta_por_cobrar` | Incluye CU-TES-07; lo lee CU-CON-06 |
| CU-FAC-07 | Gestionar garantías | Enc. facturación | `garantia` | Una devolución por garantía es CU-INV-09 |
| CU-FAC-08 | Registrar datos del negocio | Administrador | `negocio` | Datos del emisor de cada factura |
| CU-FAC-09 | Consultar inventario | Enc. facturación | lectura de `v_stock` | Incluye CU-INV-06 |
| CU-FAC-10 | Generar reportes de facturación | Enc. facturación, Auditor | — | Incluye CU-REP-02 con `REP-FAC-001` |

### 3.4 Clientes (`CLI`)

Tablas: `persona`, `cliente`, `categoria_cliente`.

```mermaid
flowchart LR
  CAJ{{Cajero}}
  ADM{{Administrador}}
  AUD{{Auditor}}
  SIS{{Sistema}}
  subgraph CLI[Clientes]
    CLI01([CU-CLI-01 Registrar nuevo cliente])
    CLI02([CU-CLI-02 Modificar cliente])
    CLI03([CU-CLI-03 Desactivar cliente])
    CLI04([CU-CLI-04 Gestionar categorías de cliente])
    CLI05([CU-CLI-05 Cliente fiel: manejar descuentos])
    CLI06([CU-CLI-06 Buscar clientes])
    CLI07([CU-CLI-07 Gestionar límite de crédito])
    CLI08([CU-CLI-08 Proteger datos del cliente])
    CLI09([CU-CLI-09 Generar reporte de clientes])
  end
  RRH10([CU-RRH-10 Gestionar roles y permisos]):::ext
  REP06([CU-REP-06 Gestionar seguridad y límites]):::ext
  REP02([CU-REP-02 Solicitar reporte]):::ext
  CAJ --- CLI01 & CLI02 & CLI06
  ADM --- CLI03 & CLI04 & CLI07
  AUD --- CLI09
  SIS --- CLI05 & CLI08
  CLI01 -.->|valida rol| RRH10
  CLI08 -.->|include| REP06
  CLI09 -.->|include| REP02
  classDef ext stroke-dasharray: 5 5
```

| Código | Caso de uso | Actor | Tablas | Conexión con otros módulos |
|---|---|---|---|---|
| CU-CLI-01 | Registrar nuevo cliente (rol, usuario, tipo) | Cajero, Administrador | `persona`, `cliente` | Rol validado por CU-RRH-10. RRHH (empleados) e Inventario (proveedores) también registran la `persona` aquí |
| CU-CLI-02 | Modificar o actualizar cliente | Cajero, Administrador | `persona`, `cliente` | — |
| CU-CLI-03 | Desactivar cliente | Administrador | `persona.activo` | Ventas solo ofrece clientes activos |
| CU-CLI-04 | Gestionar categorías de cliente (Normal, VIP, Socio…) | Administrador | `categoria_cliente` | — |
| CU-CLI-05 | Cliente fiel: manejar descuentos | Sistema | `categoria_cliente.porcentaje_descuento_base`, `cliente.puntos_acumulados` | Lo usan CU-VEN-03, CU-FAC-02 y CU-INV-07 |
| CU-CLI-06 | Buscar clientes | Cajero | `persona`, `cliente` (vista `v_cliente`) | Lo usan CU-VEN-01 y CU-VEN-08 |
| CU-CLI-07 | Gestionar límite de crédito | Administrador | `cliente.limite_credito` | CU-VEN-06 lo valida en ventas a crédito |
| CU-CLI-08 | Proteger datos del cliente | Sistema | — | Enmascara datos según CU-REP-06 |
| CU-CLI-09 | Generar reporte de clientes | Auditor | — | Incluye CU-REP-02 con `REP-CLI-001` |

### 3.5 Tesorería (`TES`)

Tablas: `caja`, `turno`, `pago`, `movimiento_dinero`, `cartera_cobranza`, `banco`, `cuenta_bancaria`, `proyeccion_flujo`, `forma_pago`.

```mermaid
flowchart LR
  TES{{Tesorero}}
  CAJ{{Cajero}}
  CON{{Contador}}
  ADM{{Administrador}}
  subgraph TESm[Tesorería]
    TES01([CU-TES-01 Configurar cajas])
    TES02([CU-TES-02 Abrir turno])
    TES03([CU-TES-03 Cerrar turno y arquear caja])
    TES04([CU-TES-04 Cobrar a clientes])
    TES05([CU-TES-05 Devolver dinero al cliente])
    TES06([CU-TES-06 Manejar pagos])
    TES07([CU-TES-07 Clasificar cartera y cobranza])
    TES08([CU-TES-08 Gestionar bancos y cuentas])
    TES09([CU-TES-09 Conciliar bancos])
    TES10([CU-TES-10 Proyectar flujo de caja])
    TES11([CU-TES-11 Gestionar formas de pago])
  end
  VEN10([CU-VEN-10 Obtener ventas por turno]):::ext
  CON03([CU-CON-03 Configurar cuentas de integración]):::ext
  CON06([CU-CON-06 Registrar operaciones]):::ext
  REP02([CU-REP-02 Solicitar reporte]):::ext
  TES --- TES01 & TES03 & TES05 & TES06 & TES07 & TES08 & TES09 & TES10
  CAJ --- TES02 & TES04
  CON --- TES09
  ADM --- TES11
  TES01 -.->|include| CON03
  TES03 -.->|include| VEN10
  TES04 & TES05 & TES06 -.->|include| CON06
  TES10 -.->|include| REP02
  classDef ext stroke-dasharray: 5 5
```

| Código | Caso de uso | Actor | Tablas | Conexión con otros módulos |
|---|---|---|---|---|
| CU-TES-01 | Configurar cajas | Tesorero | `caja` | La cuenta contable de la caja se asigna en CU-CON-03 |
| CU-TES-02 | Abrir turno | Cajero, Tesorero | `turno` | Sin turno abierto no se puede vender (CU-VEN-01) |
| CU-TES-03 | Cerrar turno y arquear caja | Tesorero | `turno.hora_cierre` | Incluye CU-VEN-10 (detalle en §4.4) |
| CU-TES-04 | Cobrar a clientes | Cajero; Sistema desde CU-VEN-06 / CU-FAC-04 | `pago`, `movimiento_dinero` (`COBRO`) | Incluye CU-CON-06 |
| CU-TES-05 | Devolver dinero al cliente | Tesorero | `movimiento_dinero` (`DEVOLUCION`) | La llaman CU-INV-09 y CU-VEN-07; incluye CU-CON-06 |
| CU-TES-06 | Manejar pagos (egresos) | Tesorero | `movimiento_dinero` (`PAGO`) | La llama CU-RRH-08 (sueldos); incluye CU-CON-06 |
| CU-TES-07 | Clasificar cartera y cobranza | Tesorero | `cartera_cobranza` (`BAJO`…`CRITICO`) | Parte de las cuentas por cobrar de CU-FAC-06 |
| CU-TES-08 | Gestionar bancos y cuentas bancarias | Tesorero | `banco`, `cuenta_bancaria` | Cuenta contable en CU-CON-03 |
| CU-TES-09 | Conciliar bancos | Tesorero, Contador | `movimiento_dinero` contra `movimiento_contable` | Cruza con CU-CON-06 |
| CU-TES-10 | Proyectar flujo de caja | Tesorero | `proyeccion_flujo` | Incluye CU-REP-02 con `REP-TES-001` |
| CU-TES-11 | Gestionar formas de pago | Administrador | `forma_pago` (EFECTIVO, TRANSFERENCIA, TARJETA) | — |

### 3.6 Contabilidad (`CON`)

Tablas: `configuracion_contable`, `plan_cuenta`, `cuenta_contable`, `periodo_contable`, `operacion_contable`, `asiento_contable`, `detalle_asiento`, `movimiento_contable`, `historial_contable`, `configuracion_venta`, `caja_cuenta_contable`, `banco_cuenta_contable`.

```mermaid
flowchart LR
  CON{{Contador}}
  SIS{{Sistema}}
  AUD{{Auditor}}
  subgraph CONm[Contabilidad]
    CON01([CU-CON-01 Configurar la contabilidad])
    CON02([CU-CON-02 Gestionar plan de cuentas])
    CON03([CU-CON-03 Configurar cuentas de integración])
    CON04([CU-CON-04 Gestionar períodos contables])
    CON05([CU-CON-05 Validar y cerrar período])
    CON06([CU-CON-06 Registrar operaciones])
    CON07([CU-CON-07 Generar asientos contables])
    CON08([CU-CON-08 Contabilizar asiento])
    CON09([CU-CON-09 Revertir operación])
    CON10([CU-CON-10 Consultar historial contable])
  end
  REP02([CU-REP-02 Solicitar reporte]):::ext
  CON --- CON01 & CON02 & CON03 & CON04 & CON05 & CON08 & CON10
  SIS --- CON06 & CON07 & CON09
  AUD --- CON10
  CON06 -.->|include| CON07
  CON09 -.->|include| CON07
  CON10 -.->|include| REP02
  classDef ext stroke-dasharray: 5 5
```

| Código | Caso de uso | Actor | Tablas | Conexión con otros módulos |
|---|---|---|---|---|
| CU-CON-01 | Configurar la contabilidad | Contador | `configuracion_contable` (moneda) | — |
| CU-CON-02 | Gestionar plan de cuentas | Contador | `plan_cuenta`, `cuenta_contable` (jerárquica) | — |
| CU-CON-03 | Configurar cuentas de integración | Contador | `configuracion_venta`, `caja_cuenta_contable`, `banco_cuenta_contable` | Cuentas que usan Ventas, cajas (CU-TES-01) y bancos (CU-TES-08) |
| CU-CON-04 | Gestionar períodos contables | Contador | `periodo_contable` | CU-VEN-06 exige un período `ABIERTO` |
| CU-CON-05 | Validar y cerrar período | Contador | `periodo_contable.estado`, `fecha_validacion` | Después del cierre no se registran operaciones en ese período |
| CU-CON-06 | Registrar operaciones (compras, ventas, ingresos, egresos) | Sistema, Contador | `operacion_contable`, `movimiento_contable` | La llaman CU-FAC-01, CU-TES-04/05/06, CU-INV-12 y CU-RRH-08 |
| CU-CON-07 | Generar asientos contables | Sistema, Contador | `asiento_contable`, `detalle_asiento` | Debe = Haber por asiento (vista `v_balance_asiento`) |
| CU-CON-08 | Contabilizar asiento | Contador | `asiento_contable.estado` → `CONTABILIZADO` | — |
| CU-CON-09 | Revertir operación (contra-asiento) | Sistema | `operacion_contable`, `asiento_contable` | La llama CU-VEN-07 |
| CU-CON-10 | Consultar historial contable | Contador, Auditor | `historial_contable` | Incluye CU-REP-02 con `REP-CON-001` |

### 3.7 RRHH (`RRH`)

Tablas: `empleado`, `cargo`, `departamento`, `horario_laboral`, `horario_dia`, `asistencia`, `permiso_laboral`, `vacacion`, `evaluacion_desempeno`, `periodo_nomina`, `nomina_empleado`, `movimiento_nomina`, `usuario`, `rol`, `permiso_sistema`, `rol_permiso_sistema`, `modulo_sistema`.

```mermaid
flowchart LR
  JRH{{Jefe de RRHH}}
  EMP{{Empleado}}
  ADM{{Administrador}}
  TODOS{{Todos los usuarios}}
  subgraph RRH[RRHH]
    RRH01([CU-RRH-01 Gestionar empleados])
    RRH02([CU-RRH-02 Gestionar cargos y departamentos])
    RRH03([CU-RRH-03 Gestionar horarios])
    RRH04([CU-RRH-04 Controlar asistencia])
    RRH05([CU-RRH-05 Gestionar permisos laborales])
    RRH06([CU-RRH-06 Gestionar vacaciones])
    RRH07([CU-RRH-07 Evaluar desempeño])
    RRH08([CU-RRH-08 Gestionar nómina])
    RRH09([CU-RRH-09 Gestionar usuarios])
    RRH10([CU-RRH-10 Gestionar roles y permisos])
    RRH11([CU-RRH-11 Iniciar sesión])
  end
  CLI01([CU-CLI-01 Registrar persona]):::ext
  CON06([CU-CON-06 Registrar operaciones]):::ext
  TES06([CU-TES-06 Manejar pagos]):::ext
  JRH --- RRH01 & RRH02 & RRH03 & RRH04 & RRH05 & RRH06 & RRH07 & RRH08
  EMP --- RRH04 & RRH05 & RRH06
  ADM --- RRH09 & RRH10
  TODOS --- RRH11
  RRH01 -.->|include| CLI01
  RRH08 -.->|include| CON06 & TES06
  classDef ext stroke-dasharray: 5 5
```

| Código | Caso de uso | Actor | Tablas | Conexión con otros módulos |
|---|---|---|---|---|
| CU-RRH-01 | Gestionar empleados | Jefe de RRHH | `empleado` | La persona se registra con CU-CLI-01. Ventas y Facturación exigen empleado `ACTIVO` |
| CU-RRH-02 | Gestionar cargos y departamentos | Jefe de RRHH | `cargo`, `departamento` | — |
| CU-RRH-03 | Gestionar horarios | Jefe de RRHH | `horario_laboral`, `horario_dia` | — |
| CU-RRH-04 | Controlar asistencia | Empleado, Jefe de RRHH | `asistencia` | Alimenta la nómina (CU-RRH-08) |
| CU-RRH-05 | Gestionar permisos laborales | Empleado solicita, Jefe aprueba | `permiso_laboral` | — |
| CU-RRH-06 | Gestionar vacaciones | Empleado solicita, Jefe aprueba | `vacacion` | — |
| CU-RRH-07 | Evaluar desempeño | Jefe de RRHH | `evaluacion_desempeno` | — |
| CU-RRH-08 | Gestionar nómina | Jefe de RRHH | `periodo_nomina`, `nomina_empleado`, `movimiento_nomina` | Incluye CU-CON-06 y CU-TES-06 (detalle en §4.5) |
| CU-RRH-09 | Gestionar usuarios | Administrador | `usuario` | Un usuario es una persona con un rol |
| CU-RRH-10 | Gestionar roles y permisos | Administrador | `rol`, `permiso_sistema`, `rol_permiso_sistema`, `modulo_sistema` | Lo validan todos los módulos en sus "procesos con validación (ROL)(USUARIO)" y CU-REP-06 |
| CU-RRH-11 | Iniciar sesión | Todos | `usuario` (`contrasena_hash`) | — |

### 3.8 Reportes (`REP`)

Tablas: `reportes_catalogo`, `reporte`, `filtro_reporte`, `detalle_reporte`, `ejecucion_automatica`, `seguridad_limites`, `auditoria_acceso`, `log_reporte`, `sistema_cache`.

```mermaid
flowchart LR
  AUD{{Auditor}}
  ADM{{Administrador}}
  ENI{{Encargado de inventario}}
  SIS{{Sistema}}
  subgraph REP[Reportes]
    REP01([CU-REP-01 Seleccionar y filtrar reportes])
    REP02([CU-REP-02 Solicitar reporte])
    REP03([CU-REP-03 Detallar reporte])
    REP04([CU-REP-04 Procesar y presentar en documentos])
    REP05([CU-REP-05 Programar ejecución automática])
    REP06([CU-REP-06 Gestionar seguridad y límites])
    REP07([CU-REP-07 Registrar accesos])
    REP08([CU-REP-08 Gestionar caché])
    REP09([CU-REP-09 Crear kardex físico y valorado])
  end
  RRH10([CU-RRH-10 Gestionar roles y permisos]):::ext
  INV13([CU-INV-13 Crear kardex]):::ext
  AUD --- REP01 & REP02 & REP04
  ADM --- REP05 & REP06
  ENI --- REP09
  SIS --- REP05 & REP07 & REP08
  REP02 -.->|include| REP01 & REP03 & REP06 & REP07
  REP04 -.->|extend| REP02
  REP06 -.->|usa roles| RRH10
  REP09 -.->|include| INV13
  classDef ext stroke-dasharray: 5 5
```

| Código | Caso de uso | Actor | Tablas | Conexión con otros módulos |
|---|---|---|---|---|
| CU-REP-01 | Seleccionar y filtrar reportes (todos los módulos) | Auditor, cualquier rol | `reportes_catalogo`, `filtro_reporte` | Catálogo con un reporte por módulo (`REP-VTA-001`, `REP-FAC-001`…) |
| CU-REP-02 | Solicitar reporte | Auditor; desde cada módulo | `reporte` | Lo incluyen CU-VEN-11, CU-FAC-10, CU-CLI-09, CU-TES-10, CU-CON-10 y RRHH (`REP-RRH-001`); detalle en §4.6 |
| CU-REP-03 | Detallar reporte | Sistema | `detalle_reporte` | Lee venta, factura, cliente, caja, kardex y operaciones contables |
| CU-REP-04 | Procesar y presentar en documentos | Auditor | `reporte.formato_salida` (`PANTALLA`, `PDF`, `EXCEL`, `CSV`), `ruta_documento` | — |
| CU-REP-05 | Programar ejecución automática | Administrador; Sistema la ejecuta | `ejecucion_automatica` (diaria, semanal, mensual) | — |
| CU-REP-06 | Gestionar seguridad y límites | Administrador | `seguridad_limites` (días máximos, exportar, enmascarar) | Por rol (CU-RRH-10); protege datos de clientes (CU-CLI-08) |
| CU-REP-07 | Registrar accesos | Sistema | `auditoria_acceso`, `log_reporte` | — |
| CU-REP-08 | Gestionar caché | Sistema | `sistema_cache` | — |
| CU-REP-09 | Crear kardex físico y valorado | Enc. inventario, Contador | lectura de `kardex`, `movimiento_inventario` | Incluye CU-INV-13 (`REP-INV-001`) |

---

## 4. Casos de uso de integración (detalle)

Son los que cruzan módulos. Cada uno se ejecuta **en una sola transacción**: si un paso falla, no queda nada a medias.

### 4.1 CU-VEN-06 Confirmar venta

- **Actor:** Cajero (o Supervisor).
- **Precondiciones:** venta en `BORRADOR` con al menos una línea; el usuario tiene un turno abierto en una caja `ABIERTA` (CU-TES-02); existe un `periodo_contable` `ABIERTO` para la fecha (CU-CON-04).
- **Flujo principal:**
  1. El cajero elige la venta y las formas de pago.
  2. El sistema verifica que los productos y almacenes sigan activos y que haya stock (CU-INV-06).
  3. El sistema verifica que los descuentos estén dentro de la categoría del cliente o aprobados (CU-VEN-03).
  4. Ventas cambia la venta a `CONFIRMADA`.
  5. Inventario registra la salida (CU-INV-08) y, si había reserva, la marca `CONSUMIDA`.
  6. Facturación emite la factura con emisor, receptor y cuenta por cobrar (CU-FAC-01).
  7. Tesorería registra cada pago y su movimiento de dinero `COBRO` (CU-TES-04).
  8. Contabilidad registra la operación y el asiento de la venta y de cada cobro (CU-CON-06).
- **Flujos alternos:**
  - 2a. No hay stock suficiente: se cancela todo y se muestra qué producto falta.
  - 3a. El descuento supera la categoría y el usuario no puede aprobarlo: se pide al supervisor.
  - 7a. Los pagos no cubren el total: el saldo queda a crédito si `fecha_vencimiento` es posterior a hoy y la deuda no supera `cliente.limite_credito`; Tesorería abre la cartera (CU-TES-07).
- **Postcondiciones:** venta `CONFIRMADA`, stock descontado, factura `EMITIDA`, cobros y asientos registrados.

### 4.2 CU-VEN-07 Anular venta

- **Actor:** Supervisor de ventas.
- **Precondiciones:** la venta está `CONFIRMADA` y no tiene devoluciones `PENDIENTE` ni `APROBADA`; hay un período contable abierto.
- **Flujo principal:**
  1. El supervisor indica el motivo (obligatorio).
  2. Facturación anula la factura (CU-FAC-03); la cuenta por cobrar queda anulada.
  3. Inventario crea una devolución `ANULACION` ya aprobada y reingresa el stock (CU-INV-09).
  4. Tesorería devuelve cada cobro con un movimiento `DEVOLUCION` (CU-TES-05).
  5. Contabilidad registra el contra-asiento con la fecha de hoy (CU-CON-09).
  6. Ventas cambia la venta a `ANULADA`.
- **Flujo alterno:** 0a. Si la venta está en `BORRADOR`, se anula sin efectos contables y se cancela su reserva activa.
- **Postcondiciones:** venta y factura anuladas, stock y dinero devueltos, contabilidad revertida.

### 4.3 CU-INV-09 Devolver producto

- **Actor:** Encargado de inventario; aprueba el Supervisor (CU-INV-10).
- **Precondiciones:** la venta está `CONFIRMADA` (CU-VEN-09) o la factura tiene una garantía vigente (CU-FAC-07).
- **Flujo principal:**
  1. El encargado registra la devolución con su motivo y los productos (`devolucion`, `detalle_devolucion`).
  2. El supervisor la aprueba.
  3. Por cada línea con `reintegrar_stock = 1`, Inventario registra una `ENTRADA` en el kardex.
  4. Tesorería devuelve el dinero al cliente (CU-TES-05).
  5. Contabilidad registra el egreso (CU-CON-06).
- **Flujo alterno:** 3a. Si es reposición por garantía, no se devuelve dinero: se entrega un producto nuevo (`SALIDA`).
- **Postcondiciones:** stock y caja ajustados; la venta sigue `CONFIRMADA`.

### 4.4 CU-TES-03 Cerrar turno y arquear caja

- **Actor:** Tesorero.
- **Precondiciones:** el turno está abierto (`hora_cierre` vacía).
- **Flujo principal:**
  1. El tesorero elige el turno.
  2. El sistema obtiene las ventas del turno (CU-VEN-10) y los cobros por forma de pago (`movimiento_dinero` de la caja).
  3. El tesorero ingresa el efectivo contado.
  4. El sistema muestra la diferencia entre lo esperado y lo contado.
  5. El tesorero cierra el turno (`hora_cierre`).
- **Flujo alterno:** 4a. Si hay diferencia, se registra la observación antes de cerrar.
- **Postcondiciones:** turno cerrado; desde ese momento no se pueden registrar ventas en él.

### 4.5 CU-RRH-08 Gestionar nómina

- **Actor:** Jefe de RRHH.
- **Precondiciones:** existe un `periodo_nomina` `ABIERTO`; los empleados están `ACTIVO`.
- **Flujo principal:**
  1. El jefe genera la nómina del período: una fila de `nomina_empleado` por empleado con su `salario_base`.
  2. Registra bonificaciones y descuentos (`movimiento_nomina`), usando asistencia, permisos y vacaciones.
  3. Aprueba la nómina.
  4. Contabilidad registra la operación de nómina (CU-CON-06).
  5. Tesorería registra el pago de cada sueldo (CU-TES-06).
- **Postcondiciones:** nómina pagada y contabilizada; período cerrado.

### 4.6 CU-REP-02 Solicitar reporte

- **Actor:** cualquier rol con acceso al reporte.
- **Precondiciones:** el reporte está activo en `reportes_catalogo`.
- **Flujo principal:**
  1. El usuario elige el reporte y los filtros (CU-REP-01).
  2. El sistema valida los límites del rol (CU-REP-06): rango máximo de días, permiso para exportar y enmascaramiento de datos.
  3. El sistema busca el resultado en caché (CU-REP-08) o lo calcula (CU-REP-03).
  4. El sistema muestra o exporta el documento (CU-REP-04).
  5. El sistema registra el acceso (CU-REP-07).
- **Flujo alterno:** 2a. Si el rango de fechas supera lo permitido o el rol no puede exportar, se rechaza y se registra `ACCESO_DENEGADO`.
- **Postcondiciones:** `reporte`, `filtro_reporte` y `auditoria_acceso` registrados.

### 4.7 CU-INV-12 Aprobar y recibir reposición

- **Actor:** Administrador.
- **Precondiciones:** la reposición está `PENDIENTE` (CU-INV-11).
- **Flujo principal:**
  1. El administrador aprueba la reposición.
  2. Al recibir la mercadería, Inventario registra una `ENTRADA` por línea con su costo unitario.
  3. Contabilidad registra la compra (CU-CON-06).
- **Postcondiciones:** stock aumentado y compra contabilizada.
