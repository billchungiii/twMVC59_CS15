namespace Labeled002
{
    internal class Program
    {
        /// <summary>
        /// 展示在沒有 labeled continue/break 時，使用布林旗標來控制流程的方式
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

            Console.WriteLine("舊時代使用布林旗標來控制流程的方式");

            bool stopInspection = false;

            for (int a = 0; a < warehouse.Length; a++)
            {
                Console.WriteLine($"檢查第 {a + 1} 排");

                for (int b = 0; b < warehouse[a].Length; b++)
                {
                    string status = warehouse[a][b];

                    if (status == "SKIP")
                    {
                        Console.WriteLine("  此排不需檢查，換下一排");
                        break; // 跳出內層迴圈，直接進入外層下一排
                    }

                    if (status == "BLOCKED")
                    {
                        Console.WriteLine($"  第 {b + 1} 格阻塞，終止巡檢");
                        stopInspection = true;
                        break;
                    }

                    Console.WriteLine($"  第 {b + 1} 格正常");
                }

                if (stopInspection)
                {
                    break; // 跳出外層迴圈
                }
            }
        }
    }
}
