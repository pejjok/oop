namespace Lab
{
    public class Program
    {
        static List<Movie> movies;
        static int max;

        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("Введіть кількість об'єктів: ");
                if(int.TryParse(Console.ReadLine(), out max) && max > 0)
                {
                    break;
                }
            }
            
            movies = new List<Movie>(max);
            
            while (true)
            {
                Console.Clear();
                Console.WriteLine("1 - Додати об'єкт");
                Console.WriteLine("2 - Переглянути всі об'єкти");
                Console.WriteLine("3 - Знайти об'єкт");
                Console.WriteLine("4 - Продеменструвати поведінку");
                Console.WriteLine("5 - Видалити об'єкт");
                Console.WriteLine("0 - Вийти з програми");
                Console.Write("Оберіть пункт меню: ");

                char input = Console.ReadKey().KeyChar;
                Console.WriteLine();

                switch (input)
                {
                    case '1':
                        addMovie();
                        break;
                    case '2':
                        getAllMovie();
                        break;
                    case '3':
                        searchMovie();
                        break;
                    case '4':
                        callMovieMethods();
                        break;
                    case '5':
                        removeMovie();
                        break;
                    case '0':
                        Console.WriteLine("\nЗавершення роботи програми... До побачення!");
                        return;
                    default:
                        Console.WriteLine("\nНевірний вибір. Натисніть будь-яку клавішу...");
                        Console.ReadKey();
                        break;
                }
            }
        }

        static void addMovie()
        {
            if(movies.Count >= max)
            {
                Console.WriteLine("Максимальна кількість об'єктів. Натисніть будь-яку клавішу...");
                Console.ReadKey();
                return;
            }
            Movie movie = new Movie();
            

            // title
            while (true)
            {
                Console.Clear();
                Console.Write("Введіть назву (1-30 символів): ");
                string? title = Console.ReadLine();
                
                try
                {
                    if (string.IsNullOrWhiteSpace(title))
                    {
                        throw new ArgumentException("Некоректна назва: поле не може бути порожнім.");
                    }
                    if (title.Trim().Length > 30)
                    {
                        throw new ArgumentException("Некоректна назва: перевищено максимальну довжину.");
                    }

                    movie.title = title.Trim();
                    break;
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine(ex.Message +"\nНатисніть будь-яку клавішу для повтору...");
                    Console.ReadKey();                    
                }
                
            }

            // director
            while (true)
            {
                Console.Clear();
                Console.Write("Введіть режисера (1-30 символів): ");
                string? director = Console.ReadLine();
                try {
                    if (string.IsNullOrWhiteSpace(director))
                    {
                        throw new ArgumentException("Некоректне ім'я режисера: поле не може бути порожнім.");
                    }
                    if (director.Trim().Length > 30)
                    {
                        throw new ArgumentException("Некоректне ім'я режисера: перевищено максимальну довжину.");
                    }

                    movie.director = director.Trim();
                    break;
                }
                catch(ArgumentException ex)
                {
                    Console.WriteLine(ex.Message +"\nНатисніть будь-яку клавішу...");
                    Console.ReadKey();    
                }
                
            }

            // actors
            List<string> actors = new List<string>();
            while (true)
            {
                Console.Clear();
                Console.WriteLine("Поточні актори: " + (actors.Count > 0 ? string.Join(", ", actors) : "(немає)"));
                Console.Write("Введіть ім'я актора (максимум 30 символів, або Enter без тексту для завершення): ");
                string? actor = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(actor))
                {
                    break;
                }

                actor = actor.Trim();
                try {
                    if (actor.Length > 30)
                    {
                        throw new ArgumentException("Некоректне ім'я актора: перевищено максимальну довжину.");
                    }
                    if (actors.Contains(actor))
                    {
                        throw new ArgumentException("Некоректне ім'я актора: цей актор уже є у списку.");
                    }

                    actors.Add(actor);
                } 
                catch(ArgumentException ex)
                {
                    Console.WriteLine(ex.Message + "\nНатисніть будь-яку клавішу...");
                    Console.ReadKey();
                }
            }
            movie.actors = actors;

            // genre
            while (true)
            {
                Console.Clear();
                Console.WriteLine("Доступні жанри: COMEDY - 1, DRAMA - 2, ACTION - 3, HORROR - 4");
                Console.Write("Введіть жанр: ");
                string? genreString = Console.ReadLine();
                try
                {
                    if (Enum.TryParse(genreString?.Trim(), true, out Genre genre) && Enum.IsDefined(typeof(Genre), genre))
                    {
                        movie.genre = genre;
                        break;
                    }
                    else
                    {
                        throw new ArgumentException("Невідомий жанр!");
                    }    
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine(ex.Message + "\nНатисніть будь-яку клавішу...");
                    Console.ReadKey();    
                }
                
            }

            // releaseDate
            while (true)
            {
                Console.Clear();
                Console.Write("Введіть дату релізу (дд/мм/рррр, наприклад 25/12/2024): ");
                string? releaseDateString = Console.ReadLine();
                try
                {
                    if (DateTime.TryParseExact(releaseDateString?.Trim(), "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out DateTime releaseDate))
                    {
                        movie.releaseDate = releaseDate;
                        break;
                    }
                    else
                    {
                        throw new ArgumentException("Невірний формат дати!");
                    }    
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine(ex.Message + "\nНатисніть будь-яку клавішу...");
                    Console.ReadKey();
                }
            }

            

            movies.Add(movie);
            Console.WriteLine("Назва: " + movie.title);
            Console.WriteLine("Режисер: " + movie.director);
            Console.WriteLine("Актори: " + string.Join(", ", movie.actors));
            Console.WriteLine("Жанр: " + movie.genre);
            Console.WriteLine("Дата випуску: " + movie.releaseDate.ToShortDateString());
            Console.WriteLine("\nФільм успішно додано! Натисніть будь-яку клавішу...");
            Console.ReadKey();
        }

        static void getAllMovie()
        {
            Console.Clear();
            Console.WriteLine("--- СПИСОК УСІХ ФІЛЬМІВ ---");
            printAll();
            Console.WriteLine("\nНатисніть будь-яку клавішу...");
            Console.ReadKey();
        }

        static void searchMovie()
        {
            Console.Clear();

            if (movies.Count == 0)
            {
                Console.WriteLine("База фільмів порожня.");
                Console.WriteLine("\nНатисніть будь-яку клавішу...");
                Console.ReadKey();
                return;
            }

            Console.WriteLine("1 - Пошук за назвою");
            Console.WriteLine("2 - Пошук за режисером");
            Console.WriteLine("3 - Пошук за актором");
            Console.WriteLine("4 - Пошук за жанром");
            Console.Write("Оберіть критерій: ");
            char choice = Console.ReadKey().KeyChar;
            Console.WriteLine();

            Console.Write("Введіть пошуковий запит: ");
            string? input = Console.ReadLine()?.Trim();

            if (string.IsNullOrWhiteSpace(input))
            {
                Console.WriteLine("Пошуковий запит не може бути порожнім. Натисніть будь-яку клавішу...");
                Console.ReadKey();
                return;
            }

            List<Movie> results = new List<Movie>();

            switch (choice)
            {
                case '1':
                    results = movies.FindAll(m => m.title.Equals(input));
                    break;
                case '2':
                    results = movies.FindAll(m => m.director.Equals(input));
                    break;
                case '3':
                    results = movies.FindAll(m => m.hasActor(input));
                    break;
                case '4':
                    Genre inputGenre;
                    try
                    {
                        if (!Enum.TryParse(input?.Trim(), true, out inputGenre) && !Enum.IsDefined(typeof(Genre), inputGenre))
                        {
                            throw new ArgumentException("Невідомий жанр!");
                        }  
                    }
                    catch (ArgumentException ex)
                    {
                        Console.WriteLine(ex.Message + "\nНатисніть будь-яку клавішу...");
                        Console.ReadKey(); 
                        break;   
                    }
                    results = movies.FindAll(m => m.genre.Equals(inputGenre));
                    break;
                default:
                    Console.WriteLine("Невірний критерій пошуку.");
                    Console.ReadKey();
                    return;
            }

            Console.Clear();
            Console.WriteLine($"--- РЕЗУЛЬТАТИ ПОШУКУ (знайдено: {results.Count}) ---");
            if (results.Count == 0)
            {
                Console.WriteLine("За вашим запитом нічого не знайдено.");
            }
            else
            {
                Console.WriteLine($"|{"id",-5}|{"Назва",-30}|{"Режисер",-30}|{"Актори",-50}|{"Жанр",-10}|{"Дата випуску",-12}|");
                for (int i = 0; i < movies.Count; i++)
                {
                    var currentMovie = movies[i];
                    var actrosString = string.Join(", ", currentMovie.actors);
                    string movieString = $"|{currentMovie.title,-30}|{currentMovie.director,-30}|{actrosString.Substring(0, Math.Min(50, actrosString.Length)),-50}|{currentMovie.genre,-10}|{currentMovie.releaseDate.ToShortDateString(),-12}|";
            
                    Console.WriteLine($"\n|{i + 1,-4}{movieString}");
                }
            }

            Console.WriteLine("\nНатисніть будь-яку клавішу...");
            Console.ReadKey();
        }

        static void callMovieMethods()
        {
            Console.Clear();

            if (movies.Count == 0)
            {
                Console.WriteLine("У списку немає фільмів.");
                Console.WriteLine("\nНатисніть будь-яку клавішу...");
                Console.ReadKey();
                return;
            }

            printAll();
            Console.Write("\nВведіть номер фільму для керування: ");
            if (!int.TryParse(Console.ReadLine(), out int index) || index < 1 || index > movies.Count)
            {
                Console.WriteLine("Невірний номер фільму! Натисніть будь-яку клавішу...");
                Console.ReadKey();
                return;
            }

            Movie selected = movies[index - 1];

            Console.Clear();
            Console.WriteLine("Назва: " + selected.title);
            Console.WriteLine("Режисер: " + selected.director);
            Console.WriteLine("Актори: " + string.Join(", ", selected.actors));
            Console.WriteLine("Жанр: " + selected.genre);
            Console.WriteLine("Дата випуску: " + selected.releaseDate.ToShortDateString());
            Console.WriteLine("----------------------------------------");
            Console.WriteLine("1 - Перевірити, чи вийшов фільм (isReleased)");
            Console.WriteLine("2 - Перевірити наявність актора (hasActor)");
            Console.WriteLine("3 - Додати актора (addActor)");
            Console.WriteLine("4 - Видалити актора (removeActor)");
            Console.Write("Оберіть дію: ");

            char action = Console.ReadKey().KeyChar;
            Console.WriteLine();

            switch (action)
            {
                case '1':
                    bool released = selected.isReleased();
                    Console.WriteLine($"Дата виходу: {selected.releaseDate:dd/MM/yyyy}");
                    Console.WriteLine($"Чи вийшов? : {(released ? "Так, фільм уже вийшов." : "Ні, прем'єра ще попереду.")}");
                    break;

                case '2':
                    Console.Write("Введіть ім'я актора для перевірки: ");
                    string? checkName = Console.ReadLine()?.Trim();
                    if (!string.IsNullOrWhiteSpace(checkName))
                    {
                        bool exists = selected.hasActor(checkName);
                        Console.WriteLine(exists ? $"Так, {checkName} грає у цьому фільмі." : $"Ні, {checkName} відсутній у списку акторів.");
                    }
                    break;

                case '3':
                    Console.Write("Введіть ім'я нового актора: ");
                    string? newActor = Console.ReadLine()?.Trim();
                    if (!string.IsNullOrWhiteSpace(newActor))
                    {
                        bool added = selected.addActor(newActor);
                        Console.WriteLine(added ? $"Актора {newActor} успішно додано." : $"Помилка: {newActor} вже є у списку.");
                    }
                    break;

                case '4':
                    Console.Write("Введіть ім'я актора для видалення: ");
                    string? removeName = Console.ReadLine()?.Trim();
                    if (!string.IsNullOrWhiteSpace(removeName))
                    {
                        bool removed = selected.removeActor(removeName);
                        Console.WriteLine(removed ? $"Актора {removeName} успішно видалено." : $"Помилка: актора {removeName} не знайдено.");
                    }
                    break;

                default:
                    Console.WriteLine("Невірна дія.");
                    break;
            }

            Console.WriteLine("\nНатисніть будь-яку клавішу...");
            Console.ReadKey();
        }

        static void removeMovie()
        {
            Console.Clear();
            Console.WriteLine("--- ВИДАЛЕННЯ ФІЛЬМУ ---");

            if (movies.Count == 0)
            {
                Console.WriteLine("Немає доступних фільмів для видалення.");
                Console.WriteLine("\nНатисніть будь-яку клавішу...");
                Console.ReadKey();
                return;
            }


            printAll();
            Console.WriteLine("1 - Видалити за номером");
            Console.WriteLine("2 - Видалити за назвою");
            Console.WriteLine("");
            string action = Console.ReadLine();
            Console.WriteLine();
            switch (action)
            {
                case "1":
                    Console.Write("\nВведіть номер фільму: ");
                    if (int.TryParse(Console.ReadLine(), out int index) && index >= 1 && index <= movies.Count)
                    {
                        string removedTitle = movies[index - 1].title;
                        movies.RemoveAt(index - 1);
                        Console.WriteLine($"\nФільм \"{removedTitle}\" успішно видалено!");
                    }
                    else
                    {
                        Console.WriteLine("\nНевірний номер фільму!");
                    }
                    break;
                case "2":
                    Console.Write("\nВведіть назву фільму: ");
                    string input = Console.ReadLine();
                    int results = movies.RemoveAll(m => m.title.Equals(input));
                    Console.WriteLine($"\nКількість видалених фільмів : {results}");
                    break;
                    
            }
            
                      
            Console.WriteLine("\nНатисніть будь-яку клавішу...");
            Console.ReadKey();

        }

        static void printAll()
        {
            if (movies.Count == 0)
            {
                Console.WriteLine("У списку немає жодного фільму.");
                return;
            }
            Console.WriteLine($"|{"id",-5}|{"Назва",-30}|{"Режисер",-30}|{"Актори",-50}|{"Жанр",-10}|{"Дата випуску",-12}|");
            for (int i = 0; i < movies.Count; i++)
            {
                var currentMovie = movies[i];
                var actrosString = string.Join(", ", currentMovie.actors);
                string movieString = $"|{currentMovie.title,-30}|{currentMovie.director,-30}|{actrosString.Substring(0, Math.Min(50, actrosString.Length)),-50}|{currentMovie.genre,-10}|{currentMovie.releaseDate.ToShortDateString(),-12}|";
        
                Console.WriteLine($"\n|{i + 1,-4}{movieString}");
            }
                
            
        }
    }
}