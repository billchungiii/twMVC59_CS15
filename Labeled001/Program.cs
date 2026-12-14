namespace Labeled001
{
    internal class Program
    {
        /// <summary>
        /// 展示 labeled continue/break 的使用方式
        /// </summary>
        /// <param name="args"></param>
        static void Main(string[] args)
        {
            string[][] warehouse =
            [
               ["OK", "OK", "OK"],
                ["OK", "SKIP", "OK"],      // 這一排有略過標記
                ["OK", "OK", "BLOCKED"],   // 發現阻塞，要整個停止
                ["OK", "OK", "OK"],        // 不會被檢查到
            ];

            Console.WriteLine("新時代使用 labeled continue/break 來控制流程的方式");
        aisles: for (int a = 0; a < warehouse.Length; a++)
            {
                Console.WriteLine($"檢查第 {a + 1} 排");

                for (int b = 0; b < warehouse[a].Length; b++)
                {
                    string status = warehouse[a][b];

                    if (status == "SKIP")
                    {
                        Console.WriteLine("  此排不需檢查，換下一排");
                        continue aisles;           // 直接跳到外層的下一輪
                    }

                    if (status == "BLOCKED")
                    {
                        Console.WriteLine($"  第 {b + 1} 格阻塞，終止巡檢");
                        break aisles;              // 一次跳出兩層迴圈
                    }

                    Console.WriteLine($"  第 {b + 1} 格正常");
                }
            }
        }
    }
}
