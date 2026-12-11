using System.Runtime.InteropServices;

namespace StrandSortVisualizer;

public enum StrandPhase
{
    Inicio,
    ExtrayendoHebra,
    HebraCompleta,
    Fusionando,
    Terminado
}

// Foto del algoritmo en un momento dado; el formulario la lee para dibujar la animación.
public sealed class StrandState<T>
{
    public StrandState(LinkedList<T> input)
    {
        Input = input;
    }

    // Lista de entrada: los elementos que todavía no entran a ninguna hebra.
    public LinkedList<T> Input { get; }

    // Nodo de la entrada que se está comparando ahora mismo.
    public LinkedListNode<T>? Current { get; set; }

    // Hebra (subsecuencia ordenada) que se está armando o fusionando.
    public List<T> Strand { get; } = new();

    // En la fusión: primer elemento de la hebra que falta por fusionar.
    public int StrandIndex { get; set; }

    // Lista resultado ya ordenada; mientras se fusiona es el resultado "viejo".
    public List<T> Result { get; set; } = new();

    // En la fusión: primer elemento del resultado viejo que falta por fusionar.
    public int ResultIndex { get; set; }

    // En la fusión: lo que ya quedó colocado en la nueva lista.
    public List<T> Merged { get; set; } = new();

    public StrandPhase Phase { get; set; } = StrandPhase.Inicio;
    public int StrandNumber { get; set; }
    public string Message { get; set; } = "";
}

// Strand Sort genérico. La idea es:
//  1) Sacar una "hebra" de la entrada: se toma el primer elemento y, al recorrer el resto,
//     se van agarrando los que no rompen el orden respecto al último de la hebra.
//  2) Fusionar esa hebra con la lista resultado.
//  3) Repetir hasta que la entrada se quede vacía.
// Mejor caso O(n) (ya ordenado, una sola hebra); promedio y peor caso O(n²)
// (orden inverso, una hebra por cada elemento).
public sealed class StrandSorter<T>
{
    private readonly IComparer<T> _comparer;
    private readonly Func<T, string> _label;

    public StrandSorter(IComparer<T> comparer, Func<T, string>? label = null)
    {
        _comparer = comparer;
        _label = label ?? (x => x?.ToString() ?? "");
    }

    public long Comparisons { get; private set; }
    public long Moves { get; private set; }
    public int Strands { get; private set; }

    private void Reset()
    {
        Comparisons = 0;
        Moves = 0;
        Strands = 0;
    }

    private int Compare(T a, T b)
    {
        Comparisons++;
        return _comparer.Compare(a, b);
    }

    // Versión rápida, la que usa el benchmark.
    public List<T> Sort(IEnumerable<T> source)
    {
        Reset();

        var input = new LinkedList<T>(source);
        int n = input.Count;

        var result = new List<T>(n);
        var buffer = new List<T>(n);
        var strand = new List<T>();

        while (input.Count > 0)
        {
            strand.Clear();
            Strands++;
            ExtractStrand(input, strand);

            MergeInto(result, strand, buffer);
            (result, buffer) = (buffer, result);
        }

        return result;
    }

    private void ExtractStrand(LinkedList<T> input, List<T> strand)
    {
        var first = input.First!;
        var node = first.Next;
        strand.Add(first.Value);
        input.RemoveFirst();
        Moves++;

        while (node != null)
        {
            var next = node.Next;
            if (Compare(node.Value, strand[^1]) >= 0)
            {
                strand.Add(node.Value);
                input.Remove(node);
                Moves++;
            }
            node = next;
        }
    }

    private void MergeInto(List<T> a, List<T> b, List<T> dest)
    {
        dest.Clear();
        int i = 0, j = 0;

        while (i < a.Count && j < b.Count)
        {
            if (Compare(a[i], b[j]) <= 0) dest.Add(a[i++]);
            else dest.Add(b[j++]);
            Moves++;
        }

        if (i < a.Count)
        {
            ReadOnlySpan<T> tail = CollectionsMarshal.AsSpan(a)[i..];
            dest.AddRange(tail);
            Moves += tail.Length;
        }

        if (j < b.Count)
        {
            ReadOnlySpan<T> tail = CollectionsMarshal.AsSpan(b)[j..];
            dest.AddRange(tail);
            Moves += tail.Length;
        }
    }

