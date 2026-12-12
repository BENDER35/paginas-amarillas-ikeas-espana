# 📒 Yellow Pages of IKEA Stores in Spain

> 🇪🇸 [Español](README.md) · 🇬🇧 **English** · 🇪🇺 [Euskara](README.eu.md) · 🌍 [Bable / Asturianu](README.ast.md)

Program to **search contact details and reference people of the IKEA
stores in Spain** (large stores, IKEA Shop stores and planning
studios), offline: address, central phone **900 400 922**, official
website, usual opening hours and, when IKEA publishes it on the store
page, its **store manager** (reference person).

![MIT license](https://img.shields.io/badge/license-MIT-green)
![Java](https://img.shields.io/badge/Java-17%2B-orange)
![.NET](https://img.shields.io/badge/.NET-8%2B-blueviolet)

## ✨ What's included

- **Linux version in Java** (`java/`) — no external dependencies, JDK only.
- **Windows version in .NET 8** (`dotnet/`) — cross-platform .NET code.
- **62 records** in `datos/datos.json`, checked on the official website
  [ikea.com/es/es/stores](https://www.ikea.com/es/es/stores/) on
  2026-12-12: 18 large stores, 9 IKEA Shop stores, 22 planning studios,
  8 reference people and 5 central services (customer service, product
  safety, IKEA Family, IKEA for Business and IKEA Islas).
- Search **ignoring case and accents** (`alcorcon` finds Alcorcón) and
  filters by autonomous community (`--area`), province
  (`--provincia`/`--grupo`) and role (`--cargo`).
- Text or **JSON** output (`--json`), interactive mode and self-test (`--probar`).
- Didactic guide in 🇪🇸 Spanish, 🇬🇧 English, 🇪🇺 Basque and 🌍 Asturian
  (`docs/` folder).

> ℹ️ **Data honesty note:** IKEA centralizes customer service on
> **900 400 922** (Mon–Sat 10:00–20:00) and publishes no direct store
> phone numbers or personal emails. So no personal data is invented:
> reference people are only the store managers IKEA itself publishes,
> with no personal phone/email. Planning studios without a verified
> exact address say so in their record (“check the exact address on
> the official website”). The [official website](https://www.ikea.com/es/es/stores/)
> always prevails.

## 🚀 Quick start

### 🐧 Linux (Java)

Requires JDK 17 or higher.

```bash
cd java
bash build-linux.sh
./paginas-amarillas-ikea-espana --listar
./paginas-amarillas-ikea-espana --buscar asturias
./paginas-amarillas-ikea-espana --area madrid
./paginas-amarillas-ikea-espana --provincia asturias
./paginas-amarillas-ikea-espana --cargo "directora de tienda"
./paginas-amarillas-ikea-espana --probar        # self-test
./paginas-amarillas-ikea-espana                 # interactive mode
```

By hand, without the script:

```bash
javac -encoding UTF-8 -d build PaginasAmarillasIkeaEspana.java DatosEmergencia.java
java -cp build PaginasAmarillasIkeaEspana --buscar alcorcon
```

### 🪟 Windows (.NET 8)

Requires [.NET SDK 8+](https://dotnet.microsoft.com/download/dotnet) to
compile (running it only needs the .NET 8+ runtime; it includes
`RollForward` so later runtimes work too).

Double-click `dotnet\build-windows.bat`, or in a terminal:

```bat
dotnet publish dotnet\PaginasAmarillasIkeaEspana\PaginasAmarillasIkeaEspana.csproj -c Release -o publish
publish\PaginasAmarillasIkeaEspana.exe --buscar asturias
publish\PaginasAmarillasIkeaEspana.exe --area madrid
publish\PaginasAmarillasIkeaEspana.exe --probar
```

Both versions also accept: `--id <identifier>`, `--help`, free search
(`program asturias`) and `--json` (`--buscar asturias --json` returns
valid JSON).

In interactive mode type: `buscar <text>`, `listar`, `area <text>`,
`provincia <text>`, `grupo <text>`, `cargo <text>`, `ayuda`, `salir`.

## 📝 Editing the data

Everything is in [`datos/datos.json`](datos/datos.json): each record is
an object with `id`, `nombre`, `tipo`, `cargo`, `area` (autonomous
community or service), `grupo` (province), `telefono`, `email`,
`direccion`, `web`, `horario`, `notas` and `palabrasClave` (extra
search keywords). Editing the file is enough for both programs; to
also refresh the embedded emergency copy:

```bash
python3 tools/generar_datos_emergencia.py
```

You can also point to another data file with the
`PAGINAS_IKEA_ESPANA_JSON` environment variable. With no data file,
both programs work from the embedded copy (62 records).

## ✅ Tests

```bash
bash scripts/probar.sh
```

Compiles and tests both versions: IKEA Asturias search, accent-free
search (“alcorcon”), reference people (“gemma arranz”, “pablo sanz”),
area/province filters, planning studios, valid JSON output, no-results
search and the 900 400 922 central phone. Result for v1.0.0: **all
passed on Java and .NET** (see `RESULTADO_PRUEBAS.md`).

## 🔀 Repository and mirror (GitHub ⇄ GitLab)

- GitHub: https://github.com/BENDER35/paginas-amarillas-ikeas-espana
- GitLab (mirror): https://gitlab.com/BENDER_5000/paginas-amarillas-ikeas-espana

The mirror is **automatic and bidirectional**:

1. Every push to GitHub is mirrored to GitLab (`git push --mirror`) by
   the `.github/workflows/mirror-a-gitlab.yml` workflow.
2. Every push to GitLab (`main` or tags) is mirrored to GitHub by the
   `mirror-a-github` job in `.gitlab-ci.yml`.
3. As a safety net, a scheduled GitHub Actions job
   (`.github/workflows/espejo-gitlab-a-github-programado.yml`, every
   15 min) mirrors to GitHub any advance that exists only on GitLab
   (useful if the GitLab CI minute quota is exhausted; it only pushes
   *fast-forward* advances: if a branch diverges, it does nothing).
4. Manual local rescue: `bash scripts/mirror_sync.sh`.

Pushing refs creates no new commits, so both mirrors end without
loops: the second to arrive finds the same SHAs. Verification details:
`VERIFICACION_MIRROR.md`.

## 📦 Downloads (ZIP release)

Each published version includes
**`paginas-amarillas-ikeas-espana-vX.Y.Z.zip`** (Java + .NET sources,
data, docs and scripts, with the Linux `.jar` and Windows `.exe`
already compiled) in the GitHub and GitLab *Releases*. Unzip it and
follow “Quick start” above. To recreate it:

```bash
bash scripts/crear-release-zip.sh v1.0.0 dist
```

## 📚 Documentation

- 🇪🇸 [Guía didáctica (español)](docs/GUIA_DIDACTICA_ES.md)
- 🇬🇧 [Didactic guide (English)](docs/GUIA_DIDACTICA_EN.md)
- 🇪🇺 [Gida didaktikoa (euskara)](docs/GUIA_DIDACTICA_EU.md)
- 🌍 [Guía didáctica n'asturianu/bable](docs/GUIA_DIDACTICA_AST.md)
- 🪟 [Windows (.NET)](dotnet/README-WINDOWS.md)

## ⚖️ License and sources

MIT — see [`LICENSE`](LICENSE). Public data checked on
[ikea.com/es](https://www.ikea.com/es/es/stores/): store list,
[contact](https://www.ikea.com/es/es/customer-service/contact-us/)
page (phone 900 400 922) and each store's official page (address,
hours and store manager when published), on 2026-12-12. Independent
didactic project, not affiliated with IKEA.
