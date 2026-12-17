namespace Unsafe002
{
    internal class Program
    {
        /// <summary>
        /// 展示成員簽章的 unsafe 改變成 「呼叫者義務契約（requires-unsafe）」的範例
        /// </summary>
        /// <param name="args"></param>
        static void Main(string[] args)
        {

        }

        /// <summary>
        /// 展示呼叫的方式
        /// </summary>
        private static void Caller()
        {
            byte* stackBuffer = stackalloc byte[4];

            // WriteSafe 內部已做好安全檢查，Caller 可以像呼叫一般方法一樣直接呼叫，完全不需 unsafe
            WriteSafe(stackBuffer, 4, 0, 0xFF);

            // 如果直接寫 WriteUnsafe(stackBuffer, 0xFF); 會跳出 CS9362 編譯錯誤！
            // 因為 WriteUnsafe 標記了 unsafe 契約，Caller 必須明確包在 unsafe 區塊內才能呼叫：
            unsafe
            {
                WriteUnsafe(stackBuffer, 0xFF);
            }
        }

        // <summary>
        /// 【危險方法】成員上的 unsafe 成為「呼叫者義務契約（requires-unsafe）」
        /// 因為內部沒有做邊界檢查，所以簽章必須加上 unsafe，強迫外部呼叫端自己負責記憶體安全。
        /// </summary>
        private static unsafe void WriteUnsafe(byte* buffer, byte value)
        {
            // 在 updated-memory-safety-rules 下，簽章的 unsafe 只管外部呼叫；
            // 內部實際讀寫記憶體依然必須包在 unsafe 區塊內，否則會報 CS9360
            unsafe
            {
                *buffer = value;
            }
        }

        /// <summary>
        /// 【安全封裝方法】簽章不加 unsafe，代表對外保證安全。
        /// 內部已做好完整的 null 與邊界檢查，並將指標操作隔離在局部 unsafe 區塊內。
        /// safe 在此可加可不加，以後是否改變不清楚
        /// 比對 Unsafe004 強迫一定要加 safe，這裡先不加
        /// </summary>
        private static void WriteSafe(byte* buffer, int length, int index, byte value)
        {
            if (buffer == null || index < 0 || index >= length) return;

            // 風險被完全鎖在這個小區塊內，不會往外傳遞給呼叫者
            unsafe
            {
                buffer[index] = value;
            }
        }

       
    }

    /// <summary>
    /// 這類寫法加上 <Features>$(Features);updated-memory-safety-rules</Features> 反而會編譯失敗
    /// updated-memory-safety-rules 改變了 方法簽章上 unsafe 的意義，
    /// 
    /// </summary>
    class OldUnsafe
    {
        //private static unsafe void WriteUnsafe(byte* buffer, byte value)
        //{
        //    *buffer = value; // 因為方法本身已是 unsafe 上下文，內部可直接寫入
        //}

        //private static unsafe void Caller()
        //{
        //    byte* stackBuffer = stackalloc byte[4];
        //    WriteSafe(stackBuffer, 4, 0, 0xFF);
        //}
    }
}
