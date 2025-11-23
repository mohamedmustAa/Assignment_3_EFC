namespace AirlineSystem.Models
{
    public class AirlinePhone
    {
        public int Id { get; set; }
        public string Phone { get; set; }

        public int AirlineId { get; set; }
        public virtual Airline Airline { get; set; }
    }
}