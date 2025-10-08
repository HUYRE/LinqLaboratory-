using System;
using System.Collections.Generic;

namespace LinqLaboratory.Models
{
    public partial class Client
    {
        public int ClientId { get; set; }
        public string ClientName { get; set; } = null!;
        public string? Email { get; set; }
        public string? Phone { get; set; }

        public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
    }
}