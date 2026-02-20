
#### NewsletterAPI/Controllers/SubscriptionsController.cs

End point 1. Abonner un utilisateur à des thèmes
#### Endpoint
POST /api/subscriptions/subscribe

#### Description
Cet endpoint permet d'abonner un utilisateur à une liste de thèmes spécifiques. Si l'utilisateur n'existe pas, il est créé. Si l'utilisateur existe déjà, ses abonnements sont mis à jour.

#### Requête
Corps de la requête (JSON) :
{
    "email": "utilisateur@example.com",
    "themes": ["thème1", "thème2"]
  }
- email (string, requis) : l'email de l'utilisateur.
- themes (liste de strings, requis) : liste des thèmes auxquels l'utilisateur souhaite s'abonner

#### Réponse
Code de réponse : 200 OK

Corps de la réponse :
{
    "message": "Abonnement réussi !"
  }

#### Exemple de requête
curl -X POST "https://localhost:5001/api/subscriptions/subscribe" \
-H "Content-Type: application/json" \
-d '{"email": "test@example.com", "themes": ["Nouveautés", "Récapitulatif du mois", "Fait du jour"]}'

#### Exemple de réponse
{
  "message": "Abonnement réussi !"
}

End point 2. Désabonner un utilisateur

#### Endpoint
DELETE /api/subscriptions/unsubscribe

#### Description
Cet endpoint permet de désabonner un utilisateur en supprimant son compte et tous ses abonnements.

#### Requête
Paramètre de requête :
- email (string, requis) : l'adresse e-mail de l'utilisateur à désabonner.
#### Réponse

Code de réponse : 204 No Content
Aucun corps de réponse n'est retourné.
#### Exemple de requête
curl -X DELETE "https://localhost:5001/api/subscriptions/unsubscribe?email=test@example.com"

