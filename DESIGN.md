---
name: Sistema de Ventas
description: Talonario de facturas para los ocho módulos; cada venta es un documento numerado.
colors:
  azul-imprenta: "#1F3F9E"
  azul-imprenta-oscuro: "#17307A"
  azul-suave: "#E6EBF8"
  regla: "#C9D3F0"
  rojo-serie: "#C8102E"
  copia-amarilla: "#FFF1A8"
  copia-amarilla-tinta: "#6B4E00"
  copia-rosada: "#F9D3DA"
  copia-rosada-tinta: "#8F0B21"
  copia-verde: "#DDF0E3"
  copia-verde-tinta: "#14613B"
  papel: "#FBFBF8"
  fondo: "#F1F2EE"
  tinta: "#14161A"
  tenue: "#5A6172"
  menu-texto: "#DCE3F7"
  menu-grupo: "#AFC0EE"
typography:
  display:
    fontFamily: "Libre Franklin, system-ui, sans-serif"
    fontSize: "32px"
    fontWeight: 800
    lineHeight: 1.15
    letterSpacing: "-0.01em"
    fontFeature: "tnum"
  total:
    fontFamily: "Libre Franklin, system-ui, sans-serif"
    fontSize: "44px"
    fontWeight: 800
    lineHeight: 1
    letterSpacing: "-0.01em"
    fontFeature: "tnum"
  title:
    fontFamily: "Libre Franklin, system-ui, sans-serif"
    fontSize: "16px"
    fontWeight: 800
  body:
    fontFamily: "Libre Franklin, system-ui, sans-serif"
    fontSize: "15px"
    fontWeight: 400
    fontFeature: "tnum"
  label:
    fontFamily: "Libre Franklin, system-ui, sans-serif"
    fontSize: "12px"
    fontWeight: 700
    letterSpacing: "0.12em"
rounded:
  sm: "2px"
spacing:
  xs: "8px"
  sm: "10px"
  md: "14px"
  lg: "20px"
  xl: "28px"
components:
  button:
    backgroundColor: "#FFFFFF"
    textColor: "{colors.tinta}"
    rounded: "{rounded.sm}"
    padding: "0 16px"
    height: "44px"
  button-hover:
    backgroundColor: "{colors.azul-suave}"
  button-primary:
    backgroundColor: "{colors.azul-imprenta}"
    textColor: "#FFFFFF"
    rounded: "{rounded.sm}"
    padding: "0 16px"
    height: "44px"
  button-primary-hover:
    backgroundColor: "{colors.azul-imprenta-oscuro}"
  button-large:
    height: "56px"
  button-anular:
    backgroundColor: "{colors.rojo-serie}"
    textColor: "#FFFFFF"
    rounded: "{rounded.sm}"
    height: "44px"
  button-anular-hover:
    backgroundColor: "{colors.copia-rosada-tinta}"
  input:
    backgroundColor: "#FFFFFF"
    textColor: "{colors.tinta}"
    rounded: "{rounded.sm}"
    padding: "0 12px"
    height: "44px"
  input-escaner:
    height: "52px"
  caja:
    backgroundColor: "{colors.papel}"
    rounded: "{rounded.sm}"
  caja-titulo:
    textColor: "{colors.azul-imprenta}"
    typography: "{typography.label}"
    padding: "7px 14px"
  estado-confirmada:
    backgroundColor: "{colors.copia-verde}"
    textColor: "{colors.copia-verde-tinta}"
    rounded: "{rounded.sm}"
    height: "24px"
  estado-borrador:
    backgroundColor: "{colors.copia-amarilla}"
    textColor: "{colors.copia-amarilla-tinta}"
    rounded: "{rounded.sm}"
    height: "24px"
  estado-anulada:
    backgroundColor: "{colors.copia-rosada}"
    textColor: "{colors.copia-rosada-tinta}"
    rounded: "{rounded.sm}"
    height: "24px"
  menu:
    backgroundColor: "{colors.azul-imprenta}"
    textColor: "{colors.menu-texto}"
    width: "232px"
  menu-item-active:
    backgroundColor: "{colors.papel}"
    textColor: "{colors.azul-imprenta}"
    rounded: "{rounded.sm}"
---

# Design System: Sistema de Ventas

## Overview

**Creative North Star: "Talonario de facturas"**

