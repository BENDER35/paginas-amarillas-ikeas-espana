# 📚 Gida didaktikoa — Espainiako IKEA dendak (orrialde horiak)

> 🇪🇸 [Español](GUIA_DIDACTICA_ES.md) · 🇬🇧 [English](GUIA_DIDACTICA_EN.md) · 🇪🇺 **Euskara** · 🌍 [Bable / Asturianu](GUIA_DIDACTICA_AST.md)

Gida honek, urratsez urrats, programa zer den, nola instalatu eta nola
erabili erakusten dizu **Linuxen (Java)** eta **Windowsen (.NET)**.
Ez duzu programatzen jakin beharrik erabiltzeko, baina bukaeran
barrutik nola dabilen ikasi nahi duenarentzako ariketak aurkituko dituzu.

---

## 1. Zer da programa hau?

Espainiako IKEA denden **telefono eta helbide-agenda** bat da, zure
ordenagailuan bizi dena. 62 fitxa gordetzen ditu:

| Mota | Kopurua | Zer den |
|---|---:|---|
| Denda handia | 18 | Almería, Jerez, Málaga, Sevilla, Zaragoza, Asturias, Valladolid, Badalona, Gran Vía L'Hospitalet, Sabadell, A Coruña, Alcorcón, Ensanche de Vallecas, San Sebastián de los Reyes, Torrejón, Murcia, Barakaldo eta Valentzia (Alfafar) |
| IKEA Shop | 9 | Goya, La Vaguada, Leganés, Granada, Diagonal, Glòries, Iruñea, Gasteiz eta Santander |
| Plangintza-gunea | 22 | Gijón, Burgos, León, Bilbo, Donostia, Logroño, Vigo… |
| Erreferentziazko pertsona | 8 | IKEA-k bere webgunean argitaratzen dituen dendako zuzendaritza |
| Zerbitzu zentralak | 5 | Bezeroarentzako arreta (900 400 922), produktuen segurtasuna, IKEA Family, IKEA Enpresentzat eta IKEA Islas |

Fitxa bakoitzak du: izena, mota, kargua, autonomia-erkidegoa,
probintzia, telefonoa, posta elektronikoa (argitaratzen bada),
helbidea, webgunea, ordutegia, oharrak eta bilatzeko hitzak.

