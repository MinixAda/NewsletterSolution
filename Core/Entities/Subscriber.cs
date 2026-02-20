using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Core.Entities
{

    //Représente un abonné à la newsletter.

    public class Subscriber
    {
        public Guid Id { get; set; } = Guid.NewGuid();  // Id unique auto-généré

        [Required(ErrorMessage = "L'email est obligatoire.")]
        [EmailAddress(ErrorMessage = "Format d'email invalide.")]
        public string Email { get; set; }

        public DateTime SubscriptionDate { get; set; } = DateTime.UtcNow;  // Date d'abonnement

        public List<Subscription> Subscriptions { get; set; } = new();  // Liste des abonnements
    }
}