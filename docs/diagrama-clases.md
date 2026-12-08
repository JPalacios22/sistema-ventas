# Diagrama de clases — Sistema de Ventas

Generado desde `SistemaVentasUnificado.sql` (MySQL, base `sistema_ventas`): una clase por tabla, con los mismos nombres que las entidades de
`src/VentasSistema.Api` (`Modulos/<Módulo>/Entidades`). Las flechas son claves foráneas (`*` muchos, `1` uno, `0..1` opcional);
el rombo une una cabecera con sus detalles. Las clases marcadas `<<Módulo>>` pertenecen a otro módulo y solo se muestran como referencia.

## 1. Tablas por módulo

| Módulo | Tablas | Clases |
|---|---|---|
| Clientes | 3 | `Persona`, `Cliente`, `CategoriaCliente` |
| Inventario | 12 | `Producto`, `Almacen`, `Kardex`, `MovimientoInventario`, `Reserva`, `DetalleReserva`, `Devolucion`, `DetalleDevolucion`, `Reposicion`, `DetalleReposicion`, `Proveedor`, `CuentaProveedor` |
| Ventas | 2 | `Venta`, `DetalleVenta` |
| Facturacion | 6 | `Factura`, `FacturaEmisor`, `FacturaReceptor`, `Garantia`, `CuentaPorCobrar`, `Negocio` |
| Tesoreria | 9 | `Caja`, `Turno`, `Pago`, `MovimientoDinero`, `CarteraCobranza`, `Banco`, `CuentaBancaria`, `ProyeccionFlujo`, `FormaPago` |
| Contabilidad | 12 | `ConfiguracionContable`, `PlanCuenta`, `CuentaContable`, `PeriodoContable`, `OperacionContable`, `AsientoContable`, `DetalleAsiento`, `MovimientoContable`, `HistorialContable`, `ConfiguracionVenta`, `CajaCuentaContable`, `BancoCuentaContable` |
| RRHH | 17 | `Empleado`, `Cargo`, `Departamento`, `HorarioLaboral`, `HorarioDia`, `Asistencia`, `PermisoLaboral`, `Vacacion`, `EvaluacionDesempeno`, `PeriodoNomina`, `NominaEmpleado`, `MovimientoNomina`, `Usuario`, `Rol`, `PermisoSistema`, `RolPermisoSistema`, `ModuloSistema` |
| Reportes | 9 | `ReportesCatalogo`, `Reporte`, `FiltroReporte`, `DetalleReporte`, `EjecucionAutomatica`, `SeguridadLimites`, `AuditoriaAcceso`, `LogReporte`, `SistemaCache` |
| Compartido | 2 | `AuditoriaEspejo`, `ImportacionPendiente` |

Total: 72 tablas. `Compartido` las mantiene el coordinador del proyecto.

## 2. Dependencias entre módulos (por claves foráneas)

Cada flecha indica que tablas de un módulo apuntan a tablas de otro; el número es la cantidad de claves foráneas.

```mermaid
flowchart LR
  Clientes -->|1| Inventario
  Clientes -->|1| RRHH
  Contabilidad -->|2| Facturacion
  Contabilidad -->|1| Inventario
  Contabilidad -->|5| RRHH
  Contabilidad -->|3| Tesoreria
  Facturacion -->|1| RRHH
  Facturacion -->|1| Ventas
  Inventario -->|2| Clientes
  Inventario -->|1| Facturacion
  Inventario -->|7| RRHH
  Inventario -->|1| Tesoreria
  Inventario -->|3| Ventas
  RRHH -->|2| Clientes
  Reportes -->|1| Clientes
  Reportes -->|2| Contabilidad
  Reportes -->|1| Facturacion
  Reportes -->|1| Inventario
  Reportes -->|7| RRHH
  Reportes -->|1| Tesoreria
  Reportes -->|1| Ventas
  Tesoreria -->|3| Contabilidad
  Tesoreria -->|4| Facturacion
  Tesoreria -->|1| Inventario
  Tesoreria -->|1| RRHH
  Ventas -->|1| Clientes
  Ventas -->|2| Inventario
  Ventas -->|1| RRHH
  Ventas -->|1| Tesoreria
```

