# 📚 Didactic guide — Yellow Pages of IKEA stores in Spain

> 🇪🇸 [Español](GUIA_DIDACTICA_ES.md) · 🇬🇧 **English** · 🇪🇺 [Euskara](GUIA_DIDACTICA_EU.md) · 🌍 [Bable / Asturianu](GUIA_DIDACTICA_AST.md)

This guide teaches you, step by step, what the program is, how to
install it and how to use it on **Linux (Java)** and **Windows (.NET)**.
You do not need to be a programmer to use it, but at the end there are
exercises for those who want to learn how it works inside.

---

## 1. What is this program?

It is a **phone and address directory** of IKEA stores in Spain that
lives on your computer. It stores 62 records:

| Type | Count | What it is |
|---|---:|---|
| Large store | 18 | Almería, Jerez, Málaga, Sevilla, Zaragoza, Asturias, Valladolid, Badalona, Gran Vía L'Hospitalet, Sabadell, A Coruña, Alcorcón, Ensanche de Vallecas, San Sebastián de los Reyes, Torrejón, Murcia, Barakaldo and Valencia (Alfafar) |
| IKEA Shop | 9 | Goya, La Vaguada, Leganés, Granada, Diagonal, Glòries, Pamplona, Vitoria-Gasteiz and Santander |
| Planning studio | 22 | Gijón, Burgos, León, Bilbao, San Sebastián, Logroño, Vigo… |
| Reference person | 8 | Store managers published by IKEA on its website |
| Central services | 5 | Customer service (900 400 922), product safety, IKEA Family, IKEA for Business and IKEA Islas |

Each record has: name, type, role, autonomous community, province,
phone, email (if published), address, website, opening hours, notes
and keywords to find it when searching.