Cada venta es un documento numerado. El sistema se lee como un talonario preimpreso: hojas de papel bond sobre una mesa clara, reglas y títulos impresos en azul de imprenta, el número de serie en rojo y copias de color (amarilla, verde, rosada) que dicen en qué estado está cada documento. No es un panel gris con un acento azul; es un formulario que el cajero llena y el evaluador puede recorrer caso de uso por caso de uso.

La densidad es de mostrador: controles de 44 px como mínimo, total de la venta a 44 px, cifras tabulares en todo el sistema para que las columnas de dinero se alineen. Las piezas son recuadros con regla azul de 1 px y esquinas casi rectas (2 px); las celdas de una rejilla comparten la regla en lugar de flotar como tarjetas separadas. No hay sombras: la profundidad la dan el papel sobre el fondo y las reglas.

Los ocho módulos comparten este sistema. Las páginas que todavía usan clases de Bootstrap toman la misma paleta porque `app.css` vuelve a tematizar sus variables (`--bs-*`), `.table`, `.alert-danger` y `.btn-primary`.

**Key Characteristics:**
- Papel bond sobre mesa, tinta casi negra, azul de imprenta para estructura y acción principal.
- Rojo de serie reservado al número de documento y a la anulación.
- El estado se lleva en copias de color con sello de borde fino, nunca solo con texto.
- Libre Franklin autoalojada en todo, con cifras tabulares.
- Recuadros de 2 px de radio con reglas compartidas; cero sombras.

## Colors

Paleta de imprenta sobre papel: un azul estructural, un rojo escaso y tres copias de color que solo significan estado.

### Primary
- **Azul de imprenta** (azul-imprenta): menú lateral, regla de 1 px de cada recuadro, títulos de recuadro, encabezados de tabla, controles segmentados, paso actual y acción principal (Cobrar, Nueva venta). Su versión oscura (azul-imprenta-oscuro) es solo el hover del botón principal y de los enlaces.
- **Azul suave** (azul-suave): hover de filas, renglones, celdas de producto y botones secundarios; fondo del aviso informativo.
- **Regla fina** (regla): divisiones entre filas y entre celdas de rejilla dentro de un recuadro.

### Secondary
- **Rojo de serie** (rojo-serie): número de documento ("Nº 000123", "Nº por asignar") y todo lo que anula: botón Anular, borde del aviso de error. Nada más.

### Tertiary
- **Copia amarilla** (copia-amarilla, texto copia-amarilla-tinta): venta en borrador / sin cobrar, avisos de pendiente, caja cerrada.
- **Copia verde** (copia-verde, texto copia-verde-tinta): venta confirmada, caja abierta, aviso de operación hecha.
- **Copia rosada** (copia-rosada, texto copia-rosada-tinta): venta anulada.

### Neutral
- **Papel** (papel): fondo de recuadros, menú activo, barra de cobro en celular.
- **Mesa** (fondo): fondo de la página.
- **Tinta** (tinta): texto principal y borde del botón secundario.
- **Tinta tenue** (tenue): texto secundario, bajadas, fechas, estados vacíos y de carga (5.9:1 sobre papel).
- **Texto de menú** (menu-texto) y **grupo de menú** (menu-grupo): textos claros sobre el menú azul.

### Named Rules
**La regla de la serie roja.** El rojo marca números de documento y anulación. Si algo es rojo y no es un número ni anula, está mal.

**La regla de las copias.** Amarillo = borrador o pendiente; verde = confirmada o caja abierta; rosado = anulada y nada más. Un color de copia nunca decora.

**La regla del error en papel.** Un error no se pinta de rosado: va sobre papel, con regla roja y texto copia-rosada-tinta, para no confundirse con una venta anulada.

## Typography

**Display Font:** Libre Franklin (con system-ui, sans-serif)
**Body Font:** Libre Franklin
**Label/Mono Font:** Libre Franklin en versalitas espaciadas (mayúsculas, 12 px)

**Character:** Una grotesca de imprenta, firme en negritas 800 para títulos y cifras, sobria en el cuerpo. Se sirve desde `wwwroot/fonts/` (latin y latin-ext, peso variable 100–900) con `font-display: swap`; la versión latin se precarga en `index.html`.

