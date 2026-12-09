# Ejecutar con REPORTES_TEST_CONNECTION apuntando al esquema MySQL existente que se quiere validar.
# Crea una base independiente con datos ficticios y la elimina al terminar. No cambia la base original.
$ErrorActionPreference = 'Stop'
if (-not $env:REPORTES_TEST_CONNECTION) { throw 'Configura REPORTES_TEST_CONNECTION antes de ejecutar las pruebas.' }
$repo = (Resolve-Path (Join-Path $PSScriptRoot '../../../../..')).Path
$api = Join-Path $repo 'src/VentasSistema.Api/VentasSistema.Api.csproj'
if (-not (Test-Path -LiteralPath $api)) { throw 'No se encontró el proyecto API.' }
$carpetaPruebas = Join-Path ([IO.Path]::GetTempPath()) ('codex-reportes-' + [Guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory -Path $carpetaPruebas | Out-Null
$env:REPORTES_CATALOG_SQL = Join-Path $PSScriptRoot '../Datos/InicializarCatalogo.sql'
$proyecto = '<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup><OutputType>Exe</OutputType><TargetFramework>net10.0</TargetFramework><ImplicitUsings>enable</ImplicitUsings></PropertyGroup><ItemGroup><ProjectReference Include="' + [Security.SecurityElement]::Escape($api) + '" /></ItemGroup></Project>'
Set-Content -LiteralPath (Join-Path $carpetaPruebas 'Integracion.csproj') -Value $proyecto -Encoding utf8
@'
using MySql.Data.MySqlClient;
using Microsoft.EntityFrameworkCore;
using VentasSistema.Api.Compartido;
using VentasSistema.Api.Modulos.Reportes.Servicios;
using VentasSistema.Api.Modulos.Reportes.Dtos;
using VentasSistema.Api.Modulos.Reportes.Entidades;
using VentasSistema.Api.Modulos.RRHH.Entidades;
using System.Text.Json;
using System.Diagnostics;

var cadena=Environment.GetEnvironmentVariable("REPORTES_TEST_CONNECTION") ?? throw new Exception("Configura REPORTES_TEST_CONNECTION con acceso a un MySQL de pruebas.");
var cs=new MySqlConnectionStringBuilder(cadena);
var original=cs.Database;
using var source=new MySqlConnection(cs.ConnectionString);await source.OpenAsync();
async Task<object> Scalar(MySqlConnection conn,string sql){using var c=conn.CreateCommand();c.CommandText=sql;return await c.ExecuteScalarAsync();}
async Task Exec(MySqlConnection conn,string sql){using var c=conn.CreateCommand();c.CommandText=sql;await c.ExecuteNonQueryAsync();}

var test="codex_reportes_test_"+Guid.NewGuid().ToString("N");
await Exec(source,"CREATE DATABASE `"+test+"`");
try {
cs.Database=test;
using var conn=new MySqlConnection(cs.ConnectionString);await conn.OpenAsync();
var codes=new[]{"VTA","FAC","INV","CON","TES","CLI","RRH"};

var tablas=new List<string>();using(var c=source.CreateCommand()){c.CommandText="SHOW FULL TABLES WHERE Table_type='BASE TABLE'";using var r=await c.ExecuteReaderAsync();while(await r.ReadAsync())tablas.Add(r.GetString(0));}
foreach(var table in tablas)await Exec(conn,$"CREATE TABLE `{table}` LIKE `{original}`.`{table}`");
async Task Seed(string table,Dictionary<string,object> overrides){
 var vals=new Dictionary<string,object>();
 using(var c=conn.CreateCommand()){c.CommandText="SHOW COLUMNS FROM `"+table+"`";using var r=await c.ExecuteReaderAsync();while(await r.ReadAsync()){
 var name=r.GetString(0);var type=r.GetString(1);var nullable=r.GetString(2)=="YES";var extra=r.GetString(5);
 if((extra.Contains("VIRTUAL GENERATED") || extra.Contains("STORED GENERATED")))continue;
 if(overrides.TryGetValue(name,out var value)){vals[name]=value;continue;}
 if(nullable||!r.IsDBNull(4)||extra.Contains("auto_increment"))continue;
 vals[name]= type.StartsWith("date")?new DateTime(2026,11,4):type.StartsWith("time")?"08:00:00":type.Contains("json")?"{}":type.Contains("char")||type.Contains("text")?"PRUEBA":1;
 }}
 using var cmd=conn.CreateCommand();cmd.CommandText=$"INSERT INTO `{table}` ({string.Join(',',vals.Keys.Select(k=>"`"+k+"`"))}) VALUES ({string.Join(',',vals.Keys.Select((_,i)=>"@p"+i))})";
 int n=0;foreach(var v in vals.Values)cmd.Parameters.AddWithValue("@p"+n++,v);
 await cmd.ExecuteNonQueryAsync();
}
Dictionary<string,object> V(params object[] a){var d=new Dictionary<string,object>();for(int i=0;i<a.Length;i+=2)d[(string)a[i]]=a[i+1];return d;}
var modules=new[]{"VENTAS","FACTURACION","INVENTARIO","CONTABILIDAD","TESORERIA","CLIENTES","RRHH","REPORTES"};

for(int i=0;i<modules.Length;i++)await Seed("modulo_sistema",V("id_modulo_sistema",i+1,"nombre",modules[i]));
for(int i=0;i<codes.Length;i++)await Seed("reportes_catalogo",V("id_reportes_catalogo",i+1,"id_modulo",i+1,"codigo_reporte","REP-"+codes[i]+"-001","nombre_reporte","Reporte de "+modules[i],"activo",1));
await Seed("rol",V("id_rol",1,"nombre","ADMINISTRADOR","estado",1));await Seed("rol",V("id_rol",2,"nombre","AUDITOR","estado",1));
for(int i=1;i<=3;i++)await Seed("persona",V("id_persona",i,"tipo_identificacion","CEDULA","numero_identificacion","TEST"+i,"nombres_razon_social",i==3?"Cliente de prueba":"Persona de prueba "+i,"activo",1,"fecha_registro",new DateTime(2026,11,4)));
for(int i=1;i<=2;i++)await Seed("usuario",V("id_usuario",i,"id_persona",i,"id_rol",i,"nombre_usuario","usuario_prueba_"+i,"contrasena_hash","NO_ES_UN_LOGIN","estado","ACTIVO"));
await Seed("cliente",V("id_cliente",3,"id_categoria_cliente",1,"limite_credito",300));
await Seed("cargo",V("id_cargo",1,"nombre","Analista"));await Seed("departamento",V("id_departamento",1,"nombre","Administración"));
await Seed("empleado",V("id_empleado",1,"id_persona",1,"id_cargo",1,"id_departamento",1,"codigo_empleado","EMP-TEST","salario",900,"fecha_ingreso",new DateTime(2026,11,1),"estado","ACTIVO"));
await Seed("producto",V("id_producto",1,"codigo_sku","TEST-01","nombre","Producto de prueba","tipo","BIEN","tasa_iva",15,"esta_activo",1));
await Seed("almacen",V("id_almacen",1,"codigo","ALM-TEST","nombre","Almacén de pruebas","activo",1));
await Seed("kardex",V("id_kardex",1,"id_producto",1,"id_almacen",1,"id_usuario_creador",1));
await Seed("caja",V("id_caja",1,"nombre_caja","Caja pruebas","estado","ABIERTA","saldo_inicial",0));
for(int i=1;i<=3;i++){
 var fecha=i==1?new DateTime(2026,11,4,12,0,0):i==2?new DateTime(2026,11,30,23,59,59):new DateTime(2026,12,1);
 await Seed("venta",V("id_venta",i,"id_cliente",3,"id_turno",1,"id_usuario",1,"fecha",fecha,"estado","CONFIRMADA"));
 await Seed("detalle_venta",V("id_detalle_venta",i,"id_venta",i,"id_producto",1,"cantidad",i==1?2:1,"precio_unitario",i==1?100:40,"porcentaje_descuento",i==1?10:0,"tasa_iva",15,"costo_unitario",10));
 await Seed("factura",V("id_factura",i,"id_venta",i,"id_negocio",1,"id_encargado",1,"numero_comprobante","FAC-TEST-"+i,"fecha_emision",fecha,"estado_factura","EMITIDA"));
}
for(int i=1;i<=2;i++)await Seed("movimiento_inventario",V("id_movimiento_inventario",i,"id_kardex",1,"id_usuario",1,"tipo_movimiento",i==1?"ENTRADA":"SALIDA","motivo_movimiento",i==1?"REPOSICION":"VENTA","cantidad",i==1?5:2,"costo_unitario",10,"fecha_movimiento",new DateTime(2026,11,4)));
await Seed("operacion_contable",V("id_operacion_contable",1,"id_periodo",1,"id_usuario",1,"fecha",new DateTime(2026,11,4),"tipo_operacion","VENTA","descripcion","Registro de prueba","monto",150,"estado","BORRADOR"));
await Seed("movimiento_dinero",V("id_movimiento_dinero",1,"id_caja",1,"tipo_operacion","COBRO","monto",207,"fecha_hora",new DateTime(2026,11,4)));
for(int i=1;i<=7;i++)await Seed("seguridad_limites",V("id_catalogo",i,"id_rol",2,"rango_maximo_dias",30,"permiso_exportar",0,"enmascarar_datos_sensibles",1,"estado",1));
Console.WriteLine("Base temporal de pruebas: "+test);
var options=new DbContextOptionsBuilder<SistemaVentasDbContext>().UseMySQL(cs.ConnectionString).Options;
using var db=new SistemaVentasDbContext(options);var fuentes=new FuentesReportes(db);var svc=new AnaliticaReportes(db,fuentes);
var admin=await db.Usuarios.Include(x=>x.Rol).SingleAsync(x=>x.IdUsuario==1);var auditor=await db.Usuarios.Include(x=>x.Rol).SingleAsync(x=>x.IdUsuario==2);
int checks=0;void Check(bool b,string name){if(!b)throw new Exception("FALLO: "+name);Console.WriteLine("OK "+name);checks++;}
ConsultaReporteDto F(long id)=>new(){IdCatalogo=id,FechaInicio=new DateOnly(2026,11,1),FechaFin=new DateOnly(2026,11,30)};
var expected=new decimal[]{253,253,30,150,207,300,900};var results=new List<ResultadoReporteDto>();
for(int i=1;i<=7;i++){
 var r=await svc.Generar(admin,F(i),"127.0.0.1");results.Add(r);Console.WriteLine("TOTAL "+codes[i-1]+" = "+r.Total+" filas "+r.Filas.Count);Check(r.Total==expected[i-1],"Total "+codes[i-1]);
 var saved=await svc.Recuperar(admin,r.IdReporte,false);Check(saved.Filas.SequenceEqual(r.Filas),"Instantánea "+codes[i-1]);
}
var repeat=await svc.Generar(admin,F(1),"127.0.0.1");Check(repeat.DesdeCache,"Reutilización de caché");
var filter=F(1);filter.IdCliente=3;filter.IdTurno=1;filter.Busqueda="VTA-1";filter.Estado="CONFIRMADA";
Check((await svc.Generar(admin,filter,null)).Filas.Count==1,"Filtros cliente/turno/estado/búsqueda");
var invfilter=F(3);invfilter.IdProducto=1;invfilter.IdAlmacen=999;Check((await svc.Generar(admin,invfilter,null)).Filas.Count==0,"Filtro almacén sin coincidencias");
var priv=await svc.Generar(auditor,F(7),null);Check(priv.Total==0&&priv.Filas.All(x=>x.Descripcion=="Empleado protegido"),"Protección de salarios e identidad");
try{await svc.Recuperar(auditor,priv.IdReporte,true);throw new Exception("No se denegó exportación");}catch(UnauthorizedAccessException){Check(true,"Exportación denegada por rol");}
Check(await svc.Recuperar(auditor,results[0].IdReporte,false)==null,"Historial privado por usuario");
var invalid=F(1);invalid.FechaFin=invalid.FechaInicio.AddDays(-1);try{await svc.Generar(admin,invalid,null);throw new Exception("Fecha inválida aceptada");}catch(ArgumentException){Check(true,"Fechas invertidas rechazadas");}
var longrange=F(1);longrange.FechaInicio=new DateOnly(2026,10,1);try{await svc.Generar(auditor,longrange,null);throw new Exception("Rango largo aceptado");}catch(ArgumentException){Check(true,"Límite de días por rol");}
var rule=await db.SeguridadLimites.SingleAsync(x=>x.IdCatalogo==1&&x.IdRol==2);rule.Estado=false;await db.SaveChangesAsync();try{await svc.Generar(auditor,F(1),null);throw new Exception("Regla inactiva aceptada");}catch(UnauthorizedAccessException){Check(true,"Regla desactivada deniega consulta");}
Check(await db.AuditoriasAcceso.CountAsync(x=>x.TipoAccion=="ACCESO_DENEGADO")>=3,"Auditoría de accesos denegados");
Directory.CreateDirectory("export-test");
foreach(var format in new[]{"PDF","EXCEL","CSV","HTML"}){var d=DocumentosReportes.Exportar(results[0],format);await File.WriteAllBytesAsync("export-test/reporte."+d.Extension,d.Datos);Check(d.Datos.Length>100,"Documento "+format);}
Check(DocumentosReportes.CeldaCsv(" =HYPERLINK(\"bad\")").StartsWith("\"'"),"Neutralización de fórmulas CSV");
var p=new EjecucionAutomatica{EstadoProceso="ACTIVO",HoraProgramada=new TimeOnly(8,0),Frecuencia="DIARIA",UltimaEjecucion=new DateTime(2026,11,3,8,0,0)};
Check(!ProgramadorReportes.Vencida(p,new DateTime(2026,11,4,7,59,0))&&ProgramadorReportes.Vencida(p,new DateTime(2026,11,4,8,0,0)),"Programación diaria respeta hora");

var stored=await db.SistemaCache.FirstAsync(x=>x.IdCatalogo==1);stored.FechaExpiracion=DateTime.Now.AddMinutes(-1);await db.SaveChangesAsync();
Check(!(await svc.Generar(admin,F(1),null)).DesdeCache,"Caché vencida se actualiza");
var limiter=new LimiteConsultasReportes();var now=DateTime.UtcNow;
Check(Enumerable.Range(0,30).All(_=>limiter.Admitir(1,now))&&!limiter.Admitir(1,now)&&limiter.Admitir(1,now.AddSeconds(61)),"Límite de frecuencia y recuperación");
await Exec(conn,File.ReadAllText(Environment.GetEnvironmentVariable("REPORTES_CATALOG_SQL")!));
await Exec(conn,File.ReadAllText(Environment.GetEnvironmentVariable("REPORTES_CATALOG_SQL")!));
Check(Convert.ToInt32(await Scalar(conn,"SELECT COUNT(*) FROM reportes_catalogo"))==7,"Catálogo SQL idempotente");
Console.WriteLine("TOTAL VERIFICACIONES: "+checks);

} finally {
 await Exec(source,"DROP DATABASE `"+test+"`");
 Console.WriteLine("Base temporal de pruebas eliminada.");
}

'@ | Set-Content -LiteralPath (Join-Path $carpetaPruebas 'Program.cs') -Encoding utf8
Push-Location $carpetaPruebas
try {
    dotnet run --project Integracion.csproj --no-launch-profile
    if ($LASTEXITCODE -ne 0) { throw 'Fallaron las pruebas de integración.' }
} finally { Pop-Location }
Write-Output "Verificaciones y documentos de prueba disponibles en $carpetaPruebas"
