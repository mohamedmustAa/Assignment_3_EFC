using Assignment_3_EFC;

namespace AirlineSystem.Models
{
    public class Aircraft
    {
        public int Id { get; set; }
        public string Model { get; set; }
        public int Capacity { get; set; }

        public int AirlineId { get; set; }
        public virtual Airline Airline { get; set; }

        public virtual ICollection<Flight> Flights { get; set; } = new List<Flight>();
    }
}