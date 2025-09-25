using System.ComponentModel.DataAnnotations;

namespace CustomerSubscriptionApp.Models
{
    public class Subscription
    {

        public int Id { get; set; }

        [Required]
        public string CustomerId { get; set; }

        [Required]
        public string CustomerName { get; set; }

        public string SubscriptionName { get; set; }

        public int SubscriptionCount { get; set; } = 0;


        public DateTime? StartDate { get; set; }


        public DateTime? EndDate { get; set; }


        public bool IsActive { get; set; } = true;
    }
}
