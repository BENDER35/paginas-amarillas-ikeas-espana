# 📒 Páxines marielles de los IKEA d'España

> 🇪🇸 [Español](README.md) · 🇬🇧 [English](README.en.md) · 🇪🇺 [Euskara](README.eu.md) · 🌍 **Bable / Asturianu**

Programa pa **buscar los datos de contautu y les persones de referencia
de los IKEA d'España** (tiendes grandes, tiendes IKEA Shop y espacios de
planificación), ensin coneixón a internet: direición, teléfonu central
**900 400 922**, web oficial, horariu habitual y, cuando IKEA lu publica
na páxina de la tienda, la so **direición de tienda** (persona de
referencia).

![Llicencia MIT](https://img.shields.io/badge/llicencia-MIT-green)
![Java](https://img.shields.io/badge/Java-17%2B-orange)
![.NET](https://img.shields.io/badge/.NET-8%2B-blueviolet)

## ✨ Qué inclúi

- **Versión pa Linux en Java** (`java/`) — ensin dependencies externes, solo JDK.
- **Versión pa Windows en .NET 8** (`dotnet/`) — códigu .NET multiplataforma.
- **62 contautos** en `datos/datos.json`, consultaos na web oficial
  [ikea.com/es/es/stores](https://www.ikea.com/es/es/stores/) el
  12-12-2026: 18 tiendes grandes, 9 IKEA Shop, 22 espacios de
  planificación, 8 persones de referencia y 5 servicios centrales
  (atención al veceru, seguridá de productos, IKEA Family, IKEA pa
  Empreses ya IKEA Islas).
- Busca que **ignora mayúscules y acentos** (`alcorcon` atopa Alcorcón)
  y filtros por comunidá autónoma (`--area`), provincia
  (`--provincia`/`--grupo`) y cargu (`--cargo`).
- Salida en testu o en **JSON** (`--json`), modu interactiu y autoprobá (`--probar`).
- Guía didáctica en 🇪🇸 español, 🇬🇧 inglés, 🇪🇺 euskera y 🌍 bable/asturianu
  (carpeta `docs/`).

> ℹ️ **Nota d'honestidá de datos:** IKEA centraliza l'atención al veceru
> nel **900 400 922** (llunes a sábados 10:00–20:00) y nun publica
> teléfonu directu de tienda nin corréus personales. Por eso nun
> s'inventen datos personales: les persones de referencia son solo les
> direiciones de tienda que la mesma web d'IKEA publica, ensin teléfonu
> nin corréu personal. Los espacios de planificación ensin direición
> exacta verificada díenlu na so ficha («consultar direición exacta na
> web oficial»). Si un datu cambia, manda siempre la
> [web oficial](https://www.ikea.com/es/es/stores/).

## 🚀 Usu rápidu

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
./paginas-amarillas-ikea-espana --probar        # autoprobá
./paginas-amarillas-ikea-espana                 # modu interactiu
```

A mano, ensin el script:

```bash
javac -encoding UTF-8 -d build PaginasAmarillasIkeaEspana.java DatosEmergencia.java
java -cp build PaginasAmarillasIkeaEspana --buscar alcorcon
```

### 🪟 Windows (.NET 8)

Requisitos: [.NET SDK 8+](https://dotnet.microsoft.com/download/dotnet)
pa compilar (pa executar basta'l runtime de .NET 8 o superior; inclúi
`RollForward` pa funcionar tamién con runtimes posteriores).

Doble clic en `dotnet\build-windows.bat`, o nuna terminal:

```bat
dotnet publish dotnet\PaginasAmarillasIkeaEspana\PaginasAmarillasIkeaEspana.csproj -c Release -o publish
publish\PaginasAmarillasIkeaEspana.exe --buscar asturias
publish\PaginasAmarillasIkeaEspana.exe --area madrid
publish\PaginasAmarillasIkeaEspana.exe --probar
```

Dambes versiones acepten tamién: `--id <identificador>`, `--help`, busca
llibre (`programa asturias`) y `--json`
(`--buscar asturias --json` devuelve JSON válidu).

En modu interactiu escríbese: `buscar <testu>`, `listar`, `area <testu>`,
`provincia <testu>`, `grupo <testu>`, `cargo <testu>`, `ayuda`, `salir`.

## 📝 Editar los datos

Tou ta en [`datos/datos.json`](datos/datos.json): cada contautu ye un
oxetu con `id`, `nombre`, `tipo`, `cargo`, `area` (comunidá autónoma o
serviciu), `grupo` (provincia), `telefono`, `email`, `direccion`, `web`,
`horario`, `notas` y `palabrasClave` (palabres extra pa atopalu al
buscar). Si edites el ficheru, los programes lu usen directamente; pa
actualizar amás la copia incrustada d'emerxencia:

```bash
python3 tools/generar_datos_emergencia.py
```

Tamién puedes indicar otra ruta de datos cola variable d'entornu
`PAGINAS_IKEA_ESPANA_JSON`. Ensin ficheru de datos, dambos programes
funcionen cola copia incrustada (62 contautos).

## ✅ Pruebes

```bash
bash scripts/probar.sh
```

Compila y prueba dambes versiones: busca d'IKEA Asturias, busca ensin
acentos («alcorcon»), persones de referencia («gemma arranz»,
«pablo sanz»), filtros por área/provincia, espacios de planificación,
salida JSON válida, busca ensin resultaos y teléfonu central 900 400
922. Resultáu na v1.0.0: **todes superaes en Java y en .NET** (ver
`RESULTADO_PRUEBAS.md`).

## 🔀 Repositoriu y espeyu (GitHub ⇄ GitLab)

- GitHub: https://github.com/BENDER35/paginas-amarillas-ikeas-espana
- GitLab (espeyu): https://gitlab.com/BENDER_5000/paginas-amarillas-ikeas-espana

L'espeyu ye **automáticu y bidireicional**:

1. Cada push a GitHub reflexase en GitLab (`git push --mirror`) col
   workflow `.github/workflows/mirror-a-gitlab.yml`.
2. Cada push a GitLab (`main` o etiquetes) reflexase en GitHub col
   trabayu `mirror-a-github` de `.gitlab-ci.yml`.
3. Como refuerzu, un trabayu programáu de GitHub Actions
   (`.github/workflows/espejo-gitlab-a-github-programado.yml`, cada 15
   min) reflexa en GitHub cualquier avance que solo exista en GitLab
   (útil si la cuota de minutos de GitLab CI ta escosada; solo empuja
   avances *fast-forward*: si una rama diverxe, nun toca nada).
4. Rescate manual en llocal: `bash scripts/mirror_sync.sh`.

Empuxar referencies nun crea commits nuevos, asina que dambos espeyos
acaben ensin bucles: el segundu en llegar atopa los mesmos SHA.
Detalle de la verificación en `VERIFICACION_MIRROR.md`.

## 📦 Descargues (release en ZIP)

Cada versión publicada inclúi
**`paginas-amarillas-ikeas-espana-vX.Y.Z.zip`** (fontes Java + .NET,
datos, docs y scripts, col `.jar` de Linux y el `.exe` de Windows ya
compilaos) nes *Releases* de GitHub y de GitLab. Descomprime y sigue
l'«Usu rápidu» d'enriba. Pa recrealu:

```bash
bash scripts/crear-release-zip.sh v1.0.0 dist
```

## 📚 Documentación

- 🇪🇸 [Guía didáctica (español)](docs/GUIA_DIDACTICA_ES.md)
- 🇬🇧 [Didactic guide (English)](docs/GUIA_DIDACTICA_EN.md)
- 🇪🇺 [Gida didaktikoa (euskara)](docs/GUIA_DIDACTICA_EU.md)
- 🌍 [Guía didáctica n'asturianu/bable](docs/GUIA_DIDACTICA_AST.md)
- 🪟 [Windows (.NET)](dotnet/README-WINDOWS.md)

## ⚖️ Llicencia y fontes

MIT — ver [`LICENSE`](LICENSE). Datos públicos consultaos en
[ikea.com/es](https://www.ikea.com/es/es/stores/): llista de tiendes,
páxina de [contautu](https://www.ikea.com/es/es/customer-service/contact-us/)
(teléfonu 900 400 922) y páxines oficiales de cada tienda (direición,
horariu y direición de tienda cuando se publica), el 12-12-2026.
Proyeutu didácticu independiente, ensin afiliación con IKEA.

---

## Avisu llegal

- **Carácter non oficial:** Esti proyeutu ye una iniciativa ciudadana ya informativa, ensin vinculación cola alministración, organismu o empresa de la que se recueyen los datos. Nun ye un canal oficial d'atención nin de tramitación.
- **Veracidá y actualización:** Los datos vienen de fontes públiques y oficiales cuando asina s'indica, pero pueden contener fallos o quedar desactualizaos ensin preavisu. Verifica siempre la información na fonte oficial enantes de cualquier usu oficial o relevante.
- **Datos personales:** Solo s'inclúin datos de contautu públicos (cargos, teléfonos de centralina/servicios y webs institucionales). Si yes una persona afeutada y quies solicitar la correición, actualización o eliminación de los tos datos, abre un *issue* nesti repositoriu o contauta cola persona titular del proyeutu. El tratamientu realízase conforme al Reglamentu (UE) 2016/679 (RGPD) y la Llei Orgánica 3/2018 (LOPDGDD).
- **Propiedá intelectual y reutilización:** El códigu distribúise baxo la llicencia indicada en `LICENSE`, si esiste. Los datos y conteníos de terceros pertenecen a los sos correspondientes titulares y tienen que reutilizase respetando les condiciones publicaes por cada fonte (por exemplu, términos d'*open data* o llicencia ODbL cuando proceda).
- **Responsabilidá:** La persona autora nun responde del usu que se faiga de la información nin de los daños derivaos de decisiones tomaes basándose nella, nin de los conteníos de los sitios enllazaos. L'usu d'esti proyeutu implica aceptar esti avisu.
- **Emerxencies y unviu de currículums:** Nun uses los teléfonos, correos electrónicos nin direiciones d'esti direutoriu pa casos d'emerxencia nin pa unviar el tos currículum al departamentu de recursos humanos de nengún organismu nin empresa. Nuna emerxencia llama al 112 o contauta direutamente col serviciu oficial correspondiente, y pa unviar el tos currículum usa namái los canales oficiales d'emplegu de cada organismu o empresa. Esti proyeutu ye namái un direutoriu informativu y nun ye un canal oficial d'atención, tramitación nin selección de personal.

<!-- email-linkedin-v1.1.0 -->
## Busca por corréu electrónicu y LinkedIn (v1.1.0, 2026-12-13)

Toles les bases de datos d'esta serie acepten busca por corréu electrónicu y por cuenta de LinkedIn. Ferramienta común ensin dependencies:

```bash
python3 buscar_contactos.py --email testu
python3 buscar_contactos.py --linkedin empresa
python3 buscar_contactos.py --con-email
python3 buscar_contactos.py --con-linkedin
```

La columna `email_verificacion` amuesa l'estáu de cada corréu (`ok_mx`, `sintaxis_ok_sin_mx`, `sintaxis_invalida`, `sin_correo_publicado`) y la columna `linkedin` contién la páxina corporativa verificada cuando esiste. Detalle por repositoriu: `VERIFICACION_EMAIL_LINKEDIN_2026-12-13.md`.
