namespace Indexer001
{
    /// <summary>
    /// 展示 Idexer extension member 的功能
    /// </summary>
    internal class Program
    {
        static void Main(string[] args)
        {
            var numbers = Enumerable.Range(100, 10);
            Console.WriteLine(numbers[1]); // 101
            Console.WriteLine(numbers[5]); // 105
           // Console.WriteLine(numbers[10]); 
           // exception: System.ArgumentOutOfRangeException: Index was out of range. Must be non-negative and less than the size of the collection. (Parameter 'index')

        }
    }


    public static class SequenceIndexer
    {
        extension<T>(IEnumerable<T> sequence)
        {
            public T this[int index] => sequence.ElementAt(index);
        }
    }
}