## 3. Clientes

```mermaid
classDiagram
  class Persona {
    +long IdPersona
    +string TipoIdentificacion
    +string NumeroIdentificacion
    +string NombresRazonSocial
    +string? Apellidos
    +string? Correo
    +string? Telefono
    +string? Direccion
    +bool Activo
    +DateTime FechaRegistro
    +DateTime FechaActualizacion
  }
  class Cliente {
    +long IdCliente
    +long IdCategoriaCliente
    +long? IdEmpleadoAsociado
    +long? IdProveedorAsociado
    +int PuntosAcumulados
    +decimal LimiteCredito
    +string? PreferenciaContacto
    +DateOnly? FechaNacimiento
  }
  class CategoriaCliente {
    +long IdCategoriaCliente
    +string NombreCategoria
    +decimal PorcentajeDescuentoBase
    +int PuntosRequeridos
    +string? Descripcion
  }
  Cliente "0..1" --> "1" Persona : id_cliente
  Cliente "*" --> "0..1" Empleado : id_empleado_asociado
  Cliente "*" --> "0..1" Proveedor : id_proveedor_asociado
  Cliente "*" --> "1" CategoriaCliente : id_categoria_cliente
  class Empleado {
    <<RRHH>>
  }
  class Proveedor {
    <<Inventario>>
  }
```

## 4. Inventario

