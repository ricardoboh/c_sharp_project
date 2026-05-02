namespace project_web.Models
{
    public class HistoryRecord
    {
        public DateTime ChangeDate { get; set; }
        public string EntityType { get; set; }
        public int EntityId { get; set; }
        public string LogReason { get; set; }
        public int? ChangerId { get; set; }
        public string Details { get; set; }
    }
}
