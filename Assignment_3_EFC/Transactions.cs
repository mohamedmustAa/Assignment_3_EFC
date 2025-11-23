using System;
using System.ComponentModel.DataAnnotations;

namespace AirlineSystem.Models
{
    public class Transaction
    {
        public int Id { get; set; }

        [DataType(DataType.Currency)]
        public decimal Amount { get; set; }

        public string Description { get; set; }
        public DateTime Date { get; set; }

        public int AirlineId { get; set; }
        public virtual Airline Airline { get; set; }
    }
}