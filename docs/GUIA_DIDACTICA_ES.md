# 📚 Guía didáctica — Páginas Amarillas de los IKEA de España

> 🇪🇸 Español · 🇬🇧 [English](GUIA_DIDACTICA_EN.md) · 🇪🇺 [Euskara](GUIA_DIDACTICA_EU.md) · 🌍 [Bable / Asturianu](GUIA_DIDACTICA_AST.md)

Esta guía te enseña, paso a paso, qué es el programa, cómo instalarlo y
cómo usarlo en **Linux (Java)** y en **Windows (.NET)**. No necesitas
saber programar para usarlo, pero al final encontrarás ejercicios para
quien quiera aprender cómo funciona por dentro.

---

## 1. ¿Qué es este programa?

Es una **agenda telefónica y de direcciones** de los IKEA de España que
vive en tu ordenador. Guarda 62 fichas:

| Tipo | Cantidad | Qué es |
|---|---:|---|
| Tienda grande | 18 | Almería, Jerez, Málaga, Sevilla, Zaragoza, Asturias, Valladolid, Badalona, Gran Vía L'Hospitalet, Sabadell, A Coruña, Alcorcón, Ensanche de Vallecas, San Sebastián de los Reyes, Torrejón, Murcia, Barakaldo y Valencia (Alfafar) |
| IKEA Shop | 9 | Goya, La Vaguada, Leganés, Granada, Diagonal, Glòries, Pamplona, Vitoria-Gasteiz y Santander |
| Espacio de planificación | 22 | Gijón, Burgos, León, Bilbao, San Sebastián, Logroño, Vigo… |
| Persona de referencia | 8 | Direcciones de tienda que IKEA publica en su web |
| Servicios centrales | 5 | Atención al cliente (900 400 922), seguridad de productos, IKEA Family, IKEA para Empresas e IKEA Islas |

Cada ficha tiene: nombre, tipo, cargo, comunidad autónoma, provincia,
teléfono, correo (si se publica), dirección, web, horario, notas y
palabras clave para encontrarla al buscar.

