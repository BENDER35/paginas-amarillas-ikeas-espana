# 📚 Guía didáctica n'asturianu/bable — Páxines marielles de los IKEA d'España

> 🇪🇸 [Español](GUIA_DIDACTICA_ES.md) · 🇬🇧 [English](GUIA_DIDACTICA_EN.md) · 🇪🇺 [Euskara](GUIA_DIDACTICA_EU.md) · 🌍 **Bable / Asturianu**

Esta guía enséñate, pasu a pasu, qué ye'l programa, cómo instalalu y
cómo usalu en **Linux (Java)** y en **Windows (.NET)**. Nun precises
saber programar pa usalu, pero al final hai exercicios pa quien quiera
aprender cómo funciona por dientro.

---

## 1. ¿Qué ye esti programa?

Ye una **axenda telefónica y d'adreces** de los IKEA d'España que vive
nel to ordenador. Guarda 62 fiches:

| Tipu | Cantidá | Qué ye |
|---|---:|---|
| Tienda grande | 18 | Almería, Jerez, Málaga, Sevilla, Zaragoza, Asturias, Valladolid, Badalona, Gran Vía L'Hospitalet, Sabadell, A Coruña, Alcorcón, Ensanche de Vallecas, San Sebastián de los Reyes, Torrejón, Murcia, Barakaldo y Valencia (Alfafar) |
| IKEA Shop | 9 | Goya, La Vaguada, Leganés, Granada, Diagonal, Glòries, Pamplona, Vitoria-Gasteiz y Santander |
| Espaciu de planificación | 22 | Xixón, Burgos, Lleón, Bilbao, San Sebastián, Logroño, Vigo… |
| Persona de referencia | 8 | Direiciones de tienda que IKEA publica na so web |
| Servicios centrales | 5 | Atención al veceru (900 400 922), seguridá de productos, IKEA Family, IKEA pa Empreses ya IKEA Islas |

Cada ficha tien: nome, tipu, cargu, comunidá autónoma, provincia,
teléfonu, corréu (si se publica), direición, web, horariu, notes y
palabres clave pa atopala al buscar.

