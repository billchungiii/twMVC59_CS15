namespace Unsafe003
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var header = new Header();
        }
    }

    class Header
    {
        // 欄位初始設定式不能放 unsafe 區塊，但可使用 unsafe(...) 運算式 
        static readonly int Signature = unsafe (ReadSignature());
        static unsafe int ReadSignature()
        {
            int rawValue = 0x1234; 
            int* pointer = &rawValue; // 宣告與取址可不在 unsafe 區塊內 
            unsafe
            {
                return *pointer; // 實際解參考需要 unsafe 內容 } 
            }
        }
    }
}
