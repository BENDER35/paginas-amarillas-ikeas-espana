using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace PaginasAmarillasIkeaEspana;

/// <summary>
/// Páginas Amarillas de los IKEA de España — versión Windows (.NET).
/// Busca contactos y personas de referencia del IKEA España
/// de España en datos/datos.json. Sin paquetes externos.
///
/// Uso:
///   PaginasAmarillasIkeaEspana --help
///   PaginasAmarillasIkeaEspana --listar
///   PaginasAmarillasIkeaEspana --buscar asturias
///   PaginasAmarillasIkeaEspana --area madrid
///   PaginasAmarillasIkeaEspana --provincia asturias
///   PaginasAmarillasIkeaEspana --probar
///   PaginasAmarillasIkeaEspana                  (modo interactivo)
///
/// La ruta de los datos se puede forzar con PAGINAS_IKEA_ESPANA_JSON.
/// Si no se encuentra el archivo se usan los datos de emergencia
/// incrustados en DatosEmergencia.cs.
/// </summary>
internal static class Program
{
    private const string NombrePrograma = "Páginas Amarillas de los IKEA de España";
    private const string Version = "1.0.0";

    private sealed class Contacto
    {
        public string Id { get; set; } = "";
        public string Nombre { get; set; } = "";
        public string Tipo { get; set; } = "";
        public string Cargo { get; set; } = "";
        public string Area { get; set; } = "";
        public string Grupo { get; set; } = "";
        public string Telefono { get; set; } = "";
        public string Email { get; set; } = "";
        public string Direccion { get; set; } = "";
        public string Web { get; set; } = "";
        public string Horario { get; set; } = "";
        public string Notas { get; set; } = "";
        public string PalabrasClave { get; set; } = "";

        public string TextoBuscable() => Normalizar(string.Join(" ",
            Id, Nombre, Tipo, Cargo, Area, Grupo, Telefono, Email, Direccion, Web, Notas, PalabrasClave));
    }

    private sealed class ArchivoDatos
    {
        public List<Contacto>? Contactos { get; set; }
    }

    private static readonly List<Contacto> Contactos = new();
    private static string _origenDatos = "(sin cargar)";

    private static int Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        CargarDatos();

        bool json = args.Contains("--json");
        var pos = args.Where(a => a != "--json").ToList();
        if (pos.Count == 0)
        {
            return json ? ImprimirJson(Contactos) : Interactivo();
        }

        string cmd = pos[0].ToLowerInvariant();
        string resto = pos.Count > 1 ? string.Join(" ", pos.Skip(1)) : "";