```mermaid
classDiagram
  class Producto {
    +long IdProducto
    +string CodigoSku
    +string Nombre
    +string? Descripcion
    +string Tipo
    +decimal PrecioUnitario
    +decimal CostoUnitario
    +decimal TasaIva
    +bool EstaActivo
  }
  class Almacen {
    +long IdAlmacen
    +string Codigo
    +string Nombre
    +string? Direccion
    +bool Activo
  }
  class Kardex {
    +long IdKardex
    +long IdProducto
    +long IdAlmacen
    +long IdUsuarioCreador
    +DateTime FechaApertura
  }
  class MovimientoInventario {
    +long IdMovimientoInventario
    +long IdKardex
    +long IdUsuario
    +long? IdReserva
    +long? IdDevolucion
    +long? IdReposicion
    +long? IdDetalleVenta
    +string TipoMovimiento
    +string MotivoMovimiento
    +int Cantidad
    +decimal CostoUnitario
    +string? Observacion
    +DateTime FechaMovimiento
  }
  class Reserva {
    +long IdReserva
    +long IdUsuario
    +long IdCliente
    +long? IdVenta
    +DateTime FechaReserva
    +DateTime? FechaExpiracion
    +string Estado
    +string? Observacion
  }
  class DetalleReserva {
    +long IdDetalleReserva
    +long IdReserva
    +long IdProducto
    +long IdAlmacen
    +int Cantidad
  }
  class Devolucion {
    +long IdDevolucion
    +long IdUsuarioRegistra
    +long? IdUsuarioAprueba
    +long? IdVenta
    +long? IdGarantia
    +string? TipoDevolucion
    +string Estado
    +string? Motivo
    +DateTime FechaDevolucion
  }
  class DetalleDevolucion {
    +long IdDetalleDevolucion
    +long IdDevolucion
    +long IdProducto
    +long IdAlmacen
    +int Cantidad
    +string? CondicionProducto
    +bool ReintegrarStock
  }
  class Reposicion {
    +long IdReposicion
    +long IdUsuarioSolicita
    +long? IdUsuarioAprueba
    +long? IdProveedor
    +DateTime FechaSolicitud
    +string Estado
    +string? Observacion
  }
  class DetalleReposicion {
    +long IdDetalleReposicion
    +long IdReposicion
    +long IdProducto
    +long IdAlmacen
    +int Cantidad
    +decimal CostoUnitario
  }
  class Proveedor {
    +long IdProveedor
    +long IdPersona
    +string NombreEmpresaComercial
    +string? NombreContacto
    +string? RubroActividad
    +int DiasCredito
    +string? SitioWeb
  }
  class CuentaProveedor {
    +long IdCuentaProveedor
    +long IdProveedor
    +long? IdBanco
    +string NumeroCuenta
  }
  Kardex "*" --> "1" Producto : id_producto
  Kardex "*" --> "1" Almacen : id_almacen
  Kardex "*" --> "1" Usuario : id_usuario_creador
  MovimientoInventario "*" --> "1" Kardex : id_kardex
  MovimientoInventario "*" --> "1" Usuario : id_usuario
  MovimientoInventario "*" --> "0..1" Reserva : id_reserva
  MovimientoInventario "*" --> "0..1" Devolucion : id_devolucion
  MovimientoInventario "*" --> "0..1" Reposicion : id_reposicion
  MovimientoInventario "0..1" --> "0..1" DetalleVenta : id_detalle_venta
  Reserva "*" --> "1" Usuario : id_usuario
  Reserva "*" --> "1" Cliente : id_cliente
  Reserva "0..1" --> "0..1" Venta : id_venta
  Reserva "1" *-- "*" DetalleReserva : Detalles
  DetalleReserva "*" --> "1" Producto : id_producto
  DetalleReserva "*" --> "1" Almacen : id_almacen
  Devolucion "*" --> "1" Usuario : id_usuario_registra
  Devolucion "*" --> "0..1" Usuario : id_usuario_aprueba
  Devolucion "*" --> "0..1" Venta : id_venta
  Devolucion "*" --> "0..1" Garantia : id_garantia
  Devolucion "1" *-- "*" DetalleDevolucion : Detalles
  DetalleDevolucion "*" --> "1" Producto : id_producto
  DetalleDevolucion "*" --> "1" Almacen : id_almacen
  Reposicion "*" --> "1" Usuario : id_usuario_solicita
  Reposicion "*" --> "0..1" Usuario : id_usuario_aprueba
  Reposicion "*" --> "0..1" Proveedor : id_proveedor
  Reposicion "1" *-- "*" DetalleReposicion : Detalles
  DetalleReposicion "*" --> "1" Producto : id_producto
  DetalleReposicion "*" --> "1" Almacen : id_almacen
  Proveedor "0..1" --> "1" Persona : id_persona
  CuentaProveedor "*" --> "1" Proveedor : id_proveedor
  CuentaProveedor "*" --> "0..1" Banco : id_banco
  class Banco {
    <<Tesoreria>>
  }
  class Cliente {
    <<Clientes>>
  }
  class DetalleVenta {
    <<Ventas>>
  }
  class Garantia {
    <<Facturacion>>
  }
  class Persona {
    <<Clientes>>
  }
  class Usuario {
    <<RRHH>>
  }
  class Venta {
    <<Ventas>>
  }
```

## 5. Ventas

```mermaid
classDiagram
  class Venta {
    +long IdVenta
    +long IdCliente
    +long IdTurno
    +long IdUsuario
    +DateTime Fecha
    +string Estado
  }
  class DetalleVenta {
    +long IdDetalleVenta
    +long IdVenta
    +long IdProducto
    +long? IdAlmacen
    +int Cantidad
    +decimal PrecioUnitario
    +string DescripcionAplicada
    +decimal PorcentajeDescuento
    +decimal TasaIva
    +decimal CostoUnitario
  }
  Venta "*" --> "1" Cliente : id_cliente
  Venta "*" --> "1" Turno : id_turno
  Venta "*" --> "1" Usuario : id_usuario
  Venta "1" *-- "*" DetalleVenta : Detalles
  DetalleVenta "*" --> "1" Producto : id_producto
  DetalleVenta "*" --> "0..1" Almacen : id_almacen
  class Almacen {
    <<Inventario>>
  }
  class Cliente {
    <<Clientes>>
  }
  class Producto {
    <<Inventario>>
  }
  class Turno {
    <<Tesoreria>>
  }
  class Usuario {
    <<RRHH>>
  }
```

