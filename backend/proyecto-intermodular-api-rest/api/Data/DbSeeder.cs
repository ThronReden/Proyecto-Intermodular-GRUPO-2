using api.Models;
using Microsoft.EntityFrameworkCore;

namespace api.Data
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(FeriaContext db)
        {
            if (!await db.Administradores.AnyAsync())
            {
                db.Administradores.Add(new Administrador
                {
                    Usuario = new Usuario
                    {
                        Nombre = "Admin",
                        Email = "admin@feria.local",
                        Contrasena = BCrypt.Net.BCrypt.HashPassword("Admin1234")
                    }
                });
            }

            if (!await db.Jurados.AnyAsync())
            {
                db.Jurados.Add(new Jurado
                {
                    Visitante = new Visitante
                    {
                        Apellidos = "Evaluador",
                        Usuario = new Usuario
                        {
                            Nombre = "Jurado",
                            Email = "jurado@feria.local",
                            Contrasena = BCrypt.Net.BCrypt.HashPassword("Jurado1234")
                        }
                    }
                });
            }

            await db.SaveChangesAsync();
        }
    }
}