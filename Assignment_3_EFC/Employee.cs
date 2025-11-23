namespace AirlineSystem.Models
{
    public class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Position { get; set; }

        public int AirlineId { get; set; }
        public virtual Airline Airline { get; set; }
    }
}