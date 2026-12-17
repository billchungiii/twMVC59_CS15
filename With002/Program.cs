using System.Collections;
using System.Runtime.CompilerServices;
using static With002.TagSetBuilder;

namespace With002
{
    /// <summary>
    /// 展示 Collection expression arguments 搭配 CollectionBuilder 的範例
    /// </summary>
    internal class Program
    {
        static void Main(string[] args)
        {
            TagSet tags = [with(true), "CSharp", "csharp", ".NET"];
        }
    }

    /// <summary>
    /// Tagset 的 Collection Builder
    /// </summary>
    public static class TagSetBuilder
    {
        // 2. 額外參數 bool ignoreCase 必須放在 ReadOnlySpan<string> items 之前
        public static TagSet Create(bool ignoreCase, ReadOnlySpan<string> items)
        {
            var list = new List<string>(items.Length);
            foreach (var item in items)
            {
                list.Add(item);
            }
            return new TagSet(list, ignoreCase);
        }

        /// <summary>
        /// TagSet class 標示使用 TagSetBuilder 建構
        /// </summary>
        [CollectionBuilder(typeof(TagSetBuilder), nameof(TagSetBuilder.Create))]
        public sealed class TagSet : IEnumerable<string>
        {
            private readonly HashSet<string> _tags;

            public bool IgnoreCase { get; }

            internal TagSet(bool ignoreCase, IEnumerable<string> items)
            {
                IgnoreCase = ignoreCase;
                var comparer = ignoreCase ? StringComparer.OrdinalIgnoreCase : StringComparer.Ordinal;
                _tags = new HashSet<string>(items, comparer);
            }

            public IEnumerator<string> GetEnumerator() => _tags.GetEnumerator();
            IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
        }
    }
}