## 6. Facturacion

```mermaid
classDiagram
  class Factura {
    +long IdFactura
    +long IdVenta
    +long IdNegocio
    +long IdEncargado
    +DateTime FechaEmision
    +string NumeroComprobante
    +string EstadoFactura
  }
  class FacturaEmisor {
    +long IdFactura
    +string Ruc
    +string RazonSocial
    +string DireccionMatriz
    +string? TelefonoContacto
    +string? CorreoInstitucional
  }
  class FacturaReceptor {
    +long IdFactura
    +string TipoIdentificacion
    +string NumeroIdentificacion
    +string NombreRazonSocial
    +string? Direccion
    +string? Telefono
    +string? Correo
  }
  class Garantia {
    +long IdGarantia
    +long IdFactura
    +DateOnly FechaInicioVigencia
    +DateOnly FechaExpiracion
    +string CodigoGarantia
    +string TerminosCondiciones
  }
  class CuentaPorCobrar {
    +long IdCuentaPorCobrar
    +long IdFactura
    +DateOnly FechaVencimiento
  }
  class Negocio {
    +long IdNegocio
    +string Ruc
    +string RazonSocial
    +string DireccionMatriz
    +string? TelefonoContacto
    +string? CorreoInstitucional
  }
  Factura "0..1" --> "1" Venta : id_venta
  Factura "*" --> "1" Negocio : id_negocio
  Factura "*" --> "1" Empleado : id_encargado
  FacturaEmisor "0..1" --> "1" Factura : id_factura
  FacturaReceptor "0..1" --> "1" Factura : id_factura
  Garantia "*" --> "1" Factura : id_factura
  CuentaPorCobrar "0..1" --> "1" Factura : id_factura
  class Empleado {
    <<RRHH>>
  }
  class Venta {
    <<Ventas>>
  }
```

## 7. Tesoreria

```mermaid
classDiagram
  class Caja {
    +long IdCaja
    +string NombreCaja
    +string Estado
    +decimal SaldoInicial
  }
  class Turno {
    +long IdTurno
    +long IdCaja
    +long IdEmpleado
    +DateTime HoraApertura
    +DateTime? HoraCierre
  }
  class Pago {
    +long IdPago
    +long IdFactura
    +long IdFormaPago
    +DateTime FechaHoraPago
    +string? ReferenciaBancaria
  }
  class MovimientoDinero {
    +long IdMovimientoDinero
    +long? IdCaja
    +long? IdCuentaBancaria
    +long? IdPago
    +long? IdDevolucion
    +long? IdGarantia
    +long? IdAsiento
    +string TipoOperacion
    +decimal Monto
    +DateTime FechaHora
  }
  class CarteraCobranza {
    +long IdCarteraCobranza
    +long IdCuentaCobrar
    +string NivelRiesgo
  }
  class Banco {
    +long IdBanco
    +string Nombre
  }
  class CuentaBancaria {
    +long IdCuentaBancaria
    +string NumeroCuenta
    +long IdBanco
    +decimal SaldoInicial
  }
  class ProyeccionFlujo {
    +long IdProyeccionFlujo
    +DateOnly Periodo
    +decimal LiquidezProyectada
    +long? IdCaja
    +long? IdCuentaBancaria
    +long? IdCartera
    +long? IdFactura
    +long? IdHistorial
    +long? IdAsiento
  }
  class FormaPago {
    +long IdFormaPago
    +string Nombre
  }
  Turno "*" --> "1" Caja : id_caja
  Turno "*" --> "1" Empleado : id_empleado
  Pago "*" --> "1" Factura : id_factura
  Pago "*" --> "1" FormaPago : id_forma_pago
  MovimientoDinero "*" --> "0..1" Caja : id_caja
  MovimientoDinero "*" --> "0..1" CuentaBancaria : id_cuenta_bancaria
  MovimientoDinero "0..1" --> "0..1" Pago : id_pago
  MovimientoDinero "*" --> "0..1" Devolucion : id_devolucion
  MovimientoDinero "*" --> "0..1" Garantia : id_garantia
  MovimientoDinero "0..1" --> "0..1" AsientoContable : id_asiento
  CarteraCobranza "0..1" --> "1" CuentaPorCobrar : id_cuenta_cobrar
  CuentaBancaria "*" --> "1" Banco : id_banco
  ProyeccionFlujo "*" --> "0..1" Caja : id_caja
  ProyeccionFlujo "*" --> "0..1" CuentaBancaria : id_cuenta_bancaria
  ProyeccionFlujo "*" --> "0..1" CarteraCobranza : id_cartera
  ProyeccionFlujo "*" --> "0..1" Factura : id_factura
  ProyeccionFlujo "*" --> "0..1" HistorialContable : id_historial
  ProyeccionFlujo "*" --> "0..1" AsientoContable : id_asiento
  class AsientoContable {
    <<Contabilidad>>
  }
  class CuentaPorCobrar {
    <<Facturacion>>
  }
  class Devolucion {
    <<Inventario>>
  }
  class Empleado {
    <<RRHH>>
  }
  class Factura {
    <<Facturacion>>
  }
  class Garantia {
    <<Facturacion>>
  }
  class HistorialContable {
    <<Contabilidad>>
  }
```

