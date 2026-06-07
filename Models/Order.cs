namespace EcommerceWebsite.Models
{
    public class Order
    {
        public int Id { get; set; }

        public string CustomerName { get; set; }

        public string Email { get; set; }

        public string Address { get; set; }

        public decimal TotalAmount { get; set; }
        public string UserEmail { get; set; }
       
    }
}