### Hierarchy
- **Display** (800, 32 px, 1.15, -0.01em): título de página (`.titulo`, y el `<h1>` sin clase de los demás módulos). Baja a 26 px bajo 600 px.
- **Total** (800, 44 px, 1): el total de la venta. Precio de producto a 24 px/800, número de serie grande a 28 px.
- **Title** (800, 16 px): subtítulos dentro de un recuadro.
- **Body** (400, 15 px): todo el texto corriente; los avisos a 14 px/1.45.
- **Label** (700, 12 px, 0.12em, mayúsculas): título de recuadro y grupos del menú. Encabezados de tabla y de líneas usan 0.1em; los sellos de estado 0.06em.

### Named Rules
**La regla de las cifras tabulares.** `font-variant-numeric: tabular-nums` está en `body`; montos y cantidades van alineados a la derecha (`.numero`). No se cambia por módulo.

## Layout

Menú de imprenta a la izquierda (232 px) y contenido a la derecha con relleno 18/28/48 px. Bajo 900 px el menú pasa arriba a todo el ancho, empieza cerrado y se abre con el botón "Menú"; el contenido usa 16 px de margen.

El contenido apila: barra superior (buscador de 46 px con regla azul y sello del estado de caja), bloque de encabezado y recuadros, con 20 px entre bloques. Las páginas de dos columnas usan una columna principal flexible (base 520 px) y una lateral de base 440 px que se apilan solas cuando no caben; el detalle de venta queda fijo (`sticky`) arriba. En celular la barra de cobro (total + Cobrar) queda fija abajo.

Ritmo de espacio: 14 px dentro de los recuadros, 16 px entre recuadros de una columna, 20 px entre columnas y bloques, 28 px para estados vacíos y hojas finales.

## Elevation & Depth

Plano. No hay `box-shadow` en el sistema. La profundidad sale del papel (papel) sobre la mesa (fondo), de la regla azul de 1 px de cada recuadro y de reglas más gruesas donde el documento las tendría: 2 px azul sobre el total, 2 px discontinua (perforado) separando el talón de acciones del cuerpo de la venta.

### Named Rules
**La regla sin sombra.** Si algo necesita separarse, lleva regla, no sombra.

## Shapes

Esquinas casi rectas en todo (2 px): recuadros, botones, campos, sellos, avisos, menú activo. Las rejillas (módulos en Inicio, productos en el punto de venta) son celdas que comparten reglas dentro de un solo recuadro, no tarjetas separadas. Los controles segmentados y los pasos son una sola caja dividida por reglas.

## Components

### Buttons
- **Shape:** casi recto (2 px), alto mínimo 44 px, relleno lateral 16 px, peso 600.
- **Secundario:** fondo blanco, borde de tinta; hover azul suave.
- **Primario:** azul de imprenta con texto blanco y peso 700; hover azul oscuro. Uno por vista.
- **Grande:** 56 px, 18 px/800, para Cobrar y las acciones de Inicio.
- **Texto:** sin borde ni fondo; hover azul suave.
- **Peligro:** texto rojo sin borde, para quitar una línea o descartar.
- **Anular:** rojo de serie con texto blanco; hover copia-rosada-tinta. Solo para anular una venta.
- **Deshabilitado:** gris claro con texto tenue.
- **Focus:** contorno azul de 2 px separado 2 px (global `:focus-visible`).

### Chips / sellos de estado
- **Style:** sello en mayúsculas de 12 px/700, alto 24 px, borde de 1 px del color del texto, fondo de la copia correspondiente.
- **State:** Borrador (amarillo), Confirmada (verde), Anulada (rosado), otro (papel, texto tenue). La clase sale de `AyudaVentas.EstadoClase`. El sello de caja en la barra usa la misma idea: abierta verde, cerrada amarilla, desconocida en papel.

### Cards / Containers (caja)
- **Corner Style:** 2 px.
- **Background:** papel.
- **Shadow Strategy:** ninguna.
- **Border:** 1 px azul de imprenta.
- **Título:** franja de etiqueta azul en mayúsculas espaciadas, separada del cuerpo por una regla fina. Con número, el título lleva la serie roja a la derecha.
- **Internal Padding:** 14 px; pie con regla fina arriba.

### Inputs / Fields
- **Style:** fondo blanco, borde 1 px gris azulado, 2 px de radio, 44 px de alto; etiqueta encima en 13 px/700.
- **Focus:** contorno azul de 2 px y borde azul.
- **Escáner:** búsqueda de productos de 52 px con regla azul de 2 px y texto de 16 px.
- **Error:** validación de Blazor con contorno rojo de 1 px.

### Controles segmentados y pasos
Una caja con regla azul dividida en opciones. La opción elegida (`aria-pressed`) o el paso actual (`aria-current="step"`) va en azul con texto blanco; los pasos hechos en texto azul, los pendientes en tenue.

### Avisos y estados de carga
- **Pendiente:** copia amarilla. **Hecho:** copia verde. **Info:** azul suave con texto azul. **Error:** papel, regla roja, texto copia-rosada-tinta, con `role="alert"` y la primera frase en negrita ("No se confirmó.").
- **Cargando** y **vacío:** una línea en tinta tenue dentro del recuadro, 28 px de relleno; el vacío centra el texto y ofrece el siguiente paso con un enlace.

### Navigation
Menú en azul de imprenta: marca blanca 18 px/800, grupos en etiqueta 12 px espaciada, ítems de 42 px con texto claro; hover un azul más claro, activo en papel con texto azul y peso 700. En celular, botón "Menú" de 44 px.

### Listas y tablas
- **Renglones:** lista con regla fina entre filas, cada fila un enlace de 48 px con serie, texto, fecha y sello.
- **Tabla:** encabezados en etiqueta azul con regla azul debajo, filas con regla fina, hover azul suave.
- **Totales:** subtotales en tenue, total en tinta a 44 px bajo una regla azul de 2 px.

## Do's and Don'ts

### Do:
- **Do** tomar todo color de las variables de `:root` en `app.css`.
- **Do** envolver cada bloque de contenido en un recuadro (caja) con su título en etiqueta azul.
- **Do** mostrar el estado de un documento con el sello de su copia (Borrador, Confirmada, Anulada).
- **Do** mostrar los tres estados de cada lista: cargando, vacío con siguiente paso y error en papel con regla roja.
- **Do** dejar la venta anulada a la vista en su copia rosada; nada desaparece.
- **Do** mantener 44 px como alto mínimo de cualquier control.

### Don't:
- **Don't** usar rojo fuera de números de documento y anulación.
- **Don't** usar rosado fuera del estado anulada.
- **Don't** pintar un error de rosado ni de rojo lleno.
- **Don't** agregar colores, sombras ni radios mayores a 2 px fuera de los tokens.
- **Don't** separar celdas de una rejilla en tarjetas flotantes; comparten regla.

## Guía para los demás grupos

Cómo armar la página de un módulo con las clases compartidas de `wwwroot/css/app.css`:

1. **Encabezado.** `<div class="encabezado">` con `<h1 class="titulo">` y una `<p class="bajada">` de una línea; las acciones a la derecha en `<div class="acciones">` (como mucho un `boton boton-primario`).
2. **Recuadro.** Cada bloque es `<section class="caja" aria-labelledby="…">` con `<h2 class="caja-titulo" id="…">` y el contenido en `<div class="caja-cuerpo">`. Para dos columnas: `<div class="columnas">` con `caja columna-principal` y `caja columna-lateral`.
3. **Estados dentro del recuadro.** Cargando: `<p class="cargando">Cargando …</p>`. Vacío: `<p class="vacio">` con el siguiente paso. Error: `<div class="caja-cuerpo"><div class="aviso aviso-error" role="alert">…</div></div>`.
4. **Listas.** `<table class="tabla">` o `<ul class="renglones">` con `<a class="renglon">`. Montos con `class="numero"`; números de documento con `class="serie"`.
5. **Sellos de estado.** `<span class="estado estado-cobrada|estado-sin-cobrar|estado-anulada|estado-otro">`.
6. **Botones y campos.** `boton`, `boton boton-primario`, `boton-texto`, `boton-peligro`; campos con `<label class="campo">Etiqueta <input class="entrada" /></label>`; filtros con `segmentos`.

Reglas: rojo solo para números de serie y anulación; rosado solo para anulada; los errores van en papel con regla roja; ningún color nuevo fuera de `:root`. Si una página todavía usa Bootstrap (`table`, `btn-primary`, `alert-danger`), ya sale con esta paleta, pero conviene pasar a las clases propias.
