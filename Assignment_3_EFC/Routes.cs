using Assignment_3_EFC;

namespace AirlineSystem.Models
{
    public class Route
    {
        public int Id { get; set; }
        public string FromCity { get; set; }
        public string ToCity { get; set; }
        public string Classification { get; set; }
        public int DistanceKm { get; set; }

        public virtual ICollection<Flight> Flights { get; set; } = new List<Flight>();
    }
}