## 8. Contabilidad

```mermaid
classDiagram
  class ConfiguracionContable {
    +long IdConfiguracionContable
    +long IdUsuario
    +string Moneda
    +string? Descripcion
    +DateTime FechaConfiguracion
    +bool Estado
  }
  class PlanCuenta {
    +long IdPlanCuenta
    +long IdConfiguracion
    +string Nombre
    +string? Descripcion
    +bool Estado
  }
  class CuentaContable {
    +long IdCuentaContable
    +long IdPlan
    +long? IdCuentaPadre
    +string Codigo
    +string Nombre
    +string Tipo
    +string Naturaleza
    +bool Estado
  }
  class PeriodoContable {
    +long IdPeriodoContable
    +DateOnly FechaInicio
    +DateOnly FechaFin
    +string Estado
    +DateTime? FechaValidacion
    +long? IdUsuarioValidador
  }
  class OperacionContable {
    +long IdOperacionContable
    +long IdPeriodo
    +long IdUsuario
    +DateOnly Fecha
    +string TipoOperacion
    +string? Descripcion
    +decimal Monto
    +long? IdFactura
    +long? IdNomina
    +long? IdKardex
    +string Estado
  }
  class AsientoContable {
    +long IdAsientoContable
    +long IdOperacion
    +DateOnly Fecha
    +string? Descripcion
    +string Estado
  }
  class DetalleAsiento {
    +long IdDetalleAsiento
    +long IdAsiento
    +long IdCuenta
    +string? Descripcion
    +decimal Debe
    +decimal Haber
  }
  class MovimientoContable {
    +long IdMovimientoContable
    +long IdOperacion
    +DateOnly Fecha
    +string Tipo
    +string? Concepto
    +decimal Monto
    +long? IdMovimientoDinero
    +bool Estado
  }
  class HistorialContable {
    +long IdHistorialContable
    +long IdUsuario
    +long IdOperacion
    +DateTime FechaRegistro
    +string Accion
    +string? Descripcion
  }
  class ConfiguracionVenta {
    +long IdConfiguracionVenta
    +long IdNegocio
    +long IdCuentaCxc
    +long IdCuentaIngreso
    +long IdCuentaIva
    +long IdCuentaCosto
    +long IdCuentaInventario
  }
  class CajaCuentaContable {
    +long IdCaja
    +long IdCuenta
  }
  class BancoCuentaContable {
    +long IdCuentaBancaria
    +long IdCuenta
  }
  ConfiguracionContable "*" --> "1" Usuario : id_usuario
  PlanCuenta "*" --> "1" ConfiguracionContable : id_configuracion
  CuentaContable "*" --> "1" PlanCuenta : id_plan
  PeriodoContable "*" --> "0..1" Usuario : id_usuario_validador
  OperacionContable "*" --> "1" PeriodoContable : id_periodo
  OperacionContable "*" --> "1" Usuario : id_usuario
  OperacionContable "*" --> "0..1" Factura : id_factura
  OperacionContable "*" --> "0..1" NominaEmpleado : id_nomina
  OperacionContable "*" --> "0..1" Kardex : id_kardex
  AsientoContable "*" --> "1" OperacionContable : id_operacion
  AsientoContable "1" *-- "*" DetalleAsiento : Detalles
  DetalleAsiento "*" --> "1" CuentaContable : id_cuenta
  MovimientoContable "*" --> "1" OperacionContable : id_operacion
  MovimientoContable "*" --> "0..1" MovimientoDinero : id_movimiento_dinero
  HistorialContable "*" --> "1" Usuario : id_usuario
  HistorialContable "*" --> "1" OperacionContable : id_operacion
  ConfiguracionVenta "0..1" --> "1" Negocio : id_negocio
  ConfiguracionVenta "*" --> "1" CuentaContable : id_cuenta_cxc
  ConfiguracionVenta "*" --> "1" CuentaContable : id_cuenta_ingreso
  ConfiguracionVenta "*" --> "1" CuentaContable : id_cuenta_iva
  ConfiguracionVenta "*" --> "1" CuentaContable : id_cuenta_costo
  ConfiguracionVenta "*" --> "1" CuentaContable : id_cuenta_inventario
  CajaCuentaContable "0..1" --> "1" Caja : id_caja
  CajaCuentaContable "*" --> "1" CuentaContable : id_cuenta
  BancoCuentaContable "0..1" --> "1" CuentaBancaria : id_cuenta_bancaria
  BancoCuentaContable "*" --> "1" CuentaContable : id_cuenta
  class Caja {
    <<Tesoreria>>
  }
  class CuentaBancaria {
    <<Tesoreria>>
  }
  class Factura {
    <<Facturacion>>
  }
  class Kardex {
    <<Inventario>>
  }
  class MovimientoDinero {
    <<Tesoreria>>
  }
  class Negocio {
    <<Facturacion>>
  }
  class NominaEmpleado {
    <<RRHH>>
  }
  class Usuario {
    <<RRHH>>
  }
```

