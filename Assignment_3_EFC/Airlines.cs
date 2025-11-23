using Assignment_3_EFC;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Transactions;

namespace AirlineSystem.Models
{
    public class Airline
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [StringLength(100)]
        public string ContactPerson { get; set; }

        [StringLength(255)]
        public string Address { get; set; }

        // Navigation Properties
        public virtual ICollection<AirlinePhone> Phones { get; set; } = new List<AirlinePhone>();
        public virtual ICollection<Aircraft> Aircrafts { get; set; } = new List<Aircraft>();
        public virtual ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
        public virtual ICollection<Employee> Employees { get; set; } = new List<Employee>();
    }
}