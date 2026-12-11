using System.Diagnostics;

namespace StrandSortVisualizer;

public sealed record BenchmarkCaseResult(
    string Name,
    string Description,
    double Milliseconds,
    double Comparisons,
    double Moves,
    double Strands,
    bool Verified);

public static class BenchmarkRunner
{
    // Mide Strand Sort en tres escenarios:
    //  - Mejor caso: datos ya ordenados como se pidió (una sola hebra).
    //  - Caso promedio: permutaciones al azar (se promedian las repeticiones).
    //  - Peor caso: datos en el orden contrario al pedido (una hebra por elemento).
    public static List<BenchmarkCaseResult> Run(
        DataKind kind, int n, bool ascending, int repetitions,
        IProgress<int>? progress, CancellationToken ct)
    {
        var comparer = new SortItemComparer(ascending);

        // Datos distintos que ya vienen de menor a mayor.
        List<SortItem> ordered = DataFactory.CreateSortedDistinct(kind, n);
        if (!ascending) ordered.Reverse();                 // así quedan en el orden que se pidió

        var reversed = new List<SortItem>(ordered);
        reversed.Reverse();                                // justo al revés, el peor caso

        WarmUp(kind, comparer);

        var rng = new Random();
        int done = 0;
        void Tick() => progress?.Report(++done);

        var best = Measure("Mejor caso",
            "Ya ordenado (una sola hebra)",
            () => ordered, comparer, repetitions, Tick, ct);

        var average = Measure("Caso promedio",
            $"Aleatorio (promedio de {repetitions})",
            () => Shuffled(ordered, rng), comparer, repetitions, Tick, ct);

        var worst = Measure("Peor caso",
            "Orden inverso (una hebra por elemento)",
            () => reversed, comparer, repetitions, Tick, ct);

        return new List<BenchmarkCaseResult> { best, average, worst };
    }

    private static BenchmarkCaseResult Measure(
        string name, string description, Func<List<SortItem>> data,
        IComparer<SortItem> comparer, int repetitions, Action tick, CancellationToken ct)
    {
        double totalMs = 0, comparisons = 0, moves = 0, strands = 0;
        bool verified = true;

        for (int r = 0; r < repetitions; r++)
        {
            ct.ThrowIfCancellationRequested();

            List<SortItem> input = data();
            var sorter = new StrandSorter<SortItem>(comparer);

            long t0 = Stopwatch.GetTimestamp();
            List<SortItem> output = sorter.Sort(input);
            double ms = Stopwatch.GetElapsedTime(t0).TotalMilliseconds;

            totalMs += ms;
            comparisons += sorter.Comparisons;
            moves += sorter.Moves;
            strands += sorter.Strands;
            verified &= output.Count == input.Count && IsSorted(output, comparer);

            tick();
        }

        return new BenchmarkCaseResult(
            name, description,
            totalMs / repetitions,
            comparisons / repetitions,
            moves / repetitions,
            strands / repetitions,
            verified);
    }

    private static bool IsSorted(List<SortItem> list, IComparer<SortItem> comparer)
    {
        for (int i = 1; i < list.Count; i++)
        {
            if (comparer.Compare(list[i - 1], list[i]) > 0) return false;
        }
        return true;
    }

    private static List<SortItem> Shuffled(List<SortItem> source, Random rng)
    {
        var copy = new List<SortItem>(source);
        for (int i = copy.Count - 1; i > 0; i--)
        {
            int j = rng.Next(i + 1);
            (copy[i], copy[j]) = (copy[j], copy[i]);
        }
        return copy;
    }

    // Corre el algoritmo unas veces con pocos datos para que el JIT no altere las mediciones.
    private static void WarmUp(DataKind kind, IComparer<SortItem> comparer)
    {
        var data = DataFactory.CreateRandom(kind, 300, new Random(7));
        var sorter = new StrandSorter<SortItem>(comparer);
        for (int i = 0; i < 3; i++) sorter.Sort(data);
    }
}