## 9. RRHH

```mermaid
classDiagram
  class Empleado {
    +long IdEmpleado
    +long IdPersona
    +long IdCargo
    +long IdDepartamento
    +long? IdHorario
    +string CodigoEmpleado
    +DateOnly FechaIngreso
    +decimal Salario
    +string? TipoContrato
    +string? NumeroSeguroSocial
    +string Estado
  }
  class Cargo {
    +long IdCargo
    +string Nombre
    +string? Descripcion
  }
  class Departamento {
    +long IdDepartamento
    +string Nombre
    +string? Descripcion
  }
  class HorarioLaboral {
    +long IdHorarioLaboral
    +TimeOnly HoraEntrada
    +TimeOnly HoraSalida
  }
  class HorarioDia {
    +long IdHorario
    +sbyte DiaSemana
  }
  class Asistencia {
    +long IdAsistencia
    +long IdEmpleado
    +DateOnly Fecha
    +TimeOnly? HoraEntrada
    +TimeOnly? HoraSalida
    +string Estado
  }
  class PermisoLaboral {
    +long IdPermisoLaboral
    +long IdEmpleado
    +DateOnly FechaInicio
    +DateOnly FechaFin
    +string Estado
    +string Motivo
  }
  class Vacacion {
    +long IdVacacion
    +long IdEmpleado
    +DateOnly FechaInicio
    +DateOnly FechaFin
    +string Estado
    +int DiasSolicitados
  }
  class EvaluacionDesempeno {
    +long IdEvaluacionDesempeno
    +long IdEmpleado
    +long? IdEvaluador
    +DateOnly Fecha
    +decimal Calificacion
    +string? Observaciones
  }
  class PeriodoNomina {
    +long IdPeriodoNomina
    +DateOnly FechaInicio
    +DateOnly FechaFin
    +string Estado
  }
  class NominaEmpleado {
    +long IdNominaEmpleado
    +long IdEmpleado
    +long IdPeriodo
    +decimal SalarioBase
    +string Estado
  }
  class MovimientoNomina {
    +long IdMovimientoNomina
    +long IdNomina
    +string Tipo
    +string Concepto
    +decimal Monto
  }
  class Usuario {
    +long IdUsuario
    +long IdPersona
    +long IdRol
    +string NombreUsuario
    +string ContrasenaHash
    +DateTime FechaCreacion
    +string Estado
  }
  class Rol {
    +long IdRol
    +string Nombre
    +string? Descripcion
    +bool Estado
  }
  class PermisoSistema {
    +long IdPermisoSistema
    +long IdModulo
    +string Accion
  }
  class RolPermisoSistema {
    +long IdRol
    +long IdPermisoSistema
  }
  class ModuloSistema {
    +long IdModuloSistema
    +string Nombre
  }
  Empleado "*" --> "0..1" HorarioLaboral : id_horario
  Empleado "0..1" --> "1" Persona : id_persona
  Empleado "*" --> "1" Cargo : id_cargo
  Empleado "*" --> "1" Departamento : id_departamento
  HorarioLaboral "1" *-- "*" HorarioDia : Dias
  Asistencia "*" --> "1" Empleado : id_empleado
  PermisoLaboral "*" --> "1" Empleado : id_empleado
  Vacacion "*" --> "1" Empleado : id_empleado
  EvaluacionDesempeno "*" --> "1" Empleado : id_empleado
  EvaluacionDesempeno "*" --> "0..1" Empleado : id_evaluador
  NominaEmpleado "*" --> "1" Empleado : id_empleado
  NominaEmpleado "*" --> "1" PeriodoNomina : id_periodo
  NominaEmpleado "1" *-- "*" MovimientoNomina : Movimientos
  Usuario "0..1" --> "1" Persona : id_persona
  Usuario "*" --> "1" Rol : id_rol
  PermisoSistema "*" --> "1" ModuloSistema : id_modulo
  RolPermisoSistema "*" --> "1" Rol : id_rol
  RolPermisoSistema "*" --> "1" PermisoSistema : id_permiso_sistema
  class Persona {
    <<Clientes>>
  }
```

