// CartItem.cs
using System.ComponentModel.DataAnnotations.Schema;

namespace cldv_pt2_tryagain.Models
{
    public class CartItem
    {
        public int Id { get; set; }
        public int CraftworkId { get; set; }  // Reference to the Craftwork
        public string UserId { get; set; }   // Reference to the User
        public int Quantity { get; set; }
        public decimal Price { get; set; }

        [ForeignKey("CraftworkId")]
        public virtual Craftwork Craftwork { get; set; }

        [ForeignKey("UserId")]
        public virtual ApplicationUser User { get; set; }
    }
}
