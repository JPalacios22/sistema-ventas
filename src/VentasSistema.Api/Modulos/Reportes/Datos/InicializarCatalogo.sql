-- Ejecutar en sistema_ventas después de cargar los módulos desde RRHH.
-- Idempotente: escribe exclusivamente en reportes_catalogo.
START TRANSACTION;
INSERT INTO reportes_catalogo (id_modulo, codigo_reporte, nombre_reporte, descripcion, activo)
SELECT m.id_modulo_sistema, origen.codigo, origen.nombre, origen.descripcion, 1
FROM (
    SELECT 'VENTAS' modulo, 'REP-VTA-001' codigo, 'Ventas por cliente y turno' nombre, 'Ventas, cantidades e importes con descuento e IVA.' descripcion
    UNION ALL SELECT 'FACTURACION', 'REP-FAC-001', 'Facturas emitidas', 'Comprobantes y totales de sus ventas asociadas.'
    UNION ALL SELECT 'INVENTARIO', 'REP-INV-001', 'Kardex físico y valorado', 'Movimientos por producto y almacén; entradas positivas y salidas negativas.'
    UNION ALL SELECT 'CONTABILIDAD', 'REP-CON-001', 'Operaciones contables', 'Operaciones del período, estado y monto registrado.'
    UNION ALL SELECT 'TESORERIA', 'REP-TES-001', 'Movimientos de tesorería', 'Cobros, pagos y devoluciones por caja o cuenta bancaria.'
    UNION ALL SELECT 'CLIENTES', 'REP-CLI-001', 'Clientes y crédito', 'Clientes registrados en el período y su límite de crédito.'
    UNION ALL SELECT 'RRHH', 'REP-RRH-001', 'Empleados y salarios', 'Ingresos de empleados en el período; datos protegidos según el rol.'
) origen
JOIN modulo_sistema m ON UPPER(m.nombre) COLLATE utf8mb4_0900_ai_ci = origen.modulo COLLATE utf8mb4_0900_ai_ci
WHERE NOT EXISTS (SELECT 1 FROM reportes_catalogo c WHERE c.codigo_reporte = origen.codigo);
COMMIT;
SELECT codigo_reporte, nombre_reporte, activo FROM reportes_catalogo ORDER BY codigo_reporte;
