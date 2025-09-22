namespace ClientSystem.Models
{
    public class Client
    {
        public int Id { get; set; }
        public string Salesperson { get; set; }
        public string ClientName { get; set; }
        public string Status { get; set; }
        public DateTime? StartDate { get; set; }   
        public int? DayOfMonth { get; set; }       
        public DateTime? EndDate { get; set; }
        public DateTime CreatedAt { get; set; }

    }
}
