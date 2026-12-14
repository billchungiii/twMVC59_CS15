namespace UnionType006
{
    internal class Program
    {
        /// <summary>
        /// 這個範例展示使用泛型 Union Type 做多型別回傳 (用來和 UnionType005 比較)
        /// </summary>
        /// <param name="args"></param>
        static void Main(string[] args)
        {
            var orders = new List<Order>
            {
                new Order { Id = 1, Status = "Pending", CanBeViewed = true },
                new Order { Id = 2, Status = "Shipped", CanBeViewed = false },
                new Order { Id = 3, Status = "Delivered", CanBeViewed = true }
            };

            for (int i = 1; i <= 5; i++)
            {
                var result = GetOrder(i, orders);
                DisplayResult(result);
            }
        }

        /// <summary>
        /// 顯示 OrderDto 結果
        /// </summary>
        /// <param name="result"></param>
        private static void DisplayResult(Result<OrderDto> result)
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
        public static void DisplayResult(Result<UserDto> result)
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
        /// 比較 UnionType005 範例，這個範例使用泛型來建立共用的 Result<T> union type
        /// </summary>
        /// <param name="orderId"></param>
        /// <param name="orders"></param>
        /// <returns></returns>
        public static Result<OrderDto> GetOrder(int orderId, List<Order> orders)
        {
            var order = orders.FirstOrDefault(o => o.Id == orderId);
            return order switch
            {
                null => new NotFound("Order", orderId.ToString()),
                { CanBeViewed: false } => new ValidationFailed(new List<string> { "Order cannot be viewed by the current user." }),
                _ => new OrderDto(order.Id, order.Status)
            };
        }


        /// <summary>
        /// 比較 UnionType005 範例，這個範例使用泛型來建立共用的 Result<T> union type
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="users"></param>
        /// <returns></returns>
        public static Result<UserDto> GetUser(int userId, List<User> users)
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
    /// 比較 UnionType005 範例，這個範例使用泛型來建立共用的 Result<T> union type
    /// </summary>
    /// <typeparam name="T">結果的類型。</typeparam>
    public union Result<T>(T, NotFound, ValidationFailed);
}
