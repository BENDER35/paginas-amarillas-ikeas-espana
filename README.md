# 📒 Páginas Amarillas de los IKEA de España

> 🇪🇸 **Español** · 🇬🇧 [English](README.en.md) · 🇪🇺 [Euskara](README.eu.md) · 🌍 [Bable / Asturianu](README.ast.md)

Programa para **buscar los datos de contacto y las personas de
referencia de los IKEA de España** (tiendas grandes, tiendas IKEA Shop
y espacios de planificación), sin conexión a internet: dirección,
teléfono central **900 400 922**, web oficial, horario habitual y, cuando
IKEA lo publica en la página de la tienda, su **dirección de tienda**
(persona de referencia).

![Licencia MIT](https://img.shields.io/badge/licencia-MIT-green)
![Java](https://img.shields.io/badge/Java-17%2B-orange)
![.NET](https://img.shields.io/badge/.NET-8%2B-blueviolet)

## ✨ Qué incluye

- **Versión Linux en Java** (`java/`) — sin dependencias externas, solo JDK.
- **Versión Windows en .NET 8** (`dotnet/`) — código .NET multiplataforma.
- **62 contactos** en `datos/datos.json`, consultados en la web oficial
  [ikea.com/es/es/stores](https://www.ikea.com/es/es/stores/) el
  12-12-2026: 18 tiendas grandes, 9 IKEA Shop, 22 espacios de
  planificación, 8 personas de referencia y 5 servicios centrales
  (atención al cliente, seguridad de productos, IKEA Family, IKEA para
  Empresas e IKEA Islas).
- Búsqueda que **ignora mayúsculas y acentos** (`alcorcon` encuentra
  Alcorcón) y filtros por comunidad autónoma (`--area`), provincia
  (`--provincia`/`--grupo`) y cargo (`--cargo`).
- Salida en texto o en **JSON** (`--json`), modo interactivo y autoprueba (`--probar`).
- Guía didáctica en 🇪🇸 español, 🇬🇧 inglés, 🇪🇺 euskera y 🌍 bable/asturianu
  (carpeta `docs/`).

> ℹ️ **Nota de honestidad de datos:** IKEA centraliza la atención al
> cliente en el **900 400 922** (lunes a sábados 10:00–20:00) y no
> publica teléfono directo de cada tienda ni correos personales. Por
> eso no se inventan datos personales: las personas de referencia son
> únicamente las direcciones de tienda que la propia web de IKEA
> publica, sin teléfono ni correo personal. Los espacios de
> planificación sin dirección exacta verificada lo indican en su ficha
> («consultar dirección exacta en la web oficial»). Ante cualquier
> duda, prevalece siempre la [web oficial](https://www.ikea.com/es/es/stores/).

## 🚀 Uso rápido

### 🐧 Linux (Java)

Requisitos: JDK 17 o superior.

```bash
cd java
bash build-linux.sh
./paginas-amarillas-ikea-espana --listar
./paginas-amarillas-ikea-espana --buscar asturias
./paginas-amarillas-ikea-espana --area madrid
./paginas-amarillas-ikea-espana --provincia asturias
./paginas-amarillas-ikea-espana --cargo "directora de tienda"
./paginas-amarillas-ikea-espana --probar        # autoprueba
./paginas-amarillas-ikea-espana                 # modo interactivo
```

Manual, sin el script:

```bash
javac -encoding UTF-8 -d build PaginasAmarillasIkeaEspana.java DatosEmergencia.java
java -cp build PaginasAmarillasIkeaEspana --buscar alcorcon
```

### 🪟 Windows (.NET 8)

Requisitos: [.NET SDK 8+](https://dotnet.microsoft.com/download/dotnet/8.0)
para compilar (para ejecutar basta el runtime de .NET 8 o superior;
incluye `RollForward` para funcionar también con runtimes posteriores).

Doble clic en `dotnet\build-windows.bat`, o en una terminal:

```bat
dotnet publish dotnet\PaginasAmarillasIkeaEspana\PaginasAmarillasIkeaEspana.csproj -c Release -o publish
publish\PaginasAmarillasIkeaEspana.exe --buscar asturias
publish\PaginasAmarillasIkeaEspana.exe --area madrid
publish\PaginasAmarillasIkeaEspana.exe --probar
```

Ambas versiones aceptan también: `--id <identificador>`, `--help`,
búsqueda libre (`programa asturias`) y `--json`
(`--buscar asturias --json` devuelve JSON válido).

En modo interactivo se escribe: `buscar <texto>`, `listar`, `area <texto>`,
`provincia <texto>`, `grupo <texto>`, `cargo <texto>`, `ayuda`, `salir`.

## 📝 Editar los datos

Todo está en [`datos/datos.json`](datos/datos.json): cada contacto es un
objeto con `id`, `nombre`, `tipo`, `cargo`, `area` (comunidad autónoma o
servicio), `grupo` (provincia), `telefono`, `email`, `direccion`, `web`,
`horario`, `notas` y `palabrasClave` (palabras extra para encontrarlo al
buscar). Si editas el archivo, los programas lo usan directamente; para
actualizar además la copia incrustada de emergencia:

```bash
python3 tools/generar_datos_emergencia.py
```

También puedes indicar otra ruta de datos con la variable de entorno
`PAGINAS_IKEA_ESPANA_JSON`. Sin archivo de datos, ambos programas
funcionan con la copia incrustada (62 contactos).

## ✅ Pruebas

```bash
bash scripts/probar.sh
```

Compila y prueba ambas versiones: búsqueda de IKEA Asturias, búsqueda
sin acentos («alcorcon»), persona de referencia («gemma arranz»,
«pablo sanz»), filtros por área/provincia, espacios de planificación,
salida JSON válida, búsqueda sin resultados y teléfono central
900 400 922. Resultado en la v1.0.0: **todas superadas en Java y en
.NET** (ver `RESULTADO_PRUEBAS.md`).

## 🔀 Repositorio y espejo (GitHub ⇄ GitLab)

- GitHub: https://github.com/BENDER35/paginas-amarillas-ikeas-espana
- GitLab (espejo): https://gitlab.com/BENDER_5000/paginas-amarillas-ikeas-espana

El espejo es **automático y bidireccional**:

1. Cada push a GitHub se refleja en GitLab (`git push --mirror`) mediante
   el workflow `.github/workflows/mirror-a-gitlab.yml`.
2. Cada push a GitLab (`main` o etiquetas) se refleja en GitHub mediante
   el job `mirror-a-github` de `.gitlab-ci.yml`.
3. Como refuerzo, un job programado de GitHub Actions
   (`.github/workflows/espejo-gitlab-a-github-programado.yml`, cada 15 min)
   refleja en GitHub cualquier avance que solo exista en GitLab
   (útil si la cuota de minutos de GitLab CI está agotada; solo empuja
   avances *fast-forward*: si una rama diverge, no toca nada).
4. Rescate manual en local: `bash scripts/mirror_sync.sh`.

Empujar referencias no crea commits nuevos, así que ambos espejos
terminan sin bucles: el segundo en llegar encuentra los mismos SHA.
Detalle de la verificación: `VERIFICACION_MIRROR.md`.

## 📦 Descargas (release en ZIP)

Cada versión publicada incluye
**`paginas-amarillas-ikeas-espana-vX.Y.Z.zip`** (fuentes Java + .NET,
datos, docs y scripts, con el `.jar` de Linux y el `.exe` de Windows ya
compilados) en las *Releases* de GitHub y de GitLab. Descomprime y sigue
el «Uso rápido» de arriba. Para recrearlo:

```bash
bash scripts/crear-release-zip.sh v1.0.0 dist
```

## 📚 Documentación

- 🇪🇸 [Guía didáctica (español)](docs/GUIA_DIDACTICA_ES.md)
- 🇬🇧 [Didactic guide (English)](docs/GUIA_DIDACTICA_EN.md)
- 🇪🇺 [Gida didaktikoa (euskara)](docs/GUIA_DIDACTICA_EU.md)
- 🌍 [Guía didáctica n'asturianu/bable](docs/GUIA_DIDACTICA_AST.md)
- 🪟 [Windows (.NET)](dotnet/README-WINDOWS.md)

## ⚖️ Licencia y fuentes

MIT — ver [`LICENSE`](LICENSE). Datos públicos consultados en
[ikea.com/es](https://www.ikea.com/es/es/stores/): lista de tiendas,
página de [contacto](https://www.ikea.com/es/es/customer-service/contact-us/)
(teléfono 900 400 922) y páginas oficiales de cada tienda (dirección,
horario y dirección de tienda cuando se publica), el 12-12-2026. Proyecto
didáctico independiente, sin afiliación con IKEA.

<!-- PLATAFORMAS:INICIO -->
## Plataformas: Windows · Android (APK) · Termux y espejo GitHub <-> GitLab

| Plataforma | Versión en este repo | Uso |
|---|---|---|
| Linux | Programa principal del repo (`java/DatosEmergencia.java`) | Ejecuta el programa como indica el README principal |
| Windows | `windows/paginas-amarillas-ikeas-espana.cmd` / `windows/paginas-amarillas-ikeas-espana.ps1`, o el proyecto .NET: `dotnet/PaginasAmarillasIkeaEspana/PaginasAmarillasIkeaEspana.csproj` | `powershell -ExecutionPolicy Bypass -File windows\paginas-amarillas-ikeas-espana.ps1 --list` · `windows\paginas-amarillas-ikeas-espana.cmd` |
| Android (APK) | `android/paginas-amarillas-ikeas-espana.apk` (WebView + puente a Termux) | Instala el APK y pulsa «Ejecutar en Termux» (requiere Termux de F-Droid) |
| Termux | `termux/paginas-amarillas-ikeas-espana.sh` | `bash termux/paginas-amarillas-ikeas-espana.sh --install` · `bash termux/paginas-amarillas-ikeas-espana.sh --list` · `bash termux/paginas-amarillas-ikeas-espana.sh --run 1` |

- **Espejo bidireccional automático:** GitHub: https://github.com/BENDER35/paginas-amarillas-ikeas-espana · GitLab: https://gitlab.com/BENDER_5000/paginas-amarillas-ikeas-espana
- GitLab → GitHub: *push mirror* nativo de GitLab (Settings → Repository → Mirroring) + respaldo `mirror-pull-gitlab.yml`.
- GitHub → GitLab: workflow `mirror-to-gitlab.yml` + `scripts/mirror.sh --to gitlab` (sin `--force`; si diverge, avisa).
- Verificar sin escribir: `bash scripts/mirror.sh --to gitlab --verify` y `bash scripts/mirror.sh --to github --verify`.
- Detalle completo y comandos de compilación: [`PLATAFORMAS.md`](PLATAFORMAS.md).
<!-- PLATAFORMAS:FIN -->
