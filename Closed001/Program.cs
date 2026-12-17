using Closed001Library;
using System.Text.RegularExpressions;
using static System.Net.WebRequestMethods;

namespace Closed001
{
    /// <summary>
    /// 展示 closed 關鍵字如何使用
    /// </summary>
    internal class Program
    {
        static void Main(string[] args)
        {
            string description1 = PaymentProcessor.Describe(new Authorized(100m));
            Console.WriteLine(description1); // 輸出: 已授權金額：$100.00
        }
    }


    /// <summary>
    /// 編譯器已知所有直接子類別，因此不需要寫 `_ => throw ...` 預設分支
    /// 註解某一個 case 會發出 CS8509 警告
    /// </summary>
    public static class PaymentProcessor
    {
        public static string Describe(PaymentEvent? paymentEvent) => paymentEvent switch
        {
            Authorized a => $"已授權金額：{a.Amount:C}",
            Captured c => $"已請款，交易編號：{c.TransactionId}",
            Failed f => $"付款失敗：{f.Reason}",
            null => throw new ArgumentNullException(nameof(paymentEvent))
        };
    }


    // 這是不允許的，因為 PaymentEvent 是 closed record class
    // public sealed record class Failed(string Reason) : PaymentEvent;
}
