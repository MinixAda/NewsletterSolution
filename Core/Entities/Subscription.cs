using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;

namespace Core.Entities
{
    public class Subscription
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required(ErrorMessage = "Le thème est obligatoire.")]
        public string Theme { get; set; }

        // Clef étrangère vers Subscriber
        public Guid SubscriberId { get; set; }

        // Propriété de navigation vers Subscriber
        public Subscriber Subscriber { get; set; }
    }
}