using CustomerSubscriptionApp.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CustomerSubscriptionApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SubscriptionController : ControllerBase
    {

        private readonly ApplicationDbContext _context;

        public SubscriptionController(ApplicationDbContext context)
        {
            //Injecting dbcontext through dependency injection

            _context = context;
        }


        //API to get the Subscription based up on filters
        [HttpGet]
        public IActionResult Get(string customerId, string? subscriptionName, DateTime? startDate, DateTime? endDate)
        {
            if (string.IsNullOrEmpty(customerId))
                return BadRequest(new { message = "CustomerId is required." });

            try
            {
                //using LINQ query

                var query = _context.Subscription
                     .Where(s => s.CustomerId == customerId)
                     .ToList();

                if (!string.IsNullOrEmpty(subscriptionName))
                    query = _context.Subscription.Where(s => s.SubscriptionName == subscriptionName).ToList();

                if (startDate.HasValue && endDate.HasValue)
                    query = _context.Subscription.Where(s => s.StartDate >= startDate && s.EndDate <= endDate).ToList();

                var result = query.ToList();

                if (!result.Any())
                    return NotFound(new { message = "No subscriptions found for the given criteria." });

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while retrieving subscriptions.", details = ex.Message });
            }
        }


        //API to create new Subscriptions
        [HttpPost]
        public IActionResult Add(Subscription sub)
        {
            if (sub == null)
                return BadRequest(new { message = "Subscription data is required." });

            try
            {
                _context.Subscription.Add(sub);
                _context.SaveChanges();
                return Ok(sub);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while adding subscription details.", details = ex.Message });
            }
        }


        //API to update the Subscription details
        [HttpPut("{id}")]
        public IActionResult Update(int id, Subscription sub)
        {

            if (id == 0)
                return BadRequest(new { message = "Please select the Customer to be updated." });
            if (sub == null)
                return BadRequest(new { message = "Subscription data is required." });

            try
            {
                var existing = _context.Subscription.Find(id);
                if (existing == null)
                    return NotFound(new { message = $"Subscription with Customer Id {id} not found." });

                existing.CustomerName = sub.CustomerName;
                existing.SubscriptionName = sub.SubscriptionName;
                existing.SubscriptionCount = sub.SubscriptionCount;
                existing.StartDate = sub.StartDate;
                existing.EndDate = sub.EndDate;
                existing.IsActive = sub.IsActive;

                _context.SaveChanges();
                return Ok(existing);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while updating subscription details.", details = ex.Message });
            }
        }

        //API to delete particular customer Subscriptions
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {

            if (id == 0)
                return BadRequest(new { message = "Please select the Customer to be deleted." });
            try
            {

                var sub = _context.Subscription.Find(id);
                if (sub == null)
                    return NotFound(new { message = $"Subscription with Customer Id {id} not found." });

                _context.Subscription.Remove(sub);
                _context.SaveChanges();
                return Ok(new { message = "Subscription deleted successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while deleting subscription.", details = ex.Message });
            }
        }


        //API to increate or decrese the subscription count
        [HttpPatch("count")]
        public IActionResult UpdateCount(string customerId, string subscriptionName, int count)
        {
            if (string.IsNullOrEmpty(customerId) || string.IsNullOrEmpty(subscriptionName))
                return BadRequest(new { message = "CustomerId and SubscriptionName are required." });

            try
            {
                var sub = _context.Subscription
                    .FirstOrDefault(s => s.CustomerId == customerId && s.SubscriptionName == subscriptionName);

                if (sub == null)
                    return NotFound(new { message = $"Subscription for CustomerId '{customerId}' with name '{subscriptionName}' not found." });

                sub.SubscriptionCount += count;
                if (sub.SubscriptionCount < 0)
                    sub.SubscriptionCount = 0;

                _context.SaveChanges();
                return Ok(sub);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while updating subscription count.", details = ex.Message });
            }
        }

    }
}
