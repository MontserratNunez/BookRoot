using Domain.Entities;
using Domain.Enums;

namespace Persistence.Demo
{
    /// <summary>Datos de ejemplo que se cargan al arrancar el modo demo.</summary>
    public static class DemoSeeder
    {
        public const string Password = "Demo1234!";

        // (clave de obra ficticia, título, autor, año). Sin portadas externas: la UI dibuja una portada con CSS.
        private static readonly (string Key, string Title, string Author, int Year)[] Catalog =
        {
            ("DEMO001W", "El hobbit", "J. R. R. Tolkien", 1937),
            ("DEMO002W", "La comunidad del anillo", "J. R. R. Tolkien", 1954),
            ("DEMO003W", "1984", "George Orwell", 1949),
            ("DEMO004W", "Rebelión en la granja", "George Orwell", 1945),
            ("DEMO005W", "Orgullo y prejuicio", "Jane Austen", 1813),
            ("DEMO006W", "Dune", "Frank Herbert", 1965),
            ("DEMO007W", "Matar a un ruiseñor", "Harper Lee", 1960),
            ("DEMO008W", "El gran Gatsby", "F. Scott Fitzgerald", 1925),
            ("DEMO009W", "Harry Potter y la piedra filosofal", "J. K. Rowling", 1997),
            ("DEMO010W", "Fahrenheit 451", "Ray Bradbury", 1953),
            ("DEMO011W", "Un mundo feliz", "Aldous Huxley", 1932),
            ("DEMO012W", "Cien años de soledad", "Gabriel García Márquez", 1967),
            ("DEMO013W", "El principito", "Antoine de Saint-Exupéry", 1943),
            ("DEMO014W", "Frankenstein", "Mary Shelley", 1818),
            ("DEMO015W", "Drácula", "Bram Stoker", 1897),
            ("DEMO016W", "El guardián entre el centeno", "J. D. Salinger", 1951),
            ("DEMO017W", "El alquimista", "Paulo Coelho", 1988),
            ("DEMO018W", "Jane Eyre", "Charlotte Brontë", 1847),
            ("DEMO019W", "Cumbres borrascosas", "Emily Brontë", 1847),
            ("DEMO020W", "El nombre del viento", "Patrick Rothfuss", 2007),
            ("DEMO021W", "Neuromante", "William Gibson", 1984),
            ("DEMO022W", "Guía del autoestopista galáctico", "Douglas Adams", 1979),
            ("DEMO023W", "Fundación", "Isaac Asimov", 1951),
            ("DEMO024W", "La mano izquierda de la oscuridad", "Ursula K. Le Guin", 1969),
            ("DEMO025W", "Juego de tronos", "George R. R. Martin", 1996),
            ("DEMO026W", "Los juegos del hambre", "Suzanne Collins", 2008),
            ("DEMO027W", "La vida de Pi", "Yann Martel", 2001),
            ("DEMO028W", "La carretera", "Cormac McCarthy", 2006),
            ("DEMO029W", "Sapiens", "Yuval Noah Harari", 2011),
            ("DEMO030W", "El retrato de Dorian Gray", "Oscar Wilde", 1890),
            ("DEMO031W", "El cuento de la criada", "Margaret Atwood", 1985),
            ("DEMO032W", "Tokio blues (Norwegian Wood)", "Haruki Murakami", 1987),
            ("DEMO033W", "La sombra del viento", "Carlos Ruiz Zafón", 2001),
            ("DEMO034W", "Moby Dick", "Herman Melville", 1851),
            ("DEMO035W", "Don Quijote de la Mancha", "Miguel de Cervantes", 1605),
            ("DEMO036W", "Beloved", "Toni Morrison", 1987),
        };

        // (nombre de logro, foto) - los nombres deben coincidir con los hitos de AchievementService
        private static readonly (string Name, int Threshold, string Photo)[] Badges =
        {
            ("Primera Lectura", 1, "/images/badges/badge-01.svg"),
            ("Lector Constante", 5, "/images/badges/badge-05.svg"),
            ("Club de los 10", 10, "/images/badges/badge-10.svg"),
            ("Ratón de Biblioteca", 25, "/images/badges/badge-25.svg"),
            ("Bibliófilo", 50, "/images/badges/badge-50.svg"),
            ("Centenario de Páginas", 100, "/images/badges/badge-100.svg"),
        };

        // (usuario, email, avatar, bio, libros leídos, listas)
        private static readonly (string User, string Email, string Avatar, string Bio, int Read)[] Users =
        {
            ("demo",  "demo@bookroot.test",  "lion.png",       "Cuenta de pruebas de BookRoot. Lectora de todo un poco.", 14),
            ("ana",   "ana@bookroot.test",   "llama.png",      "Fantasía, ciencia ficción y mucho café.", 18),
            ("bruno", "bruno@bookroot.test", "polar-bear.png", "Clásicos y novela histórica.", 10),
            ("carla", "carla@bookroot.test", "penguin.png",    "Leo en el tren, de camino al trabajo.", 12),
            ("diego", "diego@bookroot.test", "moose.png",      "Ensayo, divulgación y algo de novela negra.", 8),
            ("elena", "elena@bookroot.test", "snowy-owl.png",  "Reseñas sinceras, sin spoilers.", 15),
        };

