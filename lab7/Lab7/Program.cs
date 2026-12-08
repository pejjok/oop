using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Unicode;

namespace Lab
{
    public class Program
    {
        static List<Movie> movies = new List<Movie>();

        static void Main(string[] args)
        {
            
            while (true)
            {
                Console.Clear();
                Console.WriteLine("1 - Додати об'єкт");
                Console.WriteLine("2 - Переглянути всі об'єкти");
                Console.WriteLine("3 - Знайти об'єкт");
                Console.WriteLine("4 - Продеменструвати поведінку");
                Console.WriteLine("5 - Видалити об'єкт");
                Console.WriteLine("6 - Продемонструвати static-методи");
                Console.WriteLine("7 - Зберегти колекцію об'єктів у файлі");
                Console.WriteLine("8 - Зчитати колекцію об'єктів з файлу");
                Console.WriteLine("9 - Очистити колекцію об'єктів");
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
                    case '6':
                        callStaticMethods();
                        break;
                    case '7':
                        saveCollection();
                        break;
                    case '8':
                        loadCollection();
                        break;
                    case '9':
                        clearCollection();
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
            Console.Clear();
            Console.WriteLine("1 - Ввести дані вручну (через сеттери)");
            Console.WriteLine("2 - Згенерувати випадкові дані (через випадковий конструктор)");
            Console.WriteLine("3 - Ввести рядок з характеристиками (TryParse)");
            Console.Write("Оберіть спосіб додавання: ");
            char addChoice = Console.ReadKey().KeyChar;
            Console.WriteLine();

            Movie movie;
            string constructorInfo;

            if (addChoice == '1')
            {
                movie = new Movie();
                constructorInfo = "Спрацював конструктор без параметрів: Movie() (заповнення через сеттери з валідацією)";

                // title
                while (true)
                {
                    Console.Clear();
                    Console.Write("Введіть назву (1-30 символів): ");
                    string? title = Console.ReadLine();
                    
                    try
                    {
                        movie.Title = title;
                        break;
                    }
                    catch (ArgumentException ex)
                    {
                        Console.WriteLine(ex.Message +"\nНатисніть будь-яку клавішу...");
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
                        movie.Director = director;
                        break;
                    }
                    catch(ArgumentException ex)
                    {
                        Console.WriteLine(ex.Message +"\nНатисніть будь-яку клавішу...");
                        Console.ReadKey();    
                    }
                    
                }

                // actors
                while (true)
                {
                    Console.Clear();
                    Console.WriteLine("Поточні актори: " + (movie.Actors.Count > 0 ? string.Join(", ", movie.Actors) : "(немає)"));
                    Console.Write("Введіть ім'я актора (максимум 30 символів, або Enter без тексту для завершення): ");
                    string? actor = Console.ReadLine();

                    if (string.IsNullOrWhiteSpace(actor))
                    {
                        break;
                    }

                    try {
                        movie.addActor(actor);
                    } 
                    catch(ArgumentException ex)
                    {
                        Console.WriteLine(ex.Message + "\nНатисніть будь-яку клавішу...");
                        Console.ReadKey();
                    }
                }

                // genre
                while (true)
                {
                    Console.Clear();
                    Console.WriteLine("Доступні жанри: COMEDY - 1, DRAMA - 2, ACTION - 3, HORROR - 4");
                    Console.Write("Введіть жанр: ");
                    string? genreString = Console.ReadLine();
                    try
                    {
                        if (Enum.TryParse(genreString?.Trim(), true, out Genre genre))
                        {
                            movie.Genre = genre;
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
                            movie.ReleaseDate = releaseDate;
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

                // rating
                while (true)
                {
                    Console.Clear();
                    Console.Write("Введіть рейтинг (0-10): ");
                    string? ratingString = Console.ReadLine();
                    try
                    {
                        if (double.TryParse(ratingString?.Trim(), out double rating))
                        {
                            movie.Rating = rating;
                            break;
                        }
                        else
                        {
                            throw new ArgumentException("Невірний формат рейтингу!");
                        }
                    }
                    catch (ArgumentException ex)
                    {
                        Console.WriteLine(ex.Message + "\nНатисніть будь-яку клавішу...");
                        Console.ReadKey();
                    }
                }

                // minutes
                while (true)
                {
                    Console.Clear();
                    Console.Write("Введіть тривалість (у хвилинах): ");
                    string? minutesString = Console.ReadLine();
                    try
                    {
                        if (int.TryParse(minutesString?.Trim(), out int minutes))
                        {
                            movie.Minutes = minutes;
                            break;
                        }
                        else
                        {
                            throw new ArgumentException("Невірний формат тривалості!");
                        }
                    }
                    catch (ArgumentException ex)
                    {
                        Console.WriteLine(ex.Message + "\nНатисніть будь-яку клавішу...");
                        Console.ReadKey();
                    }
                }
            }
            else if (addChoice == '2')
            {
                movie = CreateRandomMovie(out constructorInfo);
            }
            else if (addChoice == '3')
            {
                Console.Clear();
                Console.WriteLine("Формат рядка: Назва,Режисер,[Актор1, Актор2],Жанр,дд/мм/рррр,Рейтинг,Хвилини");
                Console.WriteLine("Наприклад: Інтерстеллар,Крістофер Нолан,[Меттью МакКонахі, Енн Гетевей],DRAMA,07/11/2014,8.7,169");
                Console.Write("Введіть рядок: ");
                string? line = Console.ReadLine();

                if (!Movie.TryParse(line ?? string.Empty, out movie))
                {
                    Console.WriteLine("Помилка: не вдалося розпізнати рядок (TryParse повернув false). Натисніть будь-яку клавішу...");
                    Console.ReadKey();
                    return;
                }

                constructorInfo = "Спрацював static-метод Movie.TryParse(string s, out Movie obj)";
            }
            else
            {
                Console.WriteLine("Невірний вибір! Натисніть будь-яку клавішу...");
                Console.ReadKey();
                return;
            }

            AddMovie(movie);
            Console.WriteLine("\n" + constructorInfo);
            Console.WriteLine("Назва: " + movie.Title);
            Console.WriteLine("Режисер: " + movie.Director);
            Console.WriteLine("Актори: " + string.Join(", ", movie.Actors));
            Console.WriteLine("Жанр: " + movie.Genre);
            Console.WriteLine("Дата випуску: " + movie.ReleaseDate.ToShortDateString());
            Console.WriteLine("Рейтинг: " + movie.Rating);
            Console.WriteLine($"Тривалість: {movie.Minutes} ({Movie.TimeToString(movie.Minutes)})");
            Console.WriteLine("\nФільм успішно додано! Натисніть будь-яку клавішу...");
            Console.ReadKey();
        }

        static void getAllMovie()
        {
            Console.Clear();
            Console.WriteLine("--- СПИСОК УСІХ ФІЛЬМІВ ---");
            Console.WriteLine($"Кількість створених об'єктів Movie: {Movie.Counter}");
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
                    results = SearchByTitle(input);
                    break;
                case '2':
                    results = SearchByDirector(input);
                    break;
                case '3':
                    results = SearchByActor(input);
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
                        return;   
                    }
                    results = SearchByGenre(inputGenre);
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
                Console.WriteLine($"|{"id",-3}|{"Назва",-20}|{"Режисер",-18}|{"Актори",-25}|{"Жанр",-7}|{"Дата",-10}|{"Рейт.",-5}|{"Трив.",-10}|");
                Console.WriteLine(new string('-', 107));
                for (int i = 0; i < results.Count; i++)
                {
                    Console.WriteLine($"|{i + 1,-3}{results[i].TableString}");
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
            Console.WriteLine("Назва: " + selected.Title);
            Console.WriteLine("Режисер: " + selected.Director);
            Console.WriteLine("Актори: " + string.Join(", ", selected.Actors));
            Console.WriteLine("Жанр: " + selected.Genre);
            Console.WriteLine("Дата випуску: " + selected.ReleaseDate.ToShortDateString());
            Console.WriteLine("Рейтинг: " + selected.Rating);
            Console.WriteLine("----------------------------------------");
            Console.WriteLine("1 - Перевірити, чи вийшов фільм (isReleased)");
            Console.WriteLine("2 - Перевірити наявність актора (hasActor)");
            Console.WriteLine("3 - Додати актора (addActor)");
            Console.WriteLine("4 - Видалити актора (removeActor)");
            Console.WriteLine("5 - Перевірити, чи є жанр трендовим (isTrending)");
            Console.WriteLine("6 - Вивести рядок характеристик (ToString)");
            Console.Write("Оберіть дію: ");

            char action = Console.ReadKey().KeyChar;
            Console.WriteLine();

            switch (action)
            {
                case '1':
                    bool released = selected.isReleased();
                    Console.WriteLine($"Дата виходу: {selected.ReleaseDate:dd/MM/yyyy}");
                    Console.WriteLine($"Чи вийшов на сьогодні (isReleased()): {(released ? "Так, фільм уже вийшов." : "Ні, прем'єра ще попереду.")}");

                    Console.Write("\nВведіть дату для перевірки (дд/мм/рррр, наприклад 01/01/2025): ");
                    string? checkDateStr = Console.ReadLine();
                    if (DateTime.TryParseExact(checkDateStr?.Trim(), "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out DateTime checkDate))
                    {
                        bool releasedAtDate = selected.isReleased(checkDate);
                        Console.WriteLine($"Чи вийшов на {checkDate:dd/MM/yyyy} (isReleased(DateTime)): {(releasedAtDate ? "Так, на цю дату фільм уже вийшов." : "Ні, на цю дату фільм ще не вийшов.")}");
                    }
                    else
                    {
                        Console.WriteLine("Невірний формат дати!");
                    }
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
                    
                    try
                    {
                        selected.addActor(newActor);
                    }
                    catch(ArgumentException ex)
                    {
                        Console.WriteLine(ex.Message);
                        break;
                    }
                    Console.WriteLine($"Актора {newActor} успішно додано.");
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

                case '5':
                    bool trending = selected.isTrending();
                    Console.WriteLine($"Жанр фільму: {selected.Genre}, Поточний трендовий жанр: {Movie.TrendingGenre}");
                    Console.WriteLine(trending ? "Так, жанр цього фільму зараз трендовий!" : "Ні, жанр цього фільму не є трендовим.");
                    break;

                case '6':
                    Console.WriteLine("ToString(): " + selected.ToString());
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
            string action = Console.ReadLine();
            Console.WriteLine();
            switch (action)
            {
                case "1":
                    Console.Write("\nВведіть номер фільму: ");
                    if (int.TryParse(Console.ReadLine(), out int index) && index >= 1 && index <= movies.Count)
                    {
                        string removedTitle = movies[index - 1].Title;
                        RemoveMovieAt(index - 1);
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
                    int results = RemoveMoviesByTitle(input);
                    Console.WriteLine($"\nКількість видалених фільмів : {results}");
                    break;
                    
            }
            
                      
            Console.WriteLine("\nНатисніть будь-яку клавішу...");
            Console.ReadKey();

        }

        static void callStaticMethods()
        {
            Console.Clear();
            Console.WriteLine("--- ДЕМОНСТРАЦІЯ STATIC-МЕТОДІВ ТА ВЛАСТИВОСТЕЙ КЛАСУ Movie ---\n");
            Console.WriteLine($"Поточний трендовий жанр: {Movie.TrendingGenre}");
            Console.WriteLine("1 - Використати TimeToString (перетворити хвилини у години:хвилини)");
            Console.WriteLine("2 - Змінити трендовий жанр (Movie.TrendingGenre)");
            Console.Write("Оберіть дію: ");

            char choice = Console.ReadKey().KeyChar;
            Console.WriteLine();

            switch (choice)
            {
                case '1':
                    Console.Write("Введіть кількість хвилин: ");
                    if (int.TryParse(Console.ReadLine()?.Trim(), out int minutes) && minutes >= 0)
                    {
                        Console.WriteLine($"Movie.TimeToString({minutes}) -> {Movie.TimeToString(minutes)}");
                    }
                    else
                    {
                        Console.WriteLine("Невірний формат кількості хвилин!");
                    }
                    break;

                case '2':
                    Console.WriteLine("Доступні жанри: COMEDY - 1, DRAMA - 2, ACTION - 3, HORROR - 4");
                    Console.Write("Введіть новий трендовий жанр: ");
                    string? genreInput = Console.ReadLine()?.Trim();
                    try
                    {
                        if (Enum.TryParse(genreInput, true, out Genre newGenre))
                        {
                            Movie.TrendingGenre = newGenre;
                            Console.WriteLine($"Трендовий жанр змінено на: {Movie.TrendingGenre}");
                        }
                        else
                        {
                            throw new ArgumentException("Невідомий жанр!");
                        }
                    }
                    catch (ArgumentException ex)
                    {
                        Console.WriteLine(ex.Message);
                    }
                    break;

                default:
                    Console.WriteLine("Невірна дія.");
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
            Console.WriteLine($"|{"id",-3}|{"Назва",-20}|{"Режисер",-18}|{"Актори",-25}|{"Жанр",-7}|{"Дата",-10}|{"Рейт.",-5}|{"Трив.",-10}|");
            Console.WriteLine(new string('-', 107));
            for (int i = 0; i < movies.Count; i++)
            {
                Console.WriteLine($"|{i + 1,-3}{movies[i].TableString}");
            }            
        }

        public static void AddMovie(Movie movie)
        {
            movies.Add(movie);
        }

        public static Movie CreateRandomMovie(out string constructorInfo)
        {
            Random rnd = new Random();
            string[] titles = { "Інтерстеллар", "Матриця", "Дюна", "Початок", "Гладіатор", "Месники" };
            string[] directors = { "Крістофер Нолан", "Дені Вільньов", "Рідлі Скотт", "Лана Вачовскі", "Стівен Спілберг" };
            string[] actorPool = { "Леонардо Ді Капріо", "Кіану Рівз", "Тімоті Шаламе", "Том Гарді", "Скарлетт Йоганссон", "Меттью МакКонахі" };
            Genre[] genres = Enum.GetValues<Genre>();

            string randTitle = titles[rnd.Next(titles.Length)];
            string randDirector = directors[rnd.Next(directors.Length)];
            Genre randGenre = genres[rnd.Next(genres.Length)];
            DateTime randDate = new DateTime(rnd.Next(2000, 2029), rnd.Next(1, 13), rnd.Next(1, 28));
            double randRating = Math.Round(rnd.NextDouble() * 10, 1);
            int randMinutes = rnd.Next(60, 211);

            List<string> randActors = new List<string>();
            int actorCount = rnd.Next(1, 4);
            while (randActors.Count < actorCount)
            {
                string a = actorPool[rnd.Next(actorPool.Length)];
                if (!randActors.Contains(a))
                {
                    randActors.Add(a);
                }
            }

            int ctorIndex = rnd.Next(4);
            Movie movie;
            switch (ctorIndex)
            {
                case 0:
                    movie = new Movie
                    {
                        Title = randTitle,
                        Director = randDirector,
                        Genre = randGenre,
                        ReleaseDate = randDate,
                        Rating = randRating,
                        Minutes = randMinutes
                    };
                    foreach (var a in randActors)
                    {
                        movie.addActor(a);
                    }
                    constructorInfo = "Спрацював конструктор без параметрів: Movie() з ініціалізатором об'єкта";
                    break;
                case 1:
                    movie = new Movie(randTitle, randDirector);
                    constructorInfo = "Спрацював конструктор з 2 параметрами: Movie(string title, string director)";
                    break;
                case 2:
                    movie = new Movie(randTitle, randDirector, randGenre, randDate);
                    constructorInfo = "Спрацював конструктор з 4 параметрами: Movie(string title, string director, Genre genre, DateTime releaseDate)";
                    break;
                default:
                    movie = new Movie(randTitle, randDirector, randGenre, randDate, randRating, randMinutes, randActors);
                    constructorInfo = "Спрацював повний конструктор: Movie(string title, string director, Genre genre, DateTime releaseDate, double rating, int minutes, List<string>? actors)";
                    break;
            }

            return movie;
        }

        public static List<Movie> SearchByTitle(string title)
        {
            return movies.FindAll(m => m.Title.Equals(title));
        }

        public static List<Movie> SearchByDirector(string director)
        {
            return movies.FindAll(m => m.Director.Equals(director));
        }

        public static List<Movie> SearchByActor(string actor)
        {
            return movies.FindAll(m => m.hasActor(actor));
        }

        public static List<Movie> SearchByGenre(Genre genre)
        {
            return movies.FindAll(m => m.Genre.Equals(genre));
        }

        public static bool RemoveMovieAt(int index)
        {
            if (index < 0 || index >= movies.Count)
            {
                return false;
            }
            movies.RemoveAt(index);
            return true;
        }

        public static int RemoveMoviesByTitle(string title)
        {
            return movies.RemoveAll(m => m.Title.Equals(title));
        }

        public static List<Movie> GetMovies()
        {
            return new List<Movie>(movies);
        }

        public static void ClearMovies()
        {
            movies.Clear();
        }

        static void saveCollection()
        {
            Console.Clear();
            Console.WriteLine("--- ЗБЕРЕЖЕННЯ КОЛЕКЦІЇ У ФАЙЛ ---");
            Console.WriteLine("1 - зберегти у файл *.csv");
            Console.WriteLine("2 - зберегти у файл *.json");
            Console.Write("Оберіть формат: ");
            char choice = Console.ReadKey().KeyChar;
            Console.WriteLine();

            try
            {
                switch (choice)
                {
                    case '1':
                        const string csvPath = "movies.csv";
                        SaveToCsv(csvPath);
                        Console.WriteLine($"\nКолекцію ({movies.Count} об'єктів) успішно збережено у файл '{csvPath}'.");
                        break;
                    case '2':
                        const string jsonPath = "movies.json";
                        SaveToJson(jsonPath);
                        Console.WriteLine($"\nКолекцію ({movies.Count} об'єктів) успішно збережено у файл '{jsonPath}'.");
                        break;
                    default:
                        Console.WriteLine("\nНевірний вибір.");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nПомилка при збереженні файлу: {ex.Message}");
            }

            Console.WriteLine("\nНатисніть будь-яку клавішу...");
            Console.ReadKey();
        }

        static void loadCollection()
        {
            Console.Clear();
            Console.WriteLine("--- ЗЧИТУВАННЯ КОЛЕКЦІЇ З ФАЙЛУ ---");
            Console.WriteLine("1 - зчитати з файлу *.csv");
            Console.WriteLine("2 - зчитати з файлу *.json");
            Console.Write("Оберіть формат: ");
            char choice = Console.ReadKey().KeyChar;
            Console.WriteLine();

            try
            {
                switch (choice)
                {
                    case '1':
                        const string csvPath = "movies.csv";
                        int csvCount = LoadFromCsv(csvPath);
                        Console.WriteLine($"\nУспішно десеріалізовано {csvCount} об'єктів з файлу '{csvPath}'. Усього в колекції: {movies.Count}.");
                        break;
                    case '2':
                        const string jsonPath = "movies.json";
                        int jsonCount = LoadFromJson(jsonPath);
                        Console.WriteLine($"\nУспішно десеріалізовано {jsonCount} об'єктів з файлу '{jsonPath}'. Усього в колекції: {movies.Count}.");
                        break;
                    default:
                        Console.WriteLine("\nНевірний вибір.");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nПомилка при зчитуванні файлу: {ex.Message}");
            }

            Console.WriteLine("\nНатисніть будь-яку клавішу...");
            Console.ReadKey();
        }

        static void clearCollection()
        {
            Console.Clear();
            ClearMovies();
            Console.WriteLine("Колекцію об'єктів очищено.");
            Console.WriteLine("\nНатисніть будь-яку клавішу...");
            Console.ReadKey();
        }

        public static void SaveToCsv(string filePath)
        {
            var lines = new List<string> { "Title,Director,Actors,Genre,ReleaseDate,Rating,Minutes" };
            foreach (var movie in movies)
            {
                lines.Add(movie.ToString());
            }
            File.WriteAllLines(filePath, lines);
        }

        public static int LoadFromCsv(string filePath)
        {
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException($"Файл '{filePath}' не знайдено.", filePath);
            }

            string[] lines = File.ReadAllLines(filePath);
            int loadedCount = 0;

            for (int i = 1; i < lines.Length; i++)
            {
                string line = lines[i];
                if (string.IsNullOrWhiteSpace(line))
                {
                    continue;
                }

                if (Movie.TryParse(line, out Movie parsed))
                {
                    movies.Add(parsed);
                    loadedCount++;
                }
            }

            return loadedCount;
        }

        public static void SaveToJson(string filePath)
        {
            var options = new JsonSerializerOptions
            {
                Encoder = JavaScriptEncoder.Create(UnicodeRanges.All),
                WriteIndented = true,
                Converters = { new JsonStringEnumConverter() }
            };
            string json = JsonSerializer.Serialize(movies, options);
            File.WriteAllText(filePath, json);
        }

        public static int LoadFromJson(string filePath)
        {
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException($"Файл '{filePath}' не знайдено.", filePath);
            }

            string json = File.ReadAllText(filePath);
            var options = new JsonSerializerOptions
            {
                Converters = { new JsonStringEnumConverter() }
            };
            List<Movie>? loaded = JsonSerializer.Deserialize<List<Movie>>(json, options);
            if (loaded == null)
            {
                return 0;
            }

            movies.AddRange(loaded);
            return loaded.Count;
        }
    }
}