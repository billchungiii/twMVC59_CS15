namespace With001
{
    /// <summary>
    /// 展示 Collection expression arguments 搭配建構式的範例
    /// </summary>
    internal class Program
    {
        static void Main(string[] args)
        {
            // 來自於建構式 List<T>(int capacity) 的範例
            List<string> list1 = [with(100), "CSharp", "csharp", ".NET"];

            // 以前要這樣寫
            //var list1_1 = new List<string>(100) { "CSharp", "csharp", ".NET" };

            DisplayResult(list1);

            List<string> list2 = [with(3), "Java", "java", "JDK"];

            DisplayResult(list2);

            List<string> merged1 = [with(list1.Capacity + list2.Capacity), .. list1, .. list2];

            DisplayResult(merged1);

            // 來自於建構式 HashSet<T>(IEnumerable<T> collection, IEqualityComparer<T>? comparer) 的範例
            HashSet<string> hash = [with(list1.Capacity + list2.Capacity, StringComparer.OrdinalIgnoreCase), .. list1, .. list2];


            Console.WriteLine(string.Join(", ", hash));
        }


        private static void DisplayResult(List<string> source)
        {
            Console.WriteLine($"length = {source.Count}, capacity = {source.Capacity}");
        }
    }
}
