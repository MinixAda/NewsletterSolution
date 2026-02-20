using Core.Entities;
using Core.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using NewsletterAPI.Services;

namespace NewsletterAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SubscriptionsController : ControllerBase
    {
        private readonly ISubscriberRepository _repository;

        public SubscriptionsController(ISubscriberRepository repository)
        {
            _repository = repository;
        }



        // Endpoint 1 --> Abonne un utilisateur à des thèmes

        [HttpPost("subscribe")]
        public async Task<IActionResult> Subscribe([FromBody] SubscriptionRequest request)
        {
            var subscriber = await _repository.GetByEmailAsync(request.Email);
            if (subscriber == null)
            {
                subscriber = new Subscriber { Email = request.Email };
                await _repository.AddOrUpdateAsync(subscriber);
            }

            subscriber.Subscriptions = request.Themes
                .Select(t => new Subscription { Theme = t })
                .ToList();

            await _repository.AddOrUpdateAsync(subscriber);

            return Ok(new { Message = "Abonnement réussi !" });
        }


        // Endpoint 2 --> Désabonne un utilisateur

        [HttpDelete("unsubscribe")]
        public async Task<IActionResult> Unsubscribe([FromQuery] string email)
        {
            await _repository.DeleteAsync(email);
            return NoContent();
        }
    }


    // Dto pour la requête d'abo

    public class SubscriptionRequest
    {
        [Required, EmailAddress]
        public string Email { get; set; }

        [MinLength(1)]
        public List<string> Themes { get; set; }
    }
}