        public static void Populate(DemoStore s)
        {
            var rnd = new Random(42); // determinista: la demo siempre arranca igual
            var now = DateTime.UtcNow;

            // Libros
            foreach (var b in Catalog)
                s.Books.Add(new BookMetadata
                {
                    Id = DemoStore.NewId(), BookWorkKey = b.Key, Title = b.Title, Author = b.Author,
                    Year = b.Year, CoverEditionKey = null, CreatedAt = now.AddDays(-200)
                });

            // Logros
            foreach (var b in Badges)
                s.Achievements.Add(new Achievement
                {
                    Id = DemoStore.NewId(), AchievementName = b.Name, AchievementPhotoUrl = b.Photo, CreatedAt = now.AddDays(-200)
                });

            // Usuarios, lecturas, top 4, listas y logros
            var profiles = new Dictionary<string, Profile>();
            foreach (var u in Users)
            {
                var p = s.AddUser(u.Email, Password, u.User, $"/images/profile-images/{u.Avatar}", u.Bio, now.AddDays(-rnd.Next(60, 180)))!;
                profiles[u.User] = p;
                var stored = s.Profiles.First(x => x.Id == p.Id);

                var order = Catalog.OrderBy(_ => rnd.Next()).ToList();
                var read = order.Take(u.Read).ToList();
                var unread = order.Skip(u.Read).ToList();

                for (int i = 0; i < read.Count; i++)
                {
                    var book = s.Books.First(b => b.BookWorkKey == read[i].Key);
                    // Los 3 más recientes caen en el mes en curso (alimenta "más leídos del mes" y la actividad de amigos).
                    var daysAgo = i < 3 ? rnd.Next(0, Math.Max(1, now.Day)) : rnd.Next(5, 150);
                    s.Interactions.Add(new Interaction
                    {
                        Id = DemoStore.NewId(), UserId = p.Id, BookId = book.Id, Status = InteractionStatus.completed,
                        Rating = rnd.Next(10) == 0 ? null : rnd.Next(3, 6),
                        FinishedAt = now.Date.AddDays(-daysAgo), CreatedAt = now.AddDays(-daysAgo - 3)
                    });
                }

                // Dos lecturas en curso
                foreach (var r in unread.Take(2))
                    s.Interactions.Add(new Interaction
                    {
                        Id = DemoStore.NewId(), UserId = p.Id, BookId = s.Books.First(b => b.BookWorkKey == r.Key).Id,
                        Status = InteractionStatus.reading, CreatedAt = now.AddDays(-rnd.Next(1, 10))
                    });

                // Top 4: los mejor valorados
                stored.TopFourIds = s.Interactions
                    .Where(i => i.UserId == p.Id && i.Status == InteractionStatus.completed)
                    .OrderByDescending(i => i.Rating ?? 0).Take(4)
                    .Select(i => s.Books.First(b => b.Id == i.BookId).BookWorkKey!).ToList();

                // Listas
                s.Lists.Add(NewList(p.Id, "Mis favoritos", "Lo mejor que he leído.", read.Take(5).Select(x => x.Key), now));
                s.Lists.Add(NewList(p.Id, "Pendientes", "Para cuando haya tiempo.", unread.Skip(2).Take(4).Select(x => x.Key), now));
                if (u.User == "demo")
                    s.Lists.Add(NewList(p.Id, "Ciencia ficción", "Otros mundos y otros futuros.",
                        new[] { "DEMO006W", "DEMO010W", "DEMO021W", "DEMO022W", "DEMO023W" }, now));

                // Logros acordes a los libros completados
                var completed = s.Interactions.Count(i => i.UserId == p.Id && i.Status == InteractionStatus.completed);
                foreach (var badge in Badges.Where(b => completed >= b.Threshold))
                    s.UserAchievements.Add(new UserAchievement
                    {
                        ProfileId = p.Id,
                        AchievementId = s.Achievements.First(a => a.AchievementName == badge.Name).Id,
                        Date = now.AddDays(-rnd.Next(1, 60))
                    });
            }

            // Seguimientos (quién sigue a quién)
            void Follow(string a, string b) => s.Follows.Add(new Follow
            { FollowerId = profiles[a].Id, FollowingId = profiles[b].Id, CreatedAt = now.AddDays(-rnd.Next(1, 90)) });

            Follow("demo", "ana"); Follow("demo", "bruno"); Follow("demo", "elena");
            Follow("ana", "demo"); Follow("ana", "elena"); Follow("ana", "carla");
            Follow("bruno", "demo"); Follow("carla", "demo"); Follow("carla", "ana");
            Follow("diego", "ana"); Follow("elena", "demo"); Follow("elena", "ana");
        }

        private static BookList NewList(string profileId, string name, string description, IEnumerable<string> keys, DateTime now) => new()
        {
            Id = DemoStore.NewId(), ProfileId = profileId, ListName = name, ListDescription = description,
            BooksIds = keys.ToList(), CreatedAt = now.AddDays(-20)
        };

        public static string Describe() =>
            "Modo DEMO: datos en memoria, sin Supabase ni verificación de correo. Usuarios (contraseña " + Password + "): " +
            string.Join(", ", Users.Select(u => u.Email));
    }
}
