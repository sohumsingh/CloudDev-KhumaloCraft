using System;
using System.Collections.Generic;

namespace cldv_pt2_tryagain.Models
{
    public class Order
    {
        public int Id { get; set; }
        public string UserId { get; set; }  // Reference to the User
        public DateTime OrderDate { get; set; }
        public virtual ICollection<CartItem> Items { get; set; }
        public decimal Total { get; set; }
    }
}
