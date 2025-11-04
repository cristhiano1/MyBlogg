using BlogBackend.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading;

namespace BlogBackend.Data
{
    public static class SeedData
    {
        public static void Initialize(BlogDbContext context)
        {
            // Bucle de reintentos: espera a que SQL Server esté disponible
            const int maxAttempts = 12;
            const int delayMs = 5000;
            int attempt = 0;

            while (true)
            {
                try
                {
                    // Crea la base de datos si no existe
                    context.Database.EnsureCreated();
                    break;
                }
                catch (Exception)
                {
                    attempt++;
                    if (attempt >= maxAttempts)
                        throw;
                    Thread.Sleep(delayMs);
                }
            }

            // Si ya hay publicaciones, no hacer nada
            if (context.Posts.Any())
                return;

            // Añadir publicaciones de ejemplo
            context.Posts.AddRange(
                new Post
                {
                    Title = "Välkommen till MyBlogg",
                    Content = "Detta är ditt första inlägg som skapades automatiskt.",
                    Author = "Admin",
                    CreatedAt = DateTime.Now
                },
                new Post
                {
                    Title = "Exempel #2",
                    Content = "Nu fungerar Docker, ASP.NET och SQL lokalt.",
                    Author = "Systemet",
                    CreatedAt = DateTime.Now.AddMinutes(-45)
                }
            );

            context.SaveChanges();
        }
    }
}
