namespace AlgorithmesTemplate;

public class Program
{
    private static TextReader _reader;
    private static TextWriter _writer;

    private static int SomeAlgorithme(int a, int b)
    {
        throw new NotImplementedException("algorithme not implemented");
    }

    public static void Main(string[] args)
    {
        _reader = new StreamReader(Console.OpenStandardInput());
        _writer = new StreamWriter(Console.OpenStandardOutput());

        var numbers = ReadList();

        _writer.WriteLine(SomeAlgorithme(numbers[0], numbers[1]));

        _reader.Close();
        _writer.Close();
    }

    private static List<int> ReadList()
    {
        return _reader.ReadLine()
            .Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries)
            .Select(int.Parse)
            .ToList();
    }
}
