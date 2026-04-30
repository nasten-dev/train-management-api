namespace TrainAPI.Models
{
    public class TrainSchedule
    {
        public int Id { get; set; }
        public string TrainNo { get; set; }
        public DateTime Date { get; set; }
        public TimeSpan Time { get; set; }
        public string Gate { get; set; }
        public string FromLocation { get; set; }
        public string ToLocation { get; set; }
        public string Remark { get; set; }
    }
}
