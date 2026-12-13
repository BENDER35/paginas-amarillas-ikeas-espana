# 📒 Espainiako IKEA denden orrialde horiak

> 🇪🇸 [Español](README.md) · 🇬🇧 [English](README.en.md) · 🇪🇺 **Euskara** · 🌍 [Bable / Asturianu](README.ast.md)

**Espainiako IKEA denden kontaktu-datuak eta erreferentziazko
pertsonak** (denda handiak, IKEA Shop dendak eta plangintza-guneak)
bilatzeko programa, internetik gabe: helbidea, telefono zentrala
**900 400 922**, webgune ofiziala, ohiko ordutegia eta, IKEA-k dendako
orrian argitaratzen duenean, **dendako zuzendaritza** (erreferentziazko
pertsona).

![MIT lizentzia](https://img.shields.io/badge/lizentzia-MIT-green)
![Java](https://img.shields.io/badge/Java-17%2B-orange)
![.NET](https://img.shields.io/badge/.NET-8%2B-blueviolet)

## ✨ Zer dakarren

- **Linuxerako bertsioa Javaz** (`java/`) — kanpoko mendekotasunik gabe, JDK soila.
- **Windows-erako bertsioa .NET 8z** (`dotnet/`) — plataformaz gaindiko .NET kodea.
- **62 fitxa** `datos/datos.json` fitxategian, webgune ofizialean
  kontsultatuak
  [ikea.com/es/es/stores](https://www.ikea.com/es/es/stores/) 2026-12-12an:
  18 denda handi, 9 IKEA Shop, 22 plangintza-gune, 8 erreferentziazko
  pertsona eta 5 zerbitzu zentral (bezeroarentzako arreta, produktuen
  segurtasuna, IKEA Family, IKEA Enpresentzat eta IKEA Islas).
- **Maiuskulak eta azentuak kontuan hartzen ez dituen** bilaketa
  (`alcorcon`-ek Alcorcón aurkitzen du) eta iragazkiak
  autonomia-erkidegoaren (`--area`), probintziaren
  (`--provincia`/`--grupo`) eta karguaren (`--cargo`) arabera.
- Testu- edo **JSON** irteera (`--json`), modu interaktiboa eta
  autoprobak (`--probar`).
- Gida didaktikoa 🇪🇸 gaztelaniaz, 🇬🇧 ingelesez, 🇪🇺 euskaraz eta
  🌍 asturieraz (`docs/` karpeta).

> ℹ️ **Datuen zintzotasun-oharra:** IKEA-k bezeroarentzako arreta
> **900 400 922** telefonoan zentralizatzen du (astelehenetik
> larunbatera 10:00–20:00) eta ez du denda bakoitzaren telefono
> zuzenik ezta posta pertsonalik argitaratzen. Horregatik ez da
> daturik asmatzen: erreferentziazko pertsonak IKEA-k berak
> argitaratzen dituen zuzendaritzak dira soilik, telefono/posta
> pertsonalik gabe. Helbide zehatz egiaztaturik ez duten
> plangintza-guneek hala diote beraien fitxan («kontsultatu helbide
> zehatza webgune ofizialean»). Beti nagusi izango da
> [webgune ofiziala](https://www.ikea.com/es/es/stores/).

## 🚀 Erabilera azkarra

### 🐧 Linux (Java)

JDK 17 edo gorago behar da.

```bash
cd java
bash build-linux.sh
./paginas-amarillas-ikea-espana --listar
./paginas-amarillas-ikea-espana --buscar asturias
./paginas-amarillas-ikea-espana --area madrid
./paginas-amarillas-ikea-espana --provincia asturias
./paginas-amarillas-ikea-espana --cargo "directora de tienda"
./paginas-amarillas-ikea-espana --probar        # autoproba
./paginas-amarillas-ikea-espana                 # modu interaktiboa
```

Eskuiz, scriptik gabe:

```bash
javac -encoding UTF-8 -d build PaginasAmarillasIkeaEspana.java DatosEmergencia.java
java -cp build PaginasAmarillasIkeaEspana --buscar alcorcon
```

### 🪟 Windows (.NET 8)

Konpilatzeko [.NET SDK 8+](https://dotnet.microsoft.com/download/dotnet)
behar da (exekutatzeko .NET 8+ runtime-a besterik ez;
`RollForward` darama, runtime berriagoekin ere dabil).

Klik bikoitza `dotnet\build-windows.bat` fitxategian, edo terminalean:

```bat
dotnet publish dotnet\PaginasAmarillasIkeaEspana\PaginasAmarillasIkeaEspana.csproj -c Release -o publish
publish\PaginasAmarillasIkeaEspana.exe --buscar asturias
publish\PaginasAmarillasIkeaEspana.exe --area madrid
publish\PaginasAmarillasIkeaEspana.exe --probar
```

Biek honakoak ere onartzen dituzte: `--id <identifikatzailea>`, `--help`,
bilaketa librea (`programa asturias`) eta `--json`
(`--buscar asturias --json`-ek JSON balioduna itzultzen du).

Modu interaktiboan honakoak idazten dira: `buscar <testua>`, `listar`,
`area <testua>`, `provincia <testua>`, `grupo <testua>`, `cargo <testua>`,
`ayuda`, `salir`.

## 📝 Datuak editatzea

Den-dena [`datos/datos.json`](datos/datos.json) fitxategian dago: fitxa
bakoitza objektu bat da, `id`, `nombre`, `tipo`, `cargo`, `area`
(autonomia-erkidegoa edo zerbitzua), `grupo` (probintzia), `telefono`,
`email`, `direccion`, `web`, `horario`, `notas` eta `palabrasClave`
(bilatzeko hitz gehigarriak) eremuekin. Fitxategia editatzea nahikoa
da bi programentzat; txertatutako larrialdi-kopia ere freskatzeko:

```bash
python3 tools/generar_datos_emergencia.py
```

Beste datu-fitxategi batera seinalatu dezakezu
`PAGINAS_IKEA_ESPANA_JSON` ingurune-aldagaiarekin. Datu-fitxategirik
gabe, bi programak txertatutako kopiarekin dabiltza (62 fitxa).

## ✅ Probak

```bash
bash scripts/probar.sh
```

Bi bertsioak konpilatu eta probatzen ditu: IKEA Asturiasen bilaketa,
azenturik gabeko bilaketa («alcorcon»), erreferentziazko pertsonak
(«gemma arranz», «pablo sanz»), area/probintzia iragazkiak,
plangintza-guneak, JSON irteera balioduna, emaitzarik gabeko bilaketa
eta 900 400 922 telefono zentrala. v1.0.0-ren emaitza: **guztiak
gaindituak Javan eta .NETen** (ikus `RESULTADO_PRUEBAS.md`).

## 🔀 Biltegia eta ispilu (GitHub ⇄ GitLab)

- GitHub: https://github.com/BENDER35/paginas-amarillas-ikeas-espana
- GitLab (ispilua): https://gitlab.com/BENDER_5000/paginas-amarillas-ikeas-espana

Ispilua **automatikoa eta noranzko bikoa** da:

1. GitHuberako bultzada bakoitza GitLabera islatzen da
   (`git push --mirror`) `.github/workflows/mirror-a-gitlab.yml`
   lan-fluxuaren bidez.
2. GitLaberako bultzada bakoitza (`main` edo etiketak) GitHubera
   islatzen da `.gitlab-ci.yml`-ko `mirror-a-github` lanaren bidez.
3. Segurtasun-sare gisa, GitHub Actionseko lan programatu batek
   (`.github/workflows/espejo-gitlab-a-github-programado.yml`, 15
   minuturo) GitLaben bakarrik dagoen aurrerapen oro islatzen du
   GitHuben (GitLab CIren minutuk kuota agortuta badago erabilgarria;
   *fast-forward* aurrerapenak soilik bultzatzen ditu: adar batek
   dibergitzen badu, ez du ezer ukitzen).
4. Tokiko erreskatea eskuiz: `bash scripts/mirror_sync.sh`.

Erreferentziak bultzatzeak ez du commit berririk sortzen, beraz bi
ispiluak begiztarik gabe amaitzen dira: bigarren heltzen denak SHA
berberak aurkitzen ditu. Egiaztapenaren xehetasuna:
`VERIFICACION_MIRROR.md`.

## 📦 Deskargak (ZIP releasea)

Argitaratutako bertsio bakoitzak
**`paginas-amarillas-ikeas-espana-vX.Y.Z.zip`** fitxategia dakar
(Java + .NET iturburu-kodea, datuak, dokumentazioa eta scriptak,
Linuxerako `.jar` eta Windows-erako `.exe` konpilatuta) GitHubeko eta
GitLabeko *Releases*-etan. Deskonprimitu eta jarraitu goiko «Erabilera
azkarra». Berriro sortzeko:

```bash
bash scripts/crear-release-zip.sh v1.0.0 dist
```

## 📚 Dokumentazioa

- 🇪🇸 [Gida didaktikoa (gaztelania)](docs/GUIA_DIDACTICA_ES.md)
- 🇬🇧 [Didactic guide (English)](docs/GUIA_DIDACTICA_EN.md)
- 🇪🇺 [Gida didaktikoa (euskara)](docs/GUIA_DIDACTICA_EU.md)
- 🌍 [Guía didáctica n'asturianu/bable](docs/GUIA_DIDACTICA_AST.md)
- 🪟 [Windows (.NET)](dotnet/README-WINDOWS.md)

## ⚖️ Lizentzia eta iturriak

MIT — ikusi [`LICENSE`](LICENSE). Datu publikoak
[ikea.com/es](https://www.ikea.com/es/es/stores/) gunean kontsultatuak:
denden zerrenda, [harremanetarako](https://www.ikea.com/es/es/customer-service/contact-us/)
orria (900 400 922 telefonoa) eta denda bakoitzaren orri ofizialak
(helbidea, ordutegia eta argitaratzen denean dendako zuzendaritza),
2026-12-12an. Proiektu didaktiko independentea, IKEA-rekin afiliaziorik gabe.

---

## Lege-oharra

- **Izaki ez-ofiziala:** Proiektu hau herritarren ekimen informatiboa da, eta ez du loturarik datuak biltzen diren administrazio, erakunde edo enpresarekin. Ez da arreta edo tramiteetarako bide ofizial bat.
- **Egiazintasuna eta eguneratzea:** Datuak iturri publiko eta ofizialetatik datoz, hala adierazita dagoenean, baina akatsak izan ditzakete edo eguneratu gabe gelditu daitezke aurretiko abisurik gabe. Egiaztatu informazioa beti iturri ofizialean, erabilera ofizial edo garrantzitsuren aurretik.
- **Datu pertsonalak:** Harremanetarako datu publikoak bakarrik sartzen dira (kargu publikoak, zentralitako eta zerbitzuetako telefonoak, eta erakunde-webguneak). Kaltetutako pertsona bazara eta zure datuen zuzenketa, eguneratzea edo ezabatzea eskatu nahi baduzu, ireki *issue* bat biltegi honetan edo jarri harremanetan proiektuaren titularrarekin. Tratamendua (EB) 2016/679 Erregelamenduaren (DBEO/GDPR) eta 3/2018 Lege Organikoaren (LOPDGDD) arabera egiten da.
- **Jabetza intelektuala eta berrerabilpena:** Kodea `LICENSE` fitxategian adierazitako lizentziaren babesean banatzen da, halakorik badago. Hirugarrenen datuak eta edukiak dagozkien titularrenak dira, eta iturri bakoitzak argitaratutako baldintzak errespetatuz berrerabili behar dira (adibidez, open data baldintzak edo ODbL lizentzia, hala dagokionean).
- **Erantzukizuna:** Egilea ez da informazioaren erabileraz, horretan oinarritutako erabakietatik sortutako kalteez, ezta estekatutako guneetako edukiez ere erantzule egiten. Proiektu hau erabiltzeak lege-oharra onartzea dakar.
- **Larrialdiak eta curriculumak bidaltzea:** Ez erabili direktorio honetako telefonoak, helbide elektronikoak ezta helbideak ere larrialdietarako edo erakunderen edo enpresaren giza baliabideen sailera zure curriculuma bidaltzeko. Larrialdi-kasu batean deitu 112 zenbakira edo jarri harremanetan zuzenean dagokion zerbitzu ofizialarekin, eta zure curriculuma bidaltzeko erabili erakunde edo enpresa bakoitzaren lan-kanal ofizialak bakarrik. Proiektu hau informazio-direktorio bat baino ez da, eta ez da arreta, izapide edo langileen hautaketarako bide ofizial bat.

<!-- email-linkedin-v1.1.0 -->
## Posta elektronikoaren eta LinkedInen bidezko bilaketa (v1.1.0, 2026-12-13)

Serie honetako datu-base guztiek posta elektronikoaren eta LinkedIn kontuaren bidezko bilaketa onartzen dute. Mendekotasunik gabeko tresna komun:

```bash
python3 buscar_contactos.py --email testua
python3 buscar_contactos.py --linkedin enpresa
python3 buscar_contactos.py --con-email
python3 buscar_contactos.py --con-linkedin
```

`email_verificacion` zutabeak posta bakoitzaren egoera erakusten du (`ok_mx`, `sintaxis_ok_sin_mx`, `sintaxis_invalida`, `sin_correo_publicado`) eta `linkedin` zutabeak egiaztatutako enpresa orria dauka existitzen bada. Xehetasunak: `VERIFICACION_EMAIL_LINKEDIN_2026-12-13.md`.
