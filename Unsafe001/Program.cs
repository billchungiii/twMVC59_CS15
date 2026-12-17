namespace Unsafe001
{
    /// <summary>
    /// 展示 preview 版本的 Memory Safety Rules
    /// 指標傳遞與 fixed 釘選不需 unsafe block，sizeof 也不需要 unsafe block
    /// 觀察 csproj 中的設定，LangVersion 設為 preview，Features 設為 updated-memory-safety-rules
    /// </summary>
    internal class Program
    {
        static void Main(string[] args)
        {
            ProcessArray(new int[] { 1, 2, 3, 4, 5 });
            ProcessArrayWithUnsafe(new int[] { 1, 2, 3, 4, 5 });
            UnsafeCall();

            // preview 版本可以這樣寫，不需要 unsafe block 就可以宣告 stackalloc
            byte* stackBuffer = stackalloc byte[4];
       
        }

        /// <summary>
        /// preview version 可以這樣寫，不需要 unsafe：宣告指標、使用 fixed 釘選變數、取得型別大小
        /// </summary>
        /// <param name="numbers"></param>
        private static void ProcessArray(int[] numbers)
        {
            // 1. 內建型別不需要 unsafe block 就可以使用 sizeof
            int size = sizeof(int);
            Console.WriteLine($"int 的大小: {size} bytes");

            // 2. 自訂型別在 preview 版本也可以使用 sizeof，不需要 unsafe block
            size = sizeof(Point);
            Console.WriteLine($"Point 的大小: {size} bytes");
            fixed (int* ptr = numbers)
            {
                // 可以安全地傳遞指標給其他方法（若該方法本身已做好防護）
                PrintFirstElement(ptr, numbers.Length);
            }
        }

        /// <summary>
        /// 過去我們是這樣寫
        /// </summary>
        /// <param name="numbers"></param>
        private static void ProcessArrayWithUnsafe(int[] numbers)
        {
            
            int size = sizeof(int);
            Console.WriteLine($"int 的大小: {size} bytes");
            unsafe
            {
                // 1. 自訂型別在舊版本需要 unsafe block 才能使用 sizeof
                size = sizeof(Point);
                Console.WriteLine($"Point 的大小: {size} bytes");
                // 2. 過去我們需要 unsafe block 才能使用 fixed 釘選變數
                fixed (int* ptr = numbers)
                {
                    PrintFirstElement(ptr, numbers.Length);
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="ptr"></param>
        /// <param name="length"></param>
        private static void PrintFirstElement(int* ptr, int length)
        {
            if (ptr == null || length <= 0) return;

            // 這裡依然需要 unsafe block：實際透過 *ptr 解參考讀取記憶體
            unsafe
            {
                Console.WriteLine(*ptr);
            }
        }

        /// <summary>
        /// 這是一個兩數相加函式
        /// </summary>
        /// <param name="a"></param>
        /// <param name="b"></param>
        /// <returns></returns>
        private static int Add(int a, int b) => a + b;

        /// <summary>
        /// 函式指標呼叫
        /// </summary>
        private static void UnsafeCall()
        {
            // preview 版本可以這樣寫，不需要 unsafe block 就可以宣告函式指標
            delegate*<int, int, int> funcPtr = &Add;

            // 這裡依然需要 unsafe block：實際透過函式指標呼叫
            unsafe
            {
                int result = funcPtr(10, 20); // 輸出 30
                Console.WriteLine($"函式指標回傳: {result}");
            }

        }

    }

    /// <summary>
    /// 自定義的結構
    /// </summary>
    /// <param name="X"></param>
    /// <param name="Y"></param>
    public record struct Point(int X, int Y);
   
}
