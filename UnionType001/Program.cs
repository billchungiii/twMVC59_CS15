namespace UnionType001
{
    /// <summary>
    /// 這個範例是過去使用 object class 來處理類似問題
    /// </summary>
    internal class Program
    {
        static void Main(string[] args)
        {
            object r = GetOrder(42);
            Console.WriteLine($"Order type is: {GetOrderType(r)}");
        }

        /// <summary>
        /// 即使漏掉了 CustomerDto, 也不會出現警告
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        private static string GetOrderType(object order) => order switch
        {
            OrderDto => "Order",
            NotFound => "Not Found",
            _ => throw new ArgumentException("Unknown type", nameof(order))
        };
        private static object GetOrder(int value)
        {
            if (value == 42)
            {
                return new OrderDto();
            }
            else if (value == 43)
            {
                return new CustomerDto();
            }
            else
            {
                return new NotFound();
            }
        }
    }

    public record OrderDto;
    public record CustomerDto;
    public record NotFound;
}
