using System;
using System.Collections.Generic;
using System.Text;

using Microsoft.EntityFrameworkCore;
using Core.Entities;

namespace Infrastructure.Data
{
    // Contexte db de données pour EfCore.
    // Classe représentant la connexion à la db et config des entités.
    public class AppDbContext : DbContext
    {
        // DbSet pour la table "Subscribers".
        // Représente la collection des utilisateurs abonnés.
        public DbSet<Subscriber> Subscribers { get; set; }

        // DbSet pour la table "Subscriptions".
        // Représente la collection des abonnements aux thèmes.
        public DbSet<Subscription> Subscriptions { get; set; }

        // Constructeur qui prend les options de configuration du DbContext.
        // Ces options sont généralement injectées via la configuration dans `Program.cs`.
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // Méthode appelée lors de la création du modèle de base de données.
        // Utilisée pour configurer les relations, les contraintes et les validations.
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Configuration de la relation entre Subscriber et Subscriptions.
            // Un Subscriber peut avoir plusieurs Subscriptions (One-to-Many).
            modelBuilder.Entity<Subscriber>()
                .HasMany(s => s.Subscriptions) // Un Subscriber a plusieurs Subscriptions
                .WithOne(s => s.Subscriber)   // Chaque Subscription appartient à un Subscriber
                .HasForeignKey(s => s.SubscriberId) // Clé étrangère dans Subscription
                .OnDelete(DeleteBehavior.Cascade); // Supprime les Subscriptions si le Subscriber est supprimé

            // Ex 1: Ajouter des index pour optimiser les requêtes
            modelBuilder.Entity<Subscriber>()
                .HasIndex(s => s.Email) // Index unique sur l'email pour éviter les doublons
                .IsUnique();

            // Ex 2 : Validation des thèmes (optio)
            modelBuilder.Entity<Subscription>()
                .Property(s => s.Theme)
                .IsRequired(); // Le thème est obligatoire
        }
    }
}