> **Datuen gainean garrantzitsua:** IKEA-k bezeroak telefono zentraletik
> (**900 400 922**) artatzen ditu eta ez du denda bakoitzaren telefono
> zuzenik ezta posta pertsonalik argitaratzen. Programa honek **ez du
> daturik asmatzen**: telefono zentrala besterik ez dagoenean, hala dio.
> Dendako zuzendaritzak IKEA-k denda bakoitzaren orrian argitaratzen
> dituenak dira (kontsulta: 2026-12-12). Beti nagusi izango da
> [webgune ofiziala](https://www.ikea.com/es/es/stores/).

## 2. Zer behar dut?

| Sistema | Behar duzuna | Egiaztatzeko |
|---|---|---|
| 🐧 Linux | Java 17 edo gorago (JDK konpilatzeko) | `java -version` eta `javac -version` |
| 🪟 Windows | .NET SDK 8+ konpilatzeko, edo .NET 8+ runtime-a exekutatzeko | `dotnet --info` |

Horiek gabe «command not found» moduko mezua ikusiko duzu.
Ubuntu/Debianen: `sudo apt install default-jdk`. .NETentzat:
https://dotnet.microsoft.com/download/dotnet

## 3. Lehenengo proba Linuxen (2 minutu)

```bash
cd java
bash build-linux.sh          # konpilatu eta abiarazlea sortu
./paginas-amarillas-ikea-espana --listar        # 62 fitxak
./paginas-amarillas-ikea-espana --buscar asturias
./paginas-amarillas-ikea-espana --probar        # autoprobak: denak OK izan behar du
```

`--probar`-k `RESULTADO: TODAS LAS PRUEBAS SUPERADAS` esaten badu, dena dabil.

### Eskuiz, scriptik gabe (modu «erreala»)

```bash
javac -encoding UTF-8 -d build PaginasAmarillasIkeaEspana.java DatosEmergencia.java
java -cp build PaginasAmarillasIkeaEspana --buscar alcorcon
```

- `javac ...` Java kodea makina birtualak ulertzen duen kode bihurtzen du.
- `-encoding UTF-8` azentuak eta «ñ» zuzen irakurtzeko da.
- `-d build` konpilatutako klaseak `build/` karpetan uzten ditu.
- `java -cp build KlaseIzena` programa exekutatzen du.

## 4. Lehenengo proba Windowsen (.NETekin)

`dotnet\build-windows.bat` fitxategian klik bikoitza (edo terminalean):

```bat
dotnet publish dotnet\PaginasAmarillasIkeaEspana\PaginasAmarillasIkeaEspana.csproj -c Release -o publish
publish\PaginasAmarillasIkeaEspana.exe --buscar asturias
publish\PaginasAmarillasIkeaEspana.exe --probar
```

`.csproj`-ak `RollForward=LatestMajor` du: .NET 8rentzat idatzita,
runtime berriagoekin ere (.NET 9, 10…) abiarazten da.

## 5. Nola bilatu (garrantzitsuak diren 6 komandoak)

| Komandoa | Zer egiten duen | Adibidea |
|---|---|---|
| `--listar` | Fitxa guztiak erakusten ditu | `--listar` |
| `--buscar <testua>` | Izena, kargua, helbidea, oharrak… bilatzen ditu | `--buscar alcorcon` |
| `--area <testua>` | Autonomia-erkidegoaren arabera iragazten du | `--area madrid` |
| `--provincia <testua>` | Probintziaren arabera iragazten du (`--grupo` ere bai) | `--provincia asturias` |
| `--cargo <testua>` | Karguaren arabera iragazten du | `--cargo "directora de tienda"` |
| `--id <id>` | Fitxa bat identifikatzailearen arabera | `--id ikea-asturias` |
| `--probar` | Autoproba automatikoa | `--probar` |
| `--json` | JSON irteera (beste programentzat) | `--buscar asturias --json` |

Argumenturik gabe **modu interaktibora** sartzen da: `buscar asturias`,
`listar`, `area madrid`, `provincia zaragoza`, `ayuda` edo `salir`
idatzi. Testu soltea idatziz gero ere bilatzen du.

### Bilaketa-trukak

- **Azenturik gabe ere balio du:** `alcorcon`, `torrejon`, `coruna`
  terminoek Alcorcón, Torrejón eta A Coruña aurkitzen dituzte.
  Programak testua «normalizatzen» du, marka diakritikoak kenduz.
- **Hitz anitz = guztiak egon behar dira:** `--buscar "gemma arranz"`
  komandoak IKEA-k argitaratutako Alcorcóneko zuzendaria aurkitzen du.
- **Erreferentziazko pertsona:** `--cargo "directora de tienda"` komandoak
  erreferentziazko pertsonak zerrendatzen ditu. Beraien fitxek ez dute
  telefono pertsonalik, IKEA-k ez duelako argitaratzen: dendara joan
  edo 900 400 922 telefonora deitu behar da.

## 6. Nondik datoz datuak? `datos.json` editatzea

Programa biek `datos/datos.json` fitxategia bilatzen dute, exekutatzen
diren tokitik karpetaz karpeta igoz. Aurkitu ezean, **txertatutako kopia**
bat erabiltzen dute (`DatosEmergencia.java` / `.cs`), agenda inoiz
gabe ez geratzeko. Bidea ere behartu dezakezu:
`PAGINAS_IKEA_ESPANA_JSON=/bidea/datos.json`.

Fitxa bat zuzendu edo gehitzeko, editatu `datos/datos.json` testu-editore
edozeinekin. Fitxa bakoitza JSON objektu laua da:

```json
{
  "id": "ikea-asturias",
  "nombre": "IKEA Asturias",
  "tipo": "Tienda",
  "cargo": "Tienda IKEA en Asturias",
  "area": "Asturias",
  "grupo": "Asturias",
  "telefono": "900 400 922",
  "email": "",
  "direccion": "C.C. Parque Principado, A-66 KM 4,5, Pola de Siero (Asturias) 33429",
  "web": "https://www.ikea.com/es/es/stores/asturias/",
  "horario": "Lunes a Sábado 10:00-21:00 ...",
  "notas": "...",
  "palabrasClave": "ikea tienda asturias principado pola siero"
}
```

Editatu ondoren, freskatu txertatutako kopia eta probatu berriro:

```bash
python3 tools/generar_datos_emergencia.py
bash scripts/probar.sh
```

JSON balidazio azkarra: `python3 -m json.tool datos/datos.json > /dev/null && echo OK`

## 7. Ohiko arazoak

| Sintoma | Balizko arrazoia | Konponbidea |
|---|---|---|
| «command not found: javac» | JDK falta da | Instalatu Java 17+ (`sudo apt install default-jdk`) |
| «You must install or update .NET» | .NET 8 runtime-a falta da («RollForward» hemen jarrita dago) | Instalatu .NET 8 edo gorago |
| Letra arraroak (Ã±) | Terminala ez da UTF-8 | Erabili UTF-8 terminala; programak UTF-8 behartzen du |
| «Sin resultados» (emaitzarik gabe) | Hitza arraroegia | Probatu `--listar` edo hitz laburragoa |
| Ezin du `datos.json` aurkitu | Proiektuaren karpetatik urrun exekutatzen ari zara | Mugitu proiektuaren karpetara edo erabili `PAGINAS_IKEA_ESPANA_JSON` (txertatutako kopia erabiliko du) |

## 8. Praktikatzeko ariketak (eta programatzen ikasi)

1. **Detektibe-modua:** aurkitu IKEA Asturiasen helbidea webgunera
   begiratu gabe: `--buscar "parque principado"`.
2. **Erkidegoaren arabera:** zerrendatu Madrilgo fitxa guztiak
   `--area madrid` komandoarekin eta konta itzazu (dendak + pertsonak + guneak).
3. **Erreferentziazko pertsonak:** `--cargo "directora de tienda"` eta
   gero `--cargo "director de tienda"`. Zerk bereizten ditu bi fitxak?
4. **Zure fitxa propioa:** kopiatu fitxa bat `datos/datos.json`-en, aldatu
   `id` eta `nombre` «Nire probako denda» izateko, birsortu txertatutako
   kopia eta egiaztatu `--probar`-k berde jarraitzen duela.
5. **JSON zure programentzat:** `--listar --json > fichas.json` eta ireki
   Python-ekin: `python3 -c "import json;print(len(json.load(open('fichas.json'))))"`.
6. **Irakurri kodea:** ireki `java/PaginasAmarillasIkeaEspana.java` eta
   bilatu `normalizar` metodoa. Zer egiten du lerroz lerro? Konparatu
   `Program.cs`-ko `Normalizar` metodoarekin (C#): ideia bera beste lengoaia batean.
7. **Ispilu bikoitza:** egin commit bat GitLaben eta egiaztatu GitHuben
   agertzen dela zure ordenagailua ukitu gabe (15 minutuz behin egiten
   den lan programatua). Xehetasunak `VERIFICACION_MIRROR.md` fitxategian.

## 9. Etxera eramateko laburpena

- Bi programa, agenda bakarra (`datos/datos.json`): **Java Linuxen**
  eta **.NET/C# Windowsen**, funtzio berberekin.
- Azentu eta maiuskulekin tolerantea den bilaketa; iragazkiak
  erkidegoaren, probintziaren eta karguaren arabera; JSON irteera;
  `--probar` autoprobak.
- Datu publiko eta zintzoak: 900 400 922 telefono zentrala, asmatutako
  daturik ez, eta webgune ofiziala agintzen du.
