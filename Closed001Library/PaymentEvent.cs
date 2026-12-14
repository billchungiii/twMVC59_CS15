namespace Closed001Library
{

    /// <summary>
    /// 給 Closed001 參考的函式庫
    /// </summary>
    public closed record class PaymentEvent
    {
        public DateTimeOffset OccurredAt { get; init; } = DateTimeOffset.UtcNow;
    }

    // 葉節點標示 sealed，避免外部組件透過間接繼承擴充狀態
    public sealed record class Authorized(decimal Amount) : PaymentEvent;
    public sealed record class Captured(string TransactionId) : PaymentEvent;
    public sealed record class Failed(string Reason) : PaymentEvent;

    // 新增此項在主程式的 switch 會發出警告，提醒開發者要處理退款事件
    //public sealed record class Refunded(string TransactionId, decimal Amount) : PaymentEvent;
}