> **Importante sobro los datos:** IKEA atiende al veceru dende'l teléfonu
> central **900 400 922** y nun publica teléfonu directu de tienda nin
> corréus personales. Esti programa **nun inventa datos**: onde solo hai
> teléfonu central, dílo. Les direiciones de tienda son les que la web
> oficial d'IKEA publica na páxina de cada tienda (consulta: 12-12-2026).
> Si un datu cambia, manda siempre la [web oficial](https://www.ikea.com/es/es/stores/).

## 2. ¿Qué necesito?

| Sistema | Necesites | Pa comprobalu |
|---|---|---|
| 🐧 Linux | Java 17 o superior (JDK pa compilar) | `java -version` y `javac -version` |
| 🪟 Windows | .NET SDK 8+ pa compilar, o solo'l runtime .NET 8+ pa executar | `dotnet --info` |

Sin estos programas, el sistema va diciete algo como «comandu non
atopáu». N'Ubuntu/Debian: `sudo apt install default-jdk`. Pa .NET:
https://dotnet.microsoft.com/download/dotnet

## 3. Primer prueba en Linux (2 minutos)

```bash
cd java
bash build-linux.sh          # compila y crea'l llanzador
./paginas-amarillas-ikea-espana --listar        # les 62 fiches
./paginas-amarillas-ikea-espana --buscar asturias
./paginas-amarillas-ikea-espana --probar        # autoprobá: tien que dicir OK en tou
```

Si `--probar` diz `RESULTADO: TODAS LAS PRUEBAS SUPERADAS`, tou funciona.

### A mano, ensin el script (así se fai «de verdá»)

```bash
javac -encoding UTF-8 -d build PaginasAmarillasIkeaEspana.java DatosEmergencia.java
java -cp build PaginasAmarillasIkeaEspana --buscar alcorcon
```

- `javac ...` tradux el códigu Java a códigu que la máquina virtual Java entiende.
- `-encoding UTF-8` fai que les tildes y la «ñ» se lean bien.
- `-d build` dexa les clases compilaes na carpeta `build/`.
- `java -cp build NomeClase` executa'l programa.

## 4. Primer prueba en Windows (con .NET)

Doble clic en `dotnet\build-windows.bat` (o nuna terminal):

```bat
dotnet publish dotnet\PaginasAmarillasIkeaEspana\PaginasAmarillasIkeaEspana.csproj -c Release -o publish
publish\PaginasAmarillasIkeaEspana.exe --buscar asturias
publish\PaginasAmarillasIkeaEspana.exe --probar
```

El `.csproj` inclúi `RollForward=LatestMajor`: el programa, escritu pa
.NET 8, tamién arranca con runtimes .NET 9, 10… posteriores.

## 5. Cómo buscar (los 6 comandos que importen)

| Comandu | Qué fai | Exemplu |
|---|---|---|
| `--listar` | Amuesa todes les fiches | `--listar` |
| `--buscar <testu>` | Busca en nome, cargu, direición, notes… | `--buscar alcorcon` |
| `--area <testu>` | Filtra por comunidá autónoma | `--area madrid` |
| `--provincia <testu>` | Filtra por provincia (tamién `--grupo`) | `--provincia asturias` |
| `--cargo <testu>` | Filtra por cargu | `--cargo "directora de tienda"` |
| `--id <id>` | Una ficha pol so identificador | `--id ikea-asturias` |
| `--probar` | Autoprobá automática | `--probar` |
| `--json` | Salida en JSON (pa otros programes) | `--buscar asturias --json` |

Ensin argumentos entra en **modo interactiu**: escribes `buscar asturias`,
`listar`, `area madrid`, `provincia zaragoza`, `ayuda` o `salir`. Si
escribes testu sueltu, tamién busca.

### Trucos de busca

- **Ensin acentos val:** `alcorcon`, `torrejon`, `coruna` atopen
  Alcorcón, Torrejón y A Coruña. El programa «normaliza» el testu
  quitando les marques diacrítices antes de comparar.
- **Varies palabres = tienen qu' tar toes:** `--buscar "gemma arranz"`
  atopa a la direutora d'IKEA Alcorcón publicada por IKEA.
- **Persona de referencia:** `--cargo "directora de tienda"` llista a les
  persones de referencia. Les sos fiches nun lleven teléfonu personal
  porque IKEA nun lu publica: hai que contautar na tienda o nel 900 400 922.

## 6. ¿D'ónde salen los datos? Editar `datos.json`

Los programes busquen el ficheru `datos/datos.json` xubiendo carpetes
dende onde s'executen. Si nun lu atopen, usen una **copia incrustada**
(`DatosEmergencia.java` / `.cs`), asina'l programa nunca queda «ensin
axenda». Tamién puedes forzar la ruta cola variable
`PAGINAS_IKEA_ESPANA_JSON=/ruta/datos.json`.

Pa correxir o añadir una ficha, edita `datos/datos.json` con cualquier
editor de testu. Cada ficha ye un oxetu JSON ensin aniamientu:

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

Dempués d'editar, actualiza la copia incrustada y vuelve a probar:

```bash
python3 tools/generar_datos_emergencia.py
bash scripts/probar.sh
```

Validación rápida del JSON: `python3 -m json.tool datos/datos.json > /dev/null && echo OK`

## 7. Problemes frecuentes

| Síntoma | Causa probable | Solución |
|---|---|---|
| «command not found: javac» | Falta'l JDK | Instala Java 17+ (`sudo apt install default-jdk`) |
| «You must install or update .NET» | Runtime .NET 8 ausente (el `RollForward` ya ta puestu equí) | Instala .NET 8 o superior |
| Lletres rares (Ã±) | Terminal ensin UTF-8 | Usa una terminal UTF-8; el programa fuerza UTF-8 |
| «Sin resultados» | Pallabra mui rara | Prueba con `--listar` o una pallabra más corta |
| Nun atopa `datos.json` | Executas dende otra carpeta mui alloñada | Muévete a la carpeta del proyeutu o usa `PAGINAS_IKEA_ESPANA_JSON` (usará la copia incrustada) |

## 8. Exercicios pa practicar (y aprender programación)

1. **Modu detective:** atopa la direición d'IKEA Asturias ensin mirar la
   web: `--buscar "parque principado"`.
2. **Por comunidá:** llista todes les fiches de Madrid con `--area madrid`
   y cuenta cuántes hai (tiendes + persones + espacios).
3. **Persones de referencia:** `--cargo "directora de tienda"` y depués
   `--cargo "director de tienda"`. ¿Qué diferencia hai ente dambes fiches?
4. **La to propia ficha:** copia una ficha en `datos/datos.json`, cambia
   el `id` y el `nombre` por «Mi tienda de prueba», rexenera la copia
   incrustada y comprueba con `--probar` que tou sigue en verde.
5. **JSON pa los tos programes:** `--listar --json > fiches.json` y ábrilu
   con Python: `python3 -c "import json;print(len(json.load(open('fiches.json'))))"`.
6. **Lee'l códigu:** abre `java/PaginasAmarillasIkeaEspana.java` y busca
   el métodu `normalizar`. ¿Qué fai llinia a llinia? Compáralu col
   `Normalizar` de `Program.cs` (C#): ye la mesma idea n'otru llinguaxe.
7. **Doble espeyu:** fai un commit en GitLab y comprueba que apaez en
   GitHub ensin tocar el to ordenador (trabayu programáu cada 15
   minutos). Detalle en `VERIFICACION_MIRROR.md`.

## 9. Resumen pa llevate

- Dos programes, una sola axenda (`datos/datos.json`): **Java en Linux**
  y **.NET/C# en Windows**, coles mesmes funciones.
- Busca tolerante colos acentos y les mayúscules; filtros por comunidá,
  provincia y cargu; salida JSON; autoprobá con `--probar`.
- Datos públicos y honestos: teléfonu central 900 400 922, ensin datos
  personales inventaos, y la web oficial manda.
