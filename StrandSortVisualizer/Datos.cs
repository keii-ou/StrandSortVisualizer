using System.Globalization;
using System.Reflection;

namespace StrandSortVisualizer;

public enum DataKind
{
    Enteros = 0,
    Decimales = 1,
    Letras = 2,
    Palabras = 3
}

// Cada elemento puede ser número (enteros y decimales) o texto (letras y palabras).
// Height va de 0 a 1 y solo se usa para dibujar la barra en la animación.
public sealed class SortItem
{
    private SortItem(bool isNumeric, double number, string label)
    {
        IsNumeric = isNumeric;
        Number = number;
        Label = label;
    }

    public bool IsNumeric { get; }
    public double Number { get; }
    public string Label { get; }
    public double Height { get; set; } = 1.0;

    public static SortItem FromNumber(double value, string label) => new(true, value, label);
    public static SortItem FromText(string text) => new(false, 0, text);

    public override string ToString() => Label;
}

// Compara dos SortItem de menor a mayor o al revés, según se pida.
public sealed class SortItemComparer : IComparer<SortItem>
{
    private readonly bool _ascending;

    public SortItemComparer(bool ascending)
    {
        _ascending = ascending;
    }

    public int Compare(SortItem? x, SortItem? y)
    {
        if (ReferenceEquals(x, y)) return 0;
        if (x is null) return -1;
        if (y is null) return 1;

        int c = x.IsNumeric
            ? x.Number.CompareTo(y.Number)
            : string.Compare(x.Label, y.Label, StringComparison.OrdinalIgnoreCase);

        return _ascending ? c : -c;
    }
}

// Aquí se generan los datos para la animación y para el benchmark.
public static class DataFactory
{
    // Sin acentos ni eñes para que el orden alfabético salga como se espera.
    private static readonly string[] Words =
    {
        "casa", "perro", "gato", "arbol", "mesa", "silla", "libro", "lapiz", "ventana", "puerta",
        "camino", "ciudad", "monte", "rio", "mar", "playa", "sol", "luna", "estrella", "nube",
        "lluvia", "viento", "fuego", "tierra", "agua", "flor", "fruta", "manzana", "naranja", "platano",
        "uva", "pera", "limon", "queso", "pan", "leche", "cafe", "azucar", "sal", "arroz",
        "frijol", "maiz", "tortilla", "escuela", "maestro", "alumno", "examen", "tarea", "clase", "codigo",
        "teclado", "pantalla", "raton", "memoria", "disco", "red", "datos", "lista", "nodo", "pila",
        "cola", "grafo", "vector", "matriz", "clave", "valor", "puntero", "funcion", "metodo", "objeto",
        "cadena", "entero", "decimal", "bucle", "ciclo", "algoritmo", "orden", "busqueda", "hebra", "fusion",
        "mezcla", "burbuja", "seleccion", "insercion", "rapido", "monton", "caja", "carro", "tren", "avion",
        "barco", "bicicleta", "motor", "rueda", "puente", "torre", "castillo", "jardin", "bosque", "desierto",
        "isla", "volcan", "cueva", "valle", "colina", "lago"
    };

    // Datos al azar (puede haber repetidos) para la animación.
    public static List<SortItem> CreateRandom(DataKind kind, int n, Random rng)
    {
        var list = new List<SortItem>(n);

        switch (kind)
        {
            case DataKind.Enteros:
            {
                int max = n <= 25 ? 99 : 999;
                for (int i = 0; i < n; i++)
                {
                    int v = rng.Next(1, max + 1);
                    list.Add(SortItem.FromNumber(v, v.ToString(CultureInfo.InvariantCulture)));
                }
                break;
            }
            case DataKind.Decimales:
            {
                for (int i = 0; i < n; i++)
                {
                    double v = Math.Round(1 + rng.NextDouble() * 98, 1);
                    list.Add(SortItem.FromNumber(v, v.ToString("0.0", CultureInfo.InvariantCulture)));
                }
                break;
            }
            case DataKind.Letras:
            {
                for (int i = 0; i < n; i++)
                {
                    char c = (char)('A' + rng.Next(26));
                    list.Add(SortItem.FromText(c.ToString()));
                }
                break;
            }
            default: // Palabras
            {
                string[] pool = (string[])Words.Clone();
                Mezclar(pool, rng);
                for (int i = 0; i < n; i++)
                    list.Add(SortItem.FromText(pool[i % pool.Length]));
                break;
            }
        }

        return list;
    }

    // Datos distintos y ya ordenados de menor a mayor. El benchmark los usa para armar el mejor
    // caso, el peor caso y (mezclándolos) el caso promedio. Con letras solo hay 26 valores
    // distintos, por eso n se limita a 26.
    public static List<SortItem> CreateSortedDistinct(DataKind kind, int n)
    {
        if (kind == DataKind.Letras) n = Math.Min(n, 26);

        var list = new List<SortItem>(n);
        for (int i = 0; i < n; i++)
        {
            list.Add(kind switch
            {
                DataKind.Enteros => SortItem.FromNumber(i + 1, (i + 1).ToString(CultureInfo.InvariantCulture)),
                DataKind.Decimales => SortItem.FromNumber((i + 1) * 0.5, ((i + 1) * 0.5).ToString("0.0", CultureInfo.InvariantCulture)),
                DataKind.Letras => SortItem.FromText(((char)('A' + i)).ToString()),
                _ => SortItem.FromText(WordFromIndex(i))
            });
        }
        return list;
    }

    // Palabras de 4 letras en base 26 ("aaaa", "aaab", ...), así el orden alfabético coincide con el índice.
    private static string WordFromIndex(int index)
    {
        char[] chars = new char[4];
        for (int p = 3; p >= 0; p--)
        {
            chars[p] = (char)('a' + index % 26);
            index /= 26;
        }
        return new string(chars);
    }

    // Mezcla el arreglo con Fisher-Yates (así no hace falta ordenar para revolver).
    private static void Mezclar<T>(T[] arreglo, Random rng)
    {
        for (int i = arreglo.Length - 1; i > 0; i--)
        {
            int j = rng.Next(i + 1);
            (arreglo[i], arreglo[j]) = (arreglo[j], arreglo[i]);
        }
    }

    // La altura de cada barra depende de su lugar en el orden ascendente.
    public static void AssignHeights(List<SortItem> items)
    {
        if (items.Count == 0) return;

        // Se ordena con nuestro propio Strand Sort, nada de Sort() del framework.
        var comparer = new SortItemComparer(true);
        List<SortItem> sorted = new StrandSorter<SortItem>(comparer).Sort(items);

        var ranks = new int[sorted.Count];
        int rank = 0;
        for (int i = 1; i < sorted.Count; i++)
        {
            if (comparer.Compare(sorted[i - 1], sorted[i]) != 0) rank++;
            ranks[i] = rank;
        }
        int distinct = rank + 1;

        for (int i = 0; i < sorted.Count; i++)
        {
            sorted[i].Height = distinct == 1 ? 1.0 : 0.15 + 0.85 * ranks[i] / (distinct - 1);
        }
    }
}

internal static class UiHelpers
{
    // Activa el doble búfer del control (Panel, etc.) para que no parpadee al dibujar.
    public static void SetDoubleBuffered(this Control control)
    {
        typeof(Control)
            .GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic)
            ?.SetValue(control, true);
    }
}
