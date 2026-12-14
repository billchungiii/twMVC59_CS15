using System.Runtime.InteropServices;

namespace Unsafe004
{
    /// <summary>
    /// 這個範例展示如何透過 LibraryImport 呼叫原生 API，並以 safe／unsafe 標註區分可安全使用與需自行管理記憶體的 P/Invoke 方法。  
    /// </summary>
    internal partial class Program
    {
        static void Main(string[] args)
        {
            var threadId = NativeMethods.GetCurrentThreadId();
            Console.WriteLine($" Current Id is {threadId} ");
            UseNativeMemory();
        }

        private static void UseNativeMemory()
        {
            unsafe
            {
                // 【步驟 1：配置】向作業系統借 100 bytes 記憶體
                void* ptr = NativeMethods.malloc(100);
                if (ptr == null) return; // 記憶體不足時會回傳 null

                try
                {
                    // 【步驟 2：轉型與使用】把無型別的 void* 轉成 int*，當作整數陣列來讀寫
                    // 100 bytes 可以放 25 個 int（每個 int 佔 4 bytes）
                    int* intArray = (int*)ptr;
                    intArray[0] = 999;
                    intArray[1] = 888;

                    Console.WriteLine($"第一個整數: {intArray[0]}");
                }
                finally
                {
                    // 【步驟 3：歸還】用完一定要呼叫 free，否則這 100 bytes 會一直被佔用直到程式關閉
                    NativeMethods.free(ptr);
                }
            }
        }     

    }

    partial class NativeMethods
    {
        // safe：此外部函式沒有記憶體風險，可直接呼叫
        [LibraryImport("kernel32.dll")]
        public static safe partial uint GetCurrentThreadId();

        // unsafe：回傳非受控原始記憶體位址（void*），呼叫端必須負責後續檢查 null 與釋放，否則會造成記憶體洩漏
        [LibraryImport("msvcrt.dll")]
        public static unsafe partial void* malloc(nuint size);

        // unsafe：傳入錯誤指標會崩潰，呼叫端須負責
        [LibraryImport("msvcrt.dll")]
        public static unsafe partial void free(void* ptr);
    }



    [StructLayout(LayoutKind.Explicit)]
    struct NumberUnion
    {
        // 重疊欄位須標 safe 或 unsafe 
        [FieldOffset(0)] public safe int IntValue;
        [FieldOffset(0)] public safe float FloatValue;

        // 這個欄位是 unsafe，因為它是指標型別
        [FieldOffset(0)] public unsafe int* IntPointer;
    }
}
