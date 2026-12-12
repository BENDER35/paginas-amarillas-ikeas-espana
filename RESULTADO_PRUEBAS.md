# Resultado de las pruebas — Páginas Amarillas de los IKEA de España (v1.0.0)

Fecha: 12 de diciembre de 2026 · Máquina: Linux (OpenJDK 25.0.5.1, .NET SDK 10.0.116)

## Resumen

| Prueba | Resultado |
|---|---|
| `scripts/probar.sh` (Java + .NET) | ✅ Todas superadas |
| Autoprueba Java (`--probar`, 62 contactos) | ✅ 10/10 |
| Autoprueba .NET (`--probar`, 62 contactos) | ✅ 10/10 |
| Modo interactivo Java (`buscar alcorcon`, `salir`) | ✅ |
| Salida `--json` válida, verificada con Python | ✅ Java: 62 contactos · .NET: 11 (búsqueda `madrid`) |
| Fallback sin `datos/datos.json` (datos incrustados) | ✅ Java y .NET |
| Lanzador `java/build-linux.sh` | ✅ (`java/paginas-amarillas-ikea-espana --buscar "gemma arranz"`) |
| Publicación Windows `dotnet publish -r win-x64` | ✅ `.exe` PE32+ x86-64 generado |
| Búsqueda sin resultados (`zz-no-existe-999`) | ✅ mensaje correcto, sin fallos |

Autoprueba (`--probar`, idéntica en Java y en .NET): encuentra IKEA
Asturias; encuentra Alcorcón buscando sin acento («alcorcon»);
encuentra a las personas de referencia Gemma Arranz y Pablo Sanz;
encuentra tienda+dirección con «zaragoza»; filtra por área
(comunidad autónoma) y por provincia; encuentra ≥10 espacios de
planificación; cero resultados ante texto inexistente; y teléfono
central 900 400 922 presente.

## Incidencias encontradas y corregidas durante el desarrollo

1. **Acentos en claves JSON:** una sustitución masiva de acentos rompió
   las claves del archivo (`"teléfono"`/`"dirección"` en vez de
   `"telefono"`/`"direccion"`), lo que habría dejado ambos programas
   con los campos vacíos. Se detectó al validar el JSON y se restauró
   el esquema exacto, verificando después la carga completa (62
   contactos en ambos programas).
2. **Identificadores con acento:** el primer `id` central quedó como
   `atención-cliente-ikea-espana`; se normalizó a ASCII
   (`atencion-cliente-ikea-espana`) para que `--id` sea cómodo de escribir.
3. **Runtime .NET:** el proyecto va dirigido a `net8.0` con
   `<RollForward>LatestMajor</RollForward>` (patrón ya probado en
   proyectos anteriores), para funcionar también con runtimes
   superiores a .NET 8 sin reinstalar nada.

Tras las correcciones, `scripts/probar.sh` pasó completo (Java y .NET),
incluidos fallback sin archivo y publicación `win-x64`.

## Datos verificados en la fuente

- Lista oficial de tiendas: https://www.ikea.com/es/es/stores/
- Contacto y teléfono central 900 400 922 (lunes a sábados 10:00–20:00):
  https://www.ikea.com/es/es/customer-service/contact-us/
- Páginas oficiales de cada tienda (dirección, horario habitual y,
  cuando IKEA lo publica, director/a de tienda), consultadas el
  12-12-2026: Almería, Jerez, Málaga, Sevilla, Zaragoza, Asturias,
  Valladolid, Badalona, Gran Vía L'Hospitalet, Sabadell, A Coruña,
  Alcorcón, Ensanche de Vallecas, San Sebastián de los Reyes, Torrejón,
  Murcia, Barakaldo, Valencia, Goya, La Vaguada, Leganés, Granada,
  Diagonal, Glòries, Pamplona, Vitoria-Gasteiz y Santander.

No se incluyen teléfonos directos de tienda ni correos personales:
IKEA los centraliza en el 900 400 922 y solo publica el correo de
seguridad de producto (`product.safety.ES@ikea.com`), que lleva su
propia ficha. Las 8 personas de referencia son direcciones de tienda
tal como las publica la web oficial (p. ej. Gemma Arranz en Alcorcón,
Pablo Sanz en Asturias), sin datos personales inventados. Los 22
espacios de planificación sin dirección exacta verificada lo indican
en su ficha y enlazan a la tienda de referencia.
