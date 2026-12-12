# Windows (.NET) — Páginas Amarillas de los IKEA de España

> 🇪🇸 Español · 🇬🇧 [English](../README.en.md) · 🇪🇺 [Euskara](../README.eu.md) · 🌍 [Bable / Asturianu](../README.ast.md)

## Qué es

Versión para **Windows** del programa «Páginas Amarillas de los IKEA de
España»: permite buscar los datos de contacto (dirección, teléfono
central, web y horario) y las personas de referencia (direcciones de
tienda publicadas por IKEA) de las tiendas IKEA de España, sin conexión
a internet, desde la terminal.

## Requisitos

- **.NET SDK 8 o superior** para compilar (https://dotnet.microsoft.com/download/dotnet/8.0),
  o solo el **runtime** de .NET 8 si ya te dan el ejecutable compilado.
  El proyecto incluye `<RollForward>LatestMajor</RollForward>`, así que
  también funciona con runtimes superiores (p. ej. .NET 10).
- Windows 10/11 (funciona igual en Linux/macOS si tienes .NET, porque es
  código .NET multiplataforma; se compila igual con `dotnet build`).

## Compilar

Doble clic en **`build-windows.bat`**, o en una terminal:

```bat
dotnet publish PaginasAmarillasIkeaEspana\PaginasAmarillasIkeaEspana.csproj -c Release -o publish
```

## Ejecutar

```bat
publish\PaginasAmarillasIkeaEspana.exe --listar
publish\PaginasAmarillasIkeaEspana.exe --buscar asturias
publish\PaginasAmarillasIkeaEspana.exe --area madrid
publish\PaginasAmarillasIkeaEspana.exe --provincia asturias
publish\PaginasAmarillasIkeaEspana.exe --cargo "directora de tienda"
publish\PaginasAmarillasIkeaEspana.exe --probar
publish\PaginasAmarillasIkeaEspana.exe            :: modo interactivo
```

- La búsqueda ignora mayúsculas y acentos: `alcorcon` encuentra Alcorcón.
- Añade `--json` para obtener la salida en JSON (`--buscar asturias --json`).
- Los datos viven en `..\datos\datos.json`; si no se encuentra el archivo,
  se usan los datos incrustados de emergencia (`DatosEmergencia.cs`).
  Puedes forzar otra ruta con la variable `PAGINAS_IKEA_ESPANA_JSON`.

## Editar los datos

Edita `datos/datos.json` (Bloc de notas o cualquier editor). Si quieres
actualizar también la copia incrustada, ejecuta con Python 3:

```bat
python tools\generar_datos_emergencia.py
```

> Nota de datos: IKEA centraliza la atención al cliente en el teléfono
> **900 400 922** y no publica teléfonos directos de tienda ni correos
> personales. Las fichas no inventan datos personales: las personas de
> referencia se limitan a la dirección de tienda que IKEA publica en la
> web oficial de cada tienda.