> **Importante sobre los datos:** IKEA atiende al cliente desde el
> teléfono central **900 400 922** y no publica teléfonos directos de
> tienda ni correos personales. Este programa **no inventa datos**:
> donde solo hay teléfono central, lo dice. Las direcciones de tienda
> son las que la web oficial de IKEA publica en la página de cada
> tienda (consulta: 12-12-2026). Si un dato cambia, prevalece la
> [web oficial](https://www.ikea.com/es/es/stores/).

## 2. ¿Qué necesito?

| Sistema | Necesitas | Para comprobarlo |
|---|---|---|
| 🐧 Linux | Java 17 o superior (JDK para compilar) | `java -version` y `javac -version` |
| 🪟 Windows | .NET SDK 8+ para compilar, o solo el runtime .NET 8+ para ejecutar | `dotnet --info` |

Sin esos programas, el sistema te dirá algo como «comando no encontrado».
En Ubuntu/Debian: `sudo apt install default-jdk`. Para .NET:
https://dotnet.microsoft.com/download/dotnet

## 3. Primera prueba en Linux (2 minutos)

```bash
cd java
bash build-linux.sh          # compila y crea el lanzador
./paginas-amarillas-ikea-espana --listar        # las 62 fichas
./paginas-amarillas-ikea-espana --buscar asturias
./paginas-amarillas-ikea-espana --probar        # autoprueba: debe decir OK en todo
```

Si `--probar` dice `RESULTADO: TODAS LAS PRUEBAS SUPERADAS`, todo funciona.

### Sin el script, a mano (así se hace «de verdad»)

```bash
javac -encoding UTF-8 -d build PaginasAmarillasIkeaEspana.java DatosEmergencia.java
java -cp build PaginasAmarillasIkeaEspana --buscar alcorcon
```

- `javac ...` traduce el código Java a código que la máquina virtual Java entiende.
- `-encoding UTF-8` hace que las tildes y la letra «ñ» se lean bien.
- `-d build` deja las clases compiladas en la carpeta `build/`.
- `java -cp build NombreClase` ejecuta el programa.

## 4. Primera prueba en Windows (con .NET)

Doble clic en `dotnet\build-windows.bat` (o en una terminal):

```bat
dotnet publish dotnet\PaginasAmarillasIkeaEspana\PaginasAmarillasIkeaEspana.csproj -c Release -o publish
publish\PaginasAmarillasIkeaEspana.exe --buscar asturias
publish\PaginasAmarillasIkeaEspana.exe --probar
```

El `.csproj` incluye `RollForward=LatestMajor`: el programa, escrito
para .NET 8, también arranca con runtimes .NET 9, 10… posteriores.

## 5. Cómo buscar (los 6 comandos que importan)

| Comando | Qué hace | Ejemplo |
|---|---|---|
| `--listar` | Muestra todas las fichas | `--listar` |
| `--buscar <texto>` | Busca en nombre, cargo, dirección, notas… | `--buscar alcorcon` |
| `--area <texto>` | Filtra por comunidad autónoma | `--area madrid` |
| `--provincia <texto>` | Filtra por provincia (también `--grupo`) | `--provincia asturias` |
| `--cargo <texto>` | Filtra por cargo | `--cargo "directora de tienda"` |
| `--id <id>` | Una ficha por su identificador | `--id ikea-asturias` |
| `--probar` | Autoprueba automática | `--probar` |
| `--json` | Salida en JSON (para otros programas) | `--buscar asturias --json` |

Sin argumentos entra en **modo interactivo**: escribes `buscar asturias`,
`listar`, `area madrid`, `provincia zaragoza`, `ayuda` o `salir`. Si
escribes texto suelto, también busca.

### Trucos de búsqueda

- **Sin acentos vale:** `alcorcon`, `torrejon`, `coruna` encuentran
  Alcorcón, Torrejón y A Coruña. El programa «normaliza» el texto
  quitando las marcas diacríticas antes de comparar.
- **Varias palabras = todas deben estar:** `--buscar "gemma arranz"`
  encuentra a la directora de IKEA Alcorcón publicada por IKEA.
- **Persona de referencia:** `--cargo "director de tienda"` lista a las
  8 personas de referencia. Sus fichas no llevan teléfono personal
  porque IKEA no lo publica: se contacta en tienda o en el 900 400 922.

## 6. ¿De dónde salen los datos? Editar `datos.json`

Los programas buscan el archivo `datos/datos.json` subiendo carpetas
desde donde se ejecutan. Si no lo encuentran, usan una **copia
incrustada** (`DatosEmergencia.java` / `.cs`), así el programa nunca
queda «sin agenda». También puedes forzar la ruta con la variable
`PAGINAS_IKEA_ESPANA_JSON=/ruta/datos.json`.

Para corregir o añadir una ficha, edita `datos/datos.json` con cualquier
editor de texto. Cada ficha es un objeto JSON sin anidar:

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

Tras editar, actualiza la copia incrustada y vuelve a probar:

```bash
python3 tools/generar_datos_emergencia.py
bash scripts/probar.sh
```

Validación rápida del JSON: `python3 -m json.tool datos/datos.json > /dev/null && echo OK`

## 7. Problemas frecuentes

| Síntoma | Causa probable | Solución |
|---|---|---|
| «command not found: javac» | Falta el JDK | Instala Java 17+ (`sudo apt install default-jdk`) |
| «You must install or update .NET» | Runtime .NET 8 ausente y sin RollForward… aquí ya está puesto `LatestMajor` | Instala .NET 8 o superior |
| Letras raras (Ã±) | Terminal sin UTF-8 | Usa una terminal UTF-8; el programa fuerza UTF-8 al compilar/ejecutar |
| «Sin resultados» | Palabra demasiado rara | Prueba con `--listar` o una palabra más corta |
| No encuentra `datos.json` | Ejecutas desde otra carpeta muy alejada | Muévete a la carpeta del proyecto o usa `PAGINAS_IKEA_ESPANA_JSON` (el programa usará la copia incrustada) |

## 8. Ejercicios para practicar (y aprender programación)

1. **Modo detective:** encuentra la dirección de IKEA Asturias sin
   mirar la web: `--buscar "parque principado"`.
2. **Por comunidad:** lista todas las fichas de Madrid con `--area madrid`
   y cuenta cuántas hay (tiendas + personas + espacios).
3. **Personas de referencia:** `--cargo "directora de tienda"` y luego
   `--cargo "director de tienda"`. ¿Qué diferencia hay entre ambas fichas?
4. **Tu propio contacto:** copia una ficha en `datos/datos.json`, cambia
   el `id` y el `nombre` por «Mi tienda de prueba», regenera la copia
   incrustada y comprueba con `--probar` que todo sigue en verde.
5. **JSON para tus programas:** `--listar --json > fichas.json` y ábrelo
   con Python: `python3 -c "import json;print(len(json.load(open('fichas.json'))))"`.
6. **Lee el código:** abre `java/PaginasAmarillasIkeaEspana.java` y busca
   el método `normalizar`. ¿Qué hace línea a línea? Compáralo con
   `Normalizar` en `Program.cs` (C#): es la misma idea en otro lenguaje.
7. **Doble espejo:** haz un commit en GitLab y comprueba que aparece en
   GitHub sin tocar tu ordenador (job programado cada 15 minutos).
   Detalle en `VERIFICACION_MIRROR.md`.

## 9. Resumen para llevarte

- Dos programas, una sola agenda (`datos/datos.json`): **Java en Linux**
  y **.NET/C# en Windows**, con idénticas funciones.
- Búsqueda tolerante con acentos y mayúsculas; filtros por comunidad,
  provincia y cargo; salida JSON; autoprueba con `--probar`.
- Datos públicos y honestos: teléfono central 900 400 922, sin datos
  personales inventados, y la web oficial manda.