## 10. Reportes

```mermaid
classDiagram
  class ReportesCatalogo {
    +long IdReportesCatalogo
    +long IdModulo
    +string CodigoReporte
    +string NombreReporte
    +string? Descripcion
    +bool Activo
    +DateTime FechaCreacion
  }
  class Reporte {
    +long IdReporte
    +long IdCatalogo
    +long IdUsuario
    +DateTime FechaGeneracion
    +string FormatoSalida
    +string Estado
    +string? RutaDocumento
  }
  class FiltroReporte {
    +long IdFiltroReporte
    +long IdReporte
    +long IdModulo
    +DateOnly FechaInicio
    +DateOnly FechaFin
    +string? RangoComparacion
    +string? CriteriosExtra
  }
  class DetalleReporte {
    +long IdDetalleReporte
    +long IdReporte
    +long? IdKardex
    +long? IdOperacionContab
    +long? IdHistorialContab
    +long? IdVenta
    +long? IdFactura
    +long? IdCliente
    +long? IdCaja
    +string? CodigoReferencia
    +string DescripcionMovimiento
    +int Cantidad
    +decimal ValorTotal
  }
  class EjecucionAutomatica {
    +long IdEjecucionAutomatica
    +long IdCatalogo
    +long IdUsuario
    +TimeOnly HoraProgramada
    +string Frecuencia
    +string EstadoProceso
    +DateTime? UltimaEjecucion
  }
  class SeguridadLimites {
    +long IdSeguridadLimites
    +long IdCatalogo
    +long IdRol
    +int RangoMaximoDias
    +bool PermisoExportar
    +bool EnmascararDatosSensibles
    +bool Estado
  }
  class AuditoriaAcceso {
    +long IdAuditoriaAcceso
    +long IdUsuario
    +long? IdReporte
    +DateTime FechaHora
    +string ModuloConsultado
    +string TipoAccion
    +string? IpOrigen
    +string? AlertaGenerada
  }
  class LogReporte {
    +long IdLogReporte
    +long IdEmpleado
    +string TipoReporte
    +string? ParametrosFiltro
    +DateTime FechaGeneracion
  }
  class SistemaCache {
    +long IdSistemaCache
    +long IdCatalogo
    +string HashConsulta
    +string DatosJson
    +int TiempoExpiracion
    +int FrecuenciaConsulta
    +DateTime FechaCreacion
    +DateTime FechaExpiracion
  }
  ReportesCatalogo "*" --> "1" ModuloSistema : id_modulo
  Reporte "*" --> "1" ReportesCatalogo : id_catalogo
  Reporte "*" --> "1" Usuario : id_usuario
  Reporte "1" *-- "*" DetalleReporte : Detalles
  FiltroReporte "*" --> "1" Reporte : id_reporte
  FiltroReporte "*" --> "1" ModuloSistema : id_modulo
  DetalleReporte "*" --> "0..1" Kardex : id_kardex
  DetalleReporte "*" --> "0..1" OperacionContable : id_operacion_contab
  DetalleReporte "*" --> "0..1" HistorialContable : id_historial_contab
  DetalleReporte "*" --> "0..1" Venta : id_venta
  DetalleReporte "*" --> "0..1" Factura : id_factura
  DetalleReporte "*" --> "0..1" Cliente : id_cliente
  DetalleReporte "*" --> "0..1" Caja : id_caja
  EjecucionAutomatica "*" --> "1" ReportesCatalogo : id_catalogo
  EjecucionAutomatica "*" --> "1" Usuario : id_usuario
  SeguridadLimites "*" --> "1" ReportesCatalogo : id_catalogo
  SeguridadLimites "*" --> "1" Rol : id_rol
  AuditoriaAcceso "*" --> "1" Usuario : id_usuario
  AuditoriaAcceso "*" --> "0..1" Reporte : id_reporte
  LogReporte "*" --> "1" Empleado : id_empleado
  SistemaCache "*" --> "1" ReportesCatalogo : id_catalogo
  class Caja {
    <<Tesoreria>>
  }
  class Cliente {
    <<Clientes>>
  }
  class Empleado {
    <<RRHH>>
  }
  class Factura {
    <<Facturacion>>
  }
  class HistorialContable {
    <<Contabilidad>>
  }
  class Kardex {
    <<Inventario>>
  }
  class ModuloSistema {
    <<RRHH>>
  }
  class OperacionContable {
    <<Contabilidad>>
  }
  class Rol {
    <<RRHH>>
  }
  class Usuario {
    <<RRHH>>
  }
  class Venta {
    <<Ventas>>
  }
```

## 11. Compartido

```mermaid
classDiagram
  class AuditoriaEspejo {
    +long IdAuditoria
    +string TablaAfectada
    +string ClaveRegistro
    +string Operacion
    +string? ValorAnterior
    +string? ValorNuevo
    +string UsuarioMysql
    +string? UsuarioAplicacion
    +long? IdUsuarioAplicacion
    +string? IpOrigen
    +string? Motivo
    +DateTime FechaHora
  }
  class ImportacionPendiente {
    +long IdImportacionPendiente
    +string Archivo
    +string TablaOrigen
    +string ClaveOrigen
    +string RegistroOriginal
    +string Motivo
    +bool Resuelto
  }
```