    // Versión paso a paso, la que usa la animación. Cada yield return es un momento que el formulario dibuja.
    public IEnumerable<StrandState<T>> SortSteps(IEnumerable<T> source)
    {
        Reset();

        var st = new StrandState<T>(new LinkedList<T>(source))
        {
            Phase = StrandPhase.Inicio,
            Message = "Datos listos. Todos los elementos están en la lista de entrada."
        };
        yield return st;

        while (st.Input.Count > 0)
        {
            Strands++;
            st.StrandNumber = Strands;
            st.Strand.Clear();
            st.StrandIndex = 0;
            st.ResultIndex = 0;
            st.Merged = new List<T>();
            st.Phase = StrandPhase.ExtrayendoHebra;

            // 1) El primer elemento de la entrada abre la hebra.
            var first = st.Input.First!;
            var node = first.Next;
            st.Current = first;
            st.Message = $"Hebra {st.StrandNumber}: el primer elemento de la entrada ({_label(first.Value)}) inicia la hebra.";
            yield return st;

            st.Strand.Add(first.Value);
            st.Input.RemoveFirst();
            Moves++;
            st.Current = null;

            // 2) Se recorre lo que queda de la entrada.
            while (node != null)
            {
                var next = node.Next;
                T last = st.Strand[^1];
                st.Current = node;

                bool takes = Compare(node.Value, last) >= 0;
                st.Message = takes
                    ? $"{_label(node.Value)} respeta el orden respecto a {_label(last)}: pasa a la hebra."
                    : $"{_label(node.Value)} rompe el orden respecto a {_label(last)}: se queda en la entrada.";
                yield return st;

                if (takes)
                {
                    st.Strand.Add(node.Value);
                    st.Input.Remove(node);
                    Moves++;
                }
                node = next;
            }

            st.Current = null;
            st.Phase = StrandPhase.HebraCompleta;
            st.Message = $"Hebra {st.StrandNumber} completa ({st.Strand.Count} elemento(s)). Ahora se fusiona con la lista resultado.";
            yield return st;

            // 3) Se fusiona la hebra con el resultado.
            st.Phase = StrandPhase.Fusionando;
            List<T> oldResult = st.Result;
            st.Merged = new List<T>();
            st.ResultIndex = 0;
            st.StrandIndex = 0;

            while (st.ResultIndex < oldResult.Count && st.StrandIndex < st.Strand.Count)
            {
                T a = oldResult[st.ResultIndex];
                T b = st.Strand[st.StrandIndex];
                bool takeA = Compare(a, b) <= 0;

                st.Message = $"Fusión: se comparan {_label(a)} (resultado) y {_label(b)} (hebra); pasa {_label(takeA ? a : b)}.";
                yield return st;

                if (takeA)
                {
                    st.Merged.Add(a);
                    st.ResultIndex++;
                }
                else
                {
                    st.Merged.Add(b);
                    st.StrandIndex++;
                }
                Moves++;
            }

            if (st.ResultIndex < oldResult.Count || st.StrandIndex < st.Strand.Count)
            {
                st.Message = oldResult.Count == 0
                    ? "El resultado está vacío: la hebra pasa completa al resultado."
                    : "Fusión: una de las listas se agotó; el resto de la otra se copia sin comparar.";
                yield return st;

                while (st.ResultIndex < oldResult.Count)
                {
                    st.Merged.Add(oldResult[st.ResultIndex++]);
                    Moves++;
                }
                while (st.StrandIndex < st.Strand.Count)
                {
                    st.Merged.Add(st.Strand[st.StrandIndex++]);
                    Moves++;
                }
            }

            st.Result = st.Merged;
            st.Merged = new List<T>();
            st.Strand.Clear();
            st.StrandIndex = 0;
            st.ResultIndex = 0;
            st.Message = $"Fusión completa. El resultado tiene {st.Result.Count} elemento(s).";
            yield return st;
        }

        st.Phase = StrandPhase.Terminado;
        st.Current = null;
        st.Message = "La entrada quedó vacía: la lista resultado está ordenada.";
        yield return st;
    }
}
