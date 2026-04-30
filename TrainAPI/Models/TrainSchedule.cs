namespace TrainAPI.Models
{
    public class TrainSchedule
    {
        public int Id { get; set; }
        public required string TrainNo { get; set; }
        public DateTime Date { get; set; }
        public TimeSpan Time { get; set; }
        public required string Gate { get; set; }
        public required string FromLocation { get; set; }
        public required string ToLocation { get; set; }
        public string? Remark { get; set; }
    }
}
