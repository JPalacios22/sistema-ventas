using System.ComponentModel.DataAnnotations;

namespace VentasSistema.Web.Modulos.Inventario.Modelos;

public sealed class ProductoInventario
{
    public int Id { get; set; }
    [Required, StringLength(50)] public string CodigoSku { get; set; } = "";
    [Required, StringLength(150)] public string Nombre { get; set; } = "";
    public string? Descripcion { get; set; }
    [Required] public string Tipo { get; set; } = "BIEN";
    [Range(0, 9999999999999.99)] public decimal PrecioUnitario { get; set; }
    [Range(0, 9999999999999.99)] public decimal CostoUnitario { get; set; }
    [Range(0, 100)] public decimal TasaIva { get; set; } = 15;
    public bool Activo { get; set; } = true;
}

public sealed class AlmacenInventario
{
    public int Id { get; set; }
    [Required, StringLength(30)] public string Codigo { get; set; } = "";
    [Required, StringLength(100)] public string Nombre { get; set; } = "";
    [StringLength(250)] public string? Direccion { get; set; }
    public bool Activo { get; set; } = true;
}

public sealed class DetalleInventario
{
    public int ProductoId { get; set; }
    public int AlmacenId { get; set; }
    [Range(1, int.MaxValue)] public int Cantidad { get; set; } = 1;
    [Range(0, 9999999999999.99)] public decimal CostoUnitario { get; set; }
    [StringLength(30)] public string Condicion { get; set; } = "Buen estado";
    public bool ReintegrarStock { get; set; } = true;
}

public sealed class MovimientoInventario
{
    public int Id { get; set; }
    public int ProductoId { get; set; }
    public int AlmacenId { get; set; }
    public string Tipo { get; set; } = "ENTRADA";
    public string Motivo { get; set; } = "INVENTARIO_INICIAL";
    public int Cantidad { get; set; }
    public decimal CostoUnitario { get; set; }
    public string Observacion { get; set; } = "";
    public DateTime Fecha { get; set; }
    public int? ReposicionId { get; set; }
    public int? ReservaId { get; set; }
    public int? DevolucionId { get; set; }
}

public sealed class ReposicionInventario
{
    public int Id { get; set; }
    public int ProveedorId { get; set; }
    public string Proveedor { get; set; } = "";
    public string Estado { get; set; } = "PENDIENTE";
    public string Observacion { get; set; } = "";
    public DateTime Fecha { get; set; }
    public List<DetalleInventario> Detalles { get; set; } = [];
}

public sealed class ReservaInventario
{
    public int Id { get; set; }
    public int ClienteId { get; set; }
    public string Cliente { get; set; } = "";
    public int? VentaId { get; set; }
    public DateTime? Expira { get; set; }
    public string Estado { get; set; } = "ACTIVA";
    public string Observacion { get; set; } = "";
    public DateTime Fecha { get; set; }
    public List<DetalleInventario> Detalles { get; set; } = [];
}

public sealed class DevolucionInventario
{
    public int Id { get; set; }
    public int VentaId { get; set; }
    public int? GarantiaId { get; set; }
    public string Tipo { get; set; } = "CLIENTE";
    public string Motivo { get; set; } = "";
    public string Estado { get; set; } = "PENDIENTE";
    public DateTime Fecha { get; set; }
    public List<DetalleInventario> Detalles { get; set; } = [];
}

public sealed record ExistenciaInventario(int ProductoId, int AlmacenId, int Fisico, int Reservado, int Disponible);
public sealed record AuditoriaInventario(DateTime Fecha, string Accion, string Motivo);
public sealed record LineaReporteInventario(MovimientoInventario Movimiento, int SaldoAnterior, int SaldoPosterior, decimal Valor);

public sealed class FormInventario
{
    public string Codigo { get; set; } = "";
    public string Nombre { get; set; } = "";
    public string? Direccion { get; set; }
    public string? Descripcion { get; set; }
    public string Tipo { get; set; } = "BIEN";
    public decimal Precio { get; set; }
    public decimal Costo { get; set; }
    public decimal Iva { get; set; } = 15;
    public int ProductoId { get; set; }
    public int AlmacenId { get; set; }
    public int Cantidad { get; set; } = 1;
    public string TipoMovimiento { get; set; } = "ENTRADA";
    public string TipoDevolucion { get; set; } = "CLIENTE";
    public string MotivoMovimiento { get; set; } = "AJUSTE";
    public string Observacion { get; set; } = "";
    public int ReferenciaId { get; set; }
    public int? VentaId { get; set; }
    public int? GarantiaId { get; set; }
    public DateTime? Expira { get; set; }
    public string Condicion { get; set; } = "Buen estado";
    public bool Reintegrar { get; set; } = true;
}
