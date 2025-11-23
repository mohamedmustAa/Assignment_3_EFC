namespace AirlineSystem.Models
{
    public class Flight
    {
        public int Id { get; set; }
        public decimal DurationHours { get; set; }
        public decimal Price { get; set; }

        public int RouteId { get; set; }
        public virtual Route Route { get; set; }

        public int AircraftId { get; set; }
        public virtual Aircraft Aircraft { get; set; }
    }
}