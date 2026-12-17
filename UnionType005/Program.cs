namespace UnionType005
{
    /// <summary>
    /// 這個範例展示使用 Union Type 做多型別回傳 (用來和 UnionType006 採用泛型比較) 
    /// 在這個範例需要建立兩個 union type，分別是 OrderResult 與 UserResult
    /// 這兩個 union type 有兩個共用 case type，分別是 NotFound 與 ValidationFailed
    /// </summary>
    internal class Program
    {
        static void Main(string[] args)
        {
            var orders = new List<Order>
            {
                new() { Id = 1, Status = "Pending", CanBeViewed = true },
                new() { Id = 2, Status = "Shipped", CanBeViewed = false },
                new() { Id = 3, Status = "Delivered", CanBeViewed = true }
            };
            for (int i = 1; i <= 5; i++)
            {
                var result = GetOrder(i, orders);
                DisplayResut(result);
            }
        }

        /// <summary>
        /// 顯示 OrderDto 結果
        /// </summary>
        /// <param name="result"></param>
        private static void DisplayResut(OrderResult result)
        {
            switch (result)
            {
                case OrderDto order:
                    Console.WriteLine($"Order found: Id={order.Id}, Status={order.Status}");
                    break;
                case NotFound notFound:
                    Console.WriteLine($"Order not found: Resource={notFound.Resource}, Id={notFound.Id}");
                    break;
                case ValidationFailed validationFailed:
                    Console.WriteLine($"Validation failed: Errors={string.Join(", ", validationFailed.Errors)}");
                    break;
            }
        }

        /// <summary>
        /// 顯示 UserDto 結果
        /// </summary>
        /// <param name="result"></param>
        private static void DisplayResult(UserResult result)
        {
            switch (result)
            {
                case UserDto user:
                    Console.WriteLine($"User found: Id={user.Id}");
                    break;
                case NotFound notFound:
                    Console.WriteLine($"User not found: Resource={notFound.Resource}, Id={notFound.Id}");
                    break;
                case ValidationFailed validationFailed:
                    Console.WriteLine($"Validation failed: Errors={string.Join(", ", validationFailed.Errors)}");
                    break;
            }
        }

         /// <summary>
         /// Gets an order by its identifier.
         /// </summary>
         /// <param name="orderId">The identifier of the order to get.</param>
         /// <param name="orders">The orders to search.</param>
         /// <returns>The order details when found and viewable; otherwise, a not-found or validation failure result.</returns>
        public static OrderResult GetOrder(int orderId, List<Order> orders)
        {
            var order = orders.FirstOrDefault(o => o.Id == orderId);

            return order switch
            {
                null => new NotFound("Order", orderId.ToString()),
                { CanBeViewed: false } => new ValidationFailed(new List<string> { "Order cannot be viewed by the current user." }),
                _ => new OrderDto(order.Id, order.Status)
            };           
        }

       
        public static UserResult GetUser(int userId, List<User> users)
        {
            var user = users.FirstOrDefault(u => u.Id == userId);
            return user switch
            {
                null => new NotFound("User", userId.ToString()),
                { IsActive: false } => new ValidationFailed(new List<string> { "User is not active." }),
                _ => new UserDto(user.Id)
            };
        }
    }

    public class Order
    {
        public int Id { get; set; }
        public string Status { get; set; } = string.Empty;
        public bool CanBeViewed { get; set; }
    }


    public class User
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public bool IsActive { get; set; }
    }

    /// <summary>
    /// 表示一筆訂單。
    /// </summary>
    /// <param name="Id">訂單的唯一識別碼。</param>
    /// <param name="Status">訂單目前的狀態。</param>
    public record class OrderDto(int Id, string Status);

    /// <summary>
    /// 表示一個使用者    
    /// </summary>
    /// <param name="Id">使用者的唯一識別碼。</param>
    public record UserDto(int Id);

    /// <summary>
    /// 表示未能找到的資源。
    /// </summary>
    /// <param name="Resource">資源的名稱。</param>
    /// <param name="Id">資源的識別碼。</param>
    public record class NotFound(string Resource, string Id);

    /// <summary>
    /// 表示驗證失敗及其相關錯誤訊息。
    /// </summary>
    /// <param name="Errors">驗證錯誤訊息。</param>
    public record class ValidationFailed(IReadOnlyList<string> Errors);

    /// <summary>
    /// 表示 GetOrder 作業的結果，可能是 OrderDto、NotFound 或 ValidationFailed。
    /// </summary>
    public union OrderResult(OrderDto, NotFound, ValidationFailed);

    /// <summary>       
    /// 表示 GetUser 作業的結果，可能是 UserDto、NotFound 或 ValidationFailed。
    /// </summary>
    public union UserResult(UserDto, NotFound, ValidationFailed);

}