> **Important about the data:** IKEA serves customers from the central
> phone **900 400 922** and does not publish direct store phone numbers
> or personal emails. This program **does not invent data**: where only
> the central number exists, it says so. Store manager names are those
> IKEA itself publishes on each store page (checked: 12-12-2026). The
> [official website](https://www.ikea.com/es/es/stores/) always wins.

## 2. What do I need?

| System | You need | To check it |
|---|---|---|
| 🐧 Linux | Java 17 or higher (JDK to compile) | `java -version` and `javac -version` |
| 🪟 Windows | .NET SDK 8+ to compile, or just the .NET 8+ runtime to run | `dotnet --info` |

Without them you will see something like “command not found”. On
Ubuntu/Debian: `sudo apt install default-jdk`. For .NET:
https://dotnet.microsoft.com/download/dotnet

## 3. First test on Linux (2 minutes)

```bash
cd java
bash build-linux.sh          # compiles and creates the launcher
./paginas-amarillas-ikea-espana --listar        # all 62 records
./paginas-amarillas-ikea-espana --buscar asturias
./paginas-amarillas-ikea-espana --probar        # self-test: everything must say OK
```

If `--probar` says `RESULTADO: TODAS LAS PRUEBAS SUPERADAS`, all works.

### By hand, without the script (the “real” way)

```bash
javac -encoding UTF-8 -d build PaginasAmarillasIkeaEspana.java DatosEmergencia.java
java -cp build PaginasAmarillasIkeaEspana --buscar alcorcon
```

- `javac ...` translates Java code into bytecode for the Java virtual machine.
- `-encoding UTF-8` makes accents and “ñ” read correctly.
- `-d build` puts the compiled classes in the `build/` folder.
- `java -cp build ClassName` runs the program.

## 4. First test on Windows (with .NET)

Double-click `dotnet\build-windows.bat` (or in a terminal):

```bat
dotnet publish dotnet\PaginasAmarillasIkeaEspana\PaginasAmarillasIkeaEspana.csproj -c Release -o publish
publish\PaginasAmarillasIkeaEspana.exe --buscar asturias
publish\PaginasAmarillasIkeaEspana.exe --probar
```

The `.csproj` includes `RollForward=LatestMajor`: written for .NET 8,
it also starts on later runtimes (.NET 9, 10…).

## 5. How to search (the 6 commands that matter)

| Command | What it does | Example |
|---|---|---|
| `--listar` | Shows every record | `--listar` |
| `--buscar <text>` | Searches name, role, address, notes… | `--buscar alcorcon` |
| `--area <text>` | Filters by autonomous community | `--area madrid` |
| `--provincia <text>` | Filters by province (also `--grupo`) | `--provincia asturias` |
| `--cargo <text>` | Filters by role | `--cargo "directora de tienda"` |
| `--id <id>` | One record by its identifier | `--id ikea-asturias` |
| `--probar` | Automatic self-test | `--probar` |
| `--json` | JSON output (for other programs) | `--buscar asturias --json` |

With no arguments it enters **interactive mode**: type
`buscar asturias`, `listar`, `area madrid`, `provincia zaragoza`,
`ayuda` or `salir`. Loose text also searches.

### Search tricks

- **No accents needed:** `alcorcon`, `torrejon`, `coruna` find Alcorcón,
  Torrejón and A Coruña. The program “normalizes” text by stripping
  diacritic marks before comparing.
- **Several words = all must match:** `--buscar "gemma arranz"` finds the
  IKEA Alcorcón manager published by IKEA.
- **Reference person:** `--cargo "directora de tienda"` lists reference
  people. Their records have no personal phone because IKEA does not
  publish one: contact the store or 900 400 922.

## 6. Where does the data come from? Editing `datos.json`

Both programs look for `datos/datos.json` walking up folders from where
you run them. If they cannot find it, they use an **embedded copy**
(`DatosEmergencia.java` / `.cs`), so the program is never “without a
directory”. You can force the path with `PAGINAS_IKEA_ESPANA_JSON=/path/data.json`.

To fix or add a record, edit `datos/datos.json` with any text editor.
Each record is a flat JSON object:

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

After editing, refresh the embedded copy and test again:

```bash
python3 tools/generar_datos_emergencia.py
bash scripts/probar.sh
```

Quick JSON validation: `python3 -m json.tool datos/datos.json > /dev/null && echo OK`

## 7. Frequent problems

| Symptom | Likely cause | Fix |
|---|---|---|
| “command not found: javac” | No JDK installed | Install Java 17+ (`sudo apt install default-jdk`) |
| “You must install or update .NET” | .NET 8 runtime missing (RollForward is already set here) | Install .NET 8 or higher |
| Garbled letters (Ã±) | Terminal not UTF-8 | Use a UTF-8 terminal; the program forces UTF-8 |
| “Sin resultados” (no results) | Too exotic a word | Try `--listar` or a shorter word |
| Cannot find `datos.json` | Running far from the project folder | Move to the project folder or set `PAGINAS_IKEA_ESPANA_JSON` (the embedded copy will be used) |

## 8. Practice exercises (and learn programming)

1. **Detective mode:** find IKEA Asturias' address without the website:
   `--buscar "parque principado"`.
2. **By community:** list every Madrid record with `--area madrid` and
   count them (stores + people + studios).
3. **Reference people:** `--cargo "directora de tienda"` then
   `--cargo "director de tienda"`. What differs between the records?
4. **Your own record:** copy a record in `datos/datos.json`, change its
   `id` and `nombre` to “Mi tienda de prueba”, regenerate the embedded
   copy and check `--probar` still passes.
5. **JSON for your programs:** `--listar --json > fichas.json` and open
   it with Python: `python3 -c "import json;print(len(json.load(open('fichas.json'))))"`.
6. **Read the code:** open `java/PaginasAmarillasIkeaEspana.java` and find
   the `normalizar` method. What does it do line by line? Compare it with
   `Normalizar` in `Program.cs` (C#): the same idea in another language.
7. **Double mirror:** push a commit on GitLab and check it appears on
   GitHub without touching your computer (scheduled job every 15
   minutes). Details in `VERIFICACION_MIRROR.md`.

## 9. Summary to take away

- Two programs, one directory (`datos/datos.json`): **Java on Linux**
  and **.NET/C# on Windows**, with identical features.
- Accent- and case-tolerant search; filters by community, province and
  role; JSON output; self-test with `--probar`.
- Public, honest data: central phone 900 400 922, no invented personal
  data, and the official website rules.
