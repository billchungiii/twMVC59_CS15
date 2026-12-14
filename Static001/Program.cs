using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

/// <summary>
///  展示在舊的 .net framework 4.8 中使用 C# 15 的靜態介面方法與屬性
///  LangVersion 要設定為 15 或 latest 
///  </summary> 
namespace Static001
{
    /// <summary>
    /// .net framework 4.8, C# 15 
    /// </summary>
    internal class Program
    {
        static void Main(string[] args)
        {
            double cm = 110;
            Console.WriteLine($"{cm} 公分 = {IMeasure.ToMeters(cm)} 公尺");
        }
    }


   public interface IMeasure
    {
       public static double ToMeters(double cm) => cm / 100;
    }
    
}