        return cmd switch
        {
            "--help" or "-h" or "help" or "ayuda" => Ayuda(),
            "--listar" or "listar" or "lista" or "todos" => Listar(json),
            "--buscar" or "buscar" or "-b" => BuscarYMostrar(resto, json, "todos"),
            "--area" or "area" or "área" => BuscarYMostrar(resto, json, "area"),
            "--cargo" or "cargo" => BuscarYMostrar(resto, json, "cargo"),
            "--grupo" or "grupo" or "--provincia" or "provincia" => BuscarYMostrar(resto, json, "grupo"),
            "--id" => Listar(porId(resto.Trim()), json),
            "--probar" or "probar" or "--test" => Probar() ? 0 : 1,
            _ => BuscarYMostrar(string.Join(" ", pos), json, "todos"),
        };
    }

    // ------------------------------------------------------------------ carga

    private static void CargarDatos()
    {
        string? ruta = BuscarArchivoDatos();
        try
        {
            string contenido;
            if (ruta is not null)
            {
                contenido = File.ReadAllText(ruta, Encoding.UTF8);
                _origenDatos = Path.GetFullPath(ruta);
            }
            else
            {
                contenido = DatosEmergencia.Json;
                _origenDatos = "datos incrustados de emergencia (DatosEmergencia.cs)";
            }
            var opciones = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var archivo = JsonSerializer.Deserialize<ArchivoDatos>(contenido, opciones);
            if (archivo?.Contactos is not null) Contactos.AddRange(archivo.Contactos);
            Contactos.Sort((a, b) => string.Compare(Normalizar(a.Nombre), Normalizar(b.Nombre), StringComparison.Ordinal));
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Aviso: no se pudieron leer los datos externos ({ex.Message}); se usan los incrustados.");
            try
            {
                var opciones = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var archivo = JsonSerializer.Deserialize<ArchivoDatos>(DatosEmergencia.Json, opciones);
                if (archivo?.Contactos is not null) Contactos.AddRange(archivo.Contactos);
                _origenDatos = "datos incrustados de emergencia";
            }
            catch (Exception ex2)
            {
                Console.Error.WriteLine($"ERROR: tampoco funcionan los datos incrustados: {ex2.Message}");
            }
        }
    }

    private static string? BuscarArchivoDatos()
    {
        var candidatos = new List<string>();
        string? env = Environment.GetEnvironmentVariable("PAGINAS_IKEA_ESPANA_JSON");
        if (!string.IsNullOrWhiteSpace(env)) candidatos.Add(env);

        void Agregar(string baseDir)
        {
            candidatos.Add(Path.Combine(baseDir, "datos", "datos.json"));
            candidatos.Add(Path.Combine(baseDir, "datos.json"));
        }

        Agregar(Directory.GetCurrentDirectory());
        var dir = new DirectoryInfo(Directory.GetCurrentDirectory());
        for (int i = 0; i < 4 && dir is not null; i++)
        {
            Agregar(dir.FullName);
            dir = dir.Parent;
        }
        string exeDir = AppContext.BaseDirectory;
        for (int i = 0; i < 4 && !string.IsNullOrEmpty(exeDir); i++)
        {
            Agregar(exeDir);
            exeDir = Path.GetDirectoryName(exeDir.TrimEnd(Path.DirectorySeparatorChar,
                Path.AltDirectorySeparatorChar)) ?? "";
        }

        var vistos = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (string c in candidatos)
        {
            try
            {
                string abs = Path.GetFullPath(c);
                if (vistos.Add(abs) && File.Exists(abs)) return abs;
            }
            catch { /* ruta inválida: se ignora */ }
        }
        return null;
    }

    // ------------------------------------------------------------------ búsqueda

    private static string Normalizar(string? s)
    {
        if (string.IsNullOrEmpty(s)) return "";
        string nfd = s.Normalize(NormalizationForm.FormD);
        return Regex.Replace(nfd, @"\p{Mn}+", "").ToLowerInvariant().Trim();
    }

    private static List<Contacto> Buscar(string consulta, string campo = "todos")
    {
        string q = Normalizar(consulta);
        var resultado = new List<Contacto>();
        if (q.Length == 0) return resultado;
        string[] tokens = q.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        foreach (var c in Contactos)
        {
            string texto = campo switch
            {
                "area" => Normalizar(c.Area),
                "cargo" => Normalizar($"{c.Cargo} {c.Area} {c.Tipo}"),
                "grupo" => Normalizar(c.Grupo),
                _ => c.TextoBuscable(),
            };
            if (tokens.All(t => texto.Contains(t))) resultado.Add(c);
        }
        return resultado;
    }

    private static List<Contacto> porId(string id) =>
        Contactos.Where(c => string.Equals(c.Id, id, StringComparison.OrdinalIgnoreCase)).ToList();

    private static int BuscarYMostrar(string consulta, bool json, string campo)
    {
        if (string.IsNullOrWhiteSpace(consulta))
        {
            Console.Error.WriteLine("Escribe qué quieres buscar. Ejemplo: --buscar asturias");
            return 2;
        }
        var r = Buscar(consulta, campo);
        if (json) ImprimirJson(r);
        else
        {
            Console.WriteLine($"Búsqueda ({campo}): «{consulta}» — {r.Count} resultado(s)");
            ImprimirLista(r);
        }
        return 0;
    }

    // ------------------------------------------------------------------ salida

    private static int Listar(bool json) => Listar(Contactos, json);

    private static int Listar(List<Contacto> lista, bool json)
    {
        if (json) ImprimirJson(lista);
        else ImprimirLista(lista);
        return 0;
    }

    private static void ImprimirLista(List<Contacto> lista)
    {
        if (lista.Count == 0)
        {
            Console.WriteLine("Sin resultados. Pruebe con --listar o con otra palabra (sin acentos también vale).");
            return;
        }
        for (int i = 0; i < lista.Count; i++)
        {
            var c = lista[i];
            Console.WriteLine("--------------------------------------------------");
            Console.WriteLine($"{i + 1}. {c.Nombre} [{(string.IsNullOrEmpty(c.Tipo) ? "Contacto" : c.Tipo)}]");
            if (!string.IsNullOrWhiteSpace(c.Cargo))
                Console.WriteLine($"   Cargo/área: {c.Cargo}" + (!string.IsNullOrWhiteSpace(c.Area) ? $" — {c.Area}" : ""));
            if (!string.IsNullOrWhiteSpace(c.Grupo)) Console.WriteLine($"   Provincia: {c.Grupo}");
            if (!string.IsNullOrWhiteSpace(c.Telefono)) Console.WriteLine($"   Teléfono: {c.Telefono}");
            if (!string.IsNullOrWhiteSpace(c.Email)) Console.WriteLine($"   Correo: {c.Email}");
            if (!string.IsNullOrWhiteSpace(c.Direccion)) Console.WriteLine($"   Dirección: {c.Direccion}");
            if (!string.IsNullOrWhiteSpace(c.Web)) Console.WriteLine($"   Web: {c.Web}");
            if (!string.IsNullOrWhiteSpace(c.Horario)) Console.WriteLine($"   Horario: {c.Horario}");
            if (!string.IsNullOrWhiteSpace(c.Notas)) Console.WriteLine($"   Notas: {c.Notas}");
        }
        Console.WriteLine("--------------------------------------------------");
        Console.WriteLine($"{lista.Count} contacto(s). Fuente de datos: {_origenDatos}");
    }

    private static int ImprimirJson(List<Contacto> lista)
    {
        var opciones = new JsonSerializerOptions { WriteIndented = true, PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
        Console.WriteLine(JsonSerializer.Serialize(lista, opciones));
        return 0;
    }

    private static int Ayuda()
    {
        Console.WriteLine($"{NombrePrograma}  v{Version}  (Windows / .NET 8)");
        Console.WriteLine("Busca contactos y personas de referencia de los IKEA de España (tiendas, IKEA Shop, espacios de planificación y direcciones de tienda publicadas).");
        Console.WriteLine();
        Console.WriteLine("Uso:");
        Console.WriteLine("  PaginasAmarillasIkeaEspana --listar                  Lista todos los contactos");
        Console.WriteLine("  PaginasAmarillasIkeaEspana --buscar <texto>          Busca por nombre, cargo, área o palabras clave");
        Console.WriteLine("  PaginasAmarillasIkeaEspana --area <texto>            Filtra por comunidad autónoma (ej.: madrid, asturias)");
        Console.WriteLine("  PaginasAmarillasIkeaEspana --cargo <texto>           Filtra por cargo (ej.: directora de tienda)");
        Console.WriteLine("  PaginasAmarillasIkeaEspana --provincia <texto>       Filtra por provincia (ej.: asturias, madrid)");
        Console.WriteLine("  PaginasAmarillasIkeaEspana --id <id>                 Muestra un contacto por su identificador");
        Console.WriteLine("  PaginasAmarillasIkeaEspana --probar                  Ejecuta la autoprueba");
        Console.WriteLine("  PaginasAmarillasIkeaEspana                          Modo interactivo");
        Console.WriteLine("  Añade --json a --listar/--buscar para obtener JSON.");
        Console.WriteLine();
        Console.WriteLine("Sin archivo datos/datos.json se usan los datos incrustados de emergencia.");
        Console.WriteLine("Fuente pública: https://www.ikea.com/es/es/customer-service/contact-us/ (tel. 900 400 922)");
        return 0;
    }

    // ------------------------------------------------------------------ interactivo

    private static int Interactivo()
    {
        Console.WriteLine($"{NombrePrograma}  v{Version}");
        Console.WriteLine("Escriba «buscar <texto>», «listar», «area <texto>», «ayuda» o «salir».");
        string? linea;
        while ((linea = Console.ReadLine()) is not null)
        {
            linea = linea.Trim();
            if (linea.Length == 0) continue;
            string bajo = linea.ToLowerInvariant();
            if (bajo is "salir" or "exit" or "fin") break;
            if (bajo is "ayuda" or "help" or "--help") { Ayuda(); continue; }
            if (bajo is "listar" or "lista" or "todos") { ImprimirLista(Contactos); continue; }
            if (bajo.StartsWith("buscar ")) { ImprimirLista(Buscar(linea[7..])); continue; }
            if (bajo.StartsWith("area ") || bajo.StartsWith("área ")) { ImprimirLista(Buscar(linea[5..], "area")); continue; }
            if (bajo.StartsWith("grupo ")) { ImprimirLista(Buscar(linea[6..], "grupo")); continue; }
            if (bajo.StartsWith("provincia ")) { ImprimirLista(Buscar(linea[10..], "grupo")); continue; }
            if (bajo.StartsWith("cargo ")) { ImprimirLista(Buscar(linea[6..], "cargo")); continue; }
            ImprimirLista(Buscar(linea));
        }
        return 0;
    }

    // ------------------------------------------------------------------ autoprueba

    private static bool Probar()
    {
        var fallos = new List<string>();
        Console.WriteLine($"== Autoprueba: {NombrePrograma} (.NET) ==");
        Console.WriteLine($"Origen de datos: {_origenDatos}");
        Console.WriteLine($"Contactos cargados: {Contactos.Count}");
        if (Contactos.Count < 40) fallos.Add($"se esperaban al menos 40 contactos y hay {Contactos.Count}");

        void Verificar(string descripcion, bool ok)
        {
            Console.WriteLine((ok ? "  OK   " : "  FALLO ") + descripcion);
            if (!ok) fallos.Add(descripcion);
        }

        Verificar("buscar 'asturias' encuentra IKEA Asturias",
            Buscar("asturias").Any(c => c.Id == "ikea-asturias"));
        Verificar("buscar 'alcorcon' (sin acento) encuentra IKEA Alcorcón",
            Buscar("alcorcon").Count >= 1);
        Verificar("buscar 'gemma arranz' encuentra a la persona de referencia Gemma Arranz",
            Buscar("gemma arranz").Any(c => c.Id == "gemma-arranz"));
        Verificar("buscar 'pablo sanz' encuentra a Pablo Sanz (IKEA Asturias)",
            Buscar("pablo sanz").Count >= 1);
        Verificar("buscar 'zaragoza' encuentra tienda y dirección",
            Buscar("zaragoza").Count >= 2);
        Verificar("área 'madrid' filtra por comunidad autónoma",
            Buscar("madrid", "area").Count >= 5);
        Verificar("provincia 'asturias' filtra por provincia",
            Buscar("asturias", "grupo").Count >= 2);
        Verificar("buscar 'espacio de planificacion' encuentra espacios (>=10)",
            Buscar("espacio de planificacion").Count >= 10);
        Verificar("texto inexistente da 0 resultados (sin romper)",
            Buscar("zz-no-existe-999").Count == 0);
        Verificar("teléfono central 900 400 922 presente",
            Contactos.Any(c => c.Telefono.Replace(" ", "").Contains("900400922")));

        if (fallos.Count == 0)
        {
            Console.WriteLine($"RESULTADO: TODAS LAS PRUEBAS SUPERADAS ({Contactos.Count} contactos)");
            return true;
        }
        Console.WriteLine("RESULTADO: FALLOS:");
        foreach (string f in fallos) Console.WriteLine($"  - {f}");
        return false;
    }
}
