using System;
using System.Text;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Core.Entities;
using Core.Interfaces;

namespace Core.DTOs
{
  
    // Modèle pour les requêtes d'abonnement
 
    public class SubscriptionRequest
    {
        [Required(ErrorMessage = "Email requis")]
        [EmailAddress(ErrorMessage = "Format email invalide")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Au moins 1 thème requis")]
        [MinLength(1, ErrorMessage = "Sélectionnez au moins 1 thème")]
        public List<string> Themes { get; set; }
    }
}