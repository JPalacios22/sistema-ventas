---
version: 1
slug: "src-ventassistema-web"
primary_target: "src/VentasSistema.Web"
related_targets: []
---

Scope: the Blazor web app shell (menu, top bar, Inicio) for all eight modules, plus the Ventas module screens: punto de venta, cobro, historial with detail and anulación. Mode: operate.

Audience and job: cashiers and the sales supervisor sell at a counter; course evaluators trace each screen to its use case (CU-VEN-01 to 11). Constraints: Spanish copy; only list endpoints exist in the API (ventas, productos, clientes, cajas); crear, confirmar and anular call routes the Ventas group will add and must say so clearly when they fail; no invented business data.

Chosen direction: Talonario de facturas, picked by the user over the roll in the palette round. Layout comes from the approved canvas "Sistema de Ventas — rediseño intuitivo".

## Direction contract

THESIS: Every sale is a numbered document. The system reads as a preprinted invoice booklet (blue press rules, red serial, coloured carbon copies for state) instead of the grey admin panel with one blue accent.

OWN-WORLD: Bond paper #FBFBF8 panels on #F1F2EE ground; press blue #1F3F9E for the menu rail, 1px box rules, box captions in tracked small caps and the primary action; serial red #C8102E only for document numbers and anulación; yellow copy #FFF1A8 for sin cobrar and pending; pink copy #F9D3DA for anulada; green #1E7A4C for cobrada and caja abierta; ink #14161A. Square boxes (2px radius), shared rules between grid cells, Libre Franklin throughout with tabular figures.

STORY: The cashier sees which step they are on, adds products, reads the total at a glance and charges; nothing disappears, an anulada sale stays on its pink copy. The evaluator finds each use case on its own screen.

FIRST VIEWPORT: Punto de venta: 232px press-blue menu left; top bar with search and caja state; title "Nueva venta" with the red serial and a segmented step box; left column with Cliente box, 52px product search with 2px blue rule, segmented filters, ruled product grid; right 440px Detalle box with Producto/Cant./Total columns, totals, 44px total, 56px blue Cobrar.

FORM: Talonario de facturas, candidate 1 of my ordered list (pick card); seed:085f72f9f77a792b. Signature move: the red serial number and the carbon-copy colours carrying state.

FINISH: unreviewed and undocumented is unfinished; this build ends with the finish review, the verdict, DESIGN.md, and every shipping raster carrying its provenance
