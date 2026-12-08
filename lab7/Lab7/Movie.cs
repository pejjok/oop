
using System.Text.Json.Serialization;

namespace Lab
{
    public class Movie
    {
        private string title;
        private string director;
        private List<string> actors = new List<string>();
        private Genre genre;
        private DateTime releaseDate;

        private static int counter = 0;

        public Movie()
        {
            title = "Невідомий фільм";
            director = "Невідомий режисер";
            genre = Genre.DRAMA;
            releaseDate = DateTime.Today;
            Rating = 0.0;
            Minutes = 0;
            counter++;
        }

        public Movie(string title, string director)
            : this(title, director, Genre.DRAMA, DateTime.Today, 0.0, 0, null)
        {
        }

        public Movie(string title, string director, Genre genre, DateTime releaseDate)
            : this(title, director, genre, releaseDate, 0.0, 0, null)
        {
        }

        public Movie(string title, string director, Genre genre, DateTime releaseDate, double rating, int minutes, List<string>? actors)
        {
            Title = title;
            Director = director;
            Genre = genre;
            ReleaseDate = releaseDate;
            Rating = rating;
            Minutes = minutes;
            if (actors != null)
            {
                foreach (var actor in actors)
                {
                    addActor(actor);
                }
            }
            counter++;
        }

        [JsonPropertyName("film_title")]
        public string Title
        {
            get { return title; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Некоректна назва: поле не може бути порожнім.");
                }
                if (value.Trim().Length > 30)
                {
                    throw new ArgumentException("Некоректна назва: перевищено максимальну довжину.");
                }
                title = value.Trim();
            }
        }

        [JsonPropertyName("film_director")]
        public string Director
        {
            get {return director;}
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Некоректне ім'я режисера: поле не може бути порожнім.");
                }
                if (value.Trim().Length > 30)
                {
                    throw new ArgumentException("Некоректне ім'я режисера: перевищено максимальну довжину.");
                } 

                director = value.Trim();
            }
        }

        [JsonInclude]
        [JsonPropertyName("film_actors")]
        public List<string> Actors
        {
            get { return actors; }
            private set{ 
                if(value == null)
                {
                    throw new NullReferenceException();
                }
                actors = value;
            }
        }



        [JsonPropertyName("film_genre")]
        public Genre Genre
        {
            get { return genre; }
            set { 
                if(!Enum.IsDefined(typeof(Genre), value))
                {
                    throw new ArgumentException("Невідомий жанр!");
                }
                genre = value;
            }
        }

        [JsonPropertyName("release_date")]
        public DateTime ReleaseDate
        {
            get { return releaseDate; }
            set
            {
                releaseDate = value;
            }
        }

        [JsonPropertyName("rating_score")]
        public double Rating
        {
            get;
            set
            {
                if(value < 0 || value > 10)
                {
                    throw new ArgumentException("Некоректна оцінка: значення повинне бути в діапазоні від 0 до 10.");
                }
                field = value;
            }
        } = 0.0;

        [JsonPropertyName("duration_minutes")]
        public int Minutes
        {
            get;
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("Некоректна тривалість: значення не може бути від'ємним.");
                }
                field = value;
            }
        } = 0;

        [JsonIgnore]
        public string TableString
        {
            get
            {
                string shortTitle = this.Title.Length > 20 ? this.Title[..17] + "..." : this.Title;
                string shortDirector = this.Director.Length > 18 ? this.Director[..15] + "..." : this.Director;
                string actorsString = string.Join(", ", this.Actors);
                string shortActors = actorsString.Length > 25 ? actorsString[..22] + "..." : actorsString;
                string minutesString = $"{this.Minutes}({TimeToString(this.Minutes)})";
                return $"|{shortTitle,-20}|{shortDirector,-18}|{shortActors,-25}|{this.Genre,-7}|{this.ReleaseDate:dd.MM.yyyy}|{this.Rating,-5}|{minutesString,-10}|";
            }
        }

        public static int Counter { get{return counter;} }

        public static Genre TrendingGenre
        {
            get;
            set
            {
                if(!Enum.IsDefined(typeof(Genre), value))
                {
                    throw new ArgumentException("Невідомий жанр!");
                }
                field = value;
            }
        } = Genre.HORROR;

        
        public bool hasActor(string actorName)
        {
            return actors.Contains(actorName.Trim());
        }

        public void addActor(string actorName)
        {
            if (string.IsNullOrWhiteSpace(actorName))
            {
                throw new ArgumentException("Некоректне ім'я актора: поле не може бути порожнім.");
            }
            if (actorName.Trim().Length > 30)
            {
                throw new ArgumentException("Некоректне ім'я актора: перевищено максимальну довжину.");
            }
            if (hasActor(actorName))
            {
                throw new ArgumentException("Некоректне ім'я актора: цей актор уже є у списку.");
            }
            
            actors.Add(actorName);
        }

        public bool removeActor(string actorName)
        {
            return actors.Remove(actorName);
        }

        public bool isReleased()
        {
            return releaseDate.Date <= DateTime.Today;
        }

        public bool isReleased(DateTime date)
        {
            return releaseDate.Date <= date.Date;
        }

        public bool isTrending()
        {
            return genre == Movie.TrendingGenre;
        }

        public static string TimeToString(int minutes)
        {
            return $"{minutes / 60}:{minutes % 60:00}";
        }

        public static Movie Parse(string s)
        {
            if (s is null)
            {
                throw new ArgumentNullException(nameof(s), "Рядок не може бути null.");
            }
            if (string.IsNullOrWhiteSpace(s))
            {
                throw new ArgumentException("Рядок не може бути порожнім.", nameof(s));
            }

            int openBracket = s.IndexOf('[');
            int closeBracket = s.IndexOf(']');
            if (openBracket == -1 || closeBracket == -1 || closeBracket < openBracket)
            {
                throw new FormatException("Невірний формат рядка: список акторів має бути взятий у квадратні дужки [...].");
            }

            string beforeActors = s.Substring(0, openBracket).Trim();
            if (!beforeActors.EndsWith(','))
            {
                throw new FormatException("Невірний формат рядка: перед списком акторів очікується кома.");
            }

            string[] firstParts = beforeActors[..^1].Split(',');
            if (firstParts.Length != 2)
            {
                throw new FormatException($"Невірний формат рядка: перед акторами очікується 2 поля (Назва, Режисер), отримано {firstParts.Length}.");
            }

            string afterActors = s.Substring(closeBracket + 1).Trim();
            if (!afterActors.StartsWith(','))
            {
                throw new FormatException("Невірний формат рядка: після списку акторів очікується кома.");
            }

            string[] lastParts = afterActors[1..].Split(',');
            if (lastParts.Length != 4)
            {
                throw new FormatException($"Невірний формат рядка: після акторів очікується 4 поля (Жанр, Дата, Рейтинг, Хвилини), отримано {lastParts.Length}.");
            }

            string title = firstParts[0].Trim();
            string director = firstParts[1].Trim();

            string actorsRaw = s.Substring(openBracket + 1, closeBracket - openBracket - 1);
            List<string> actors = new List<string>();
            if (!string.IsNullOrWhiteSpace(actorsRaw))
            {
                foreach (string actor in actorsRaw.Split(',', StringSplitOptions.RemoveEmptyEntries))
                {
                    actors.Add(actor.Trim());
                }
            }

            string genreRaw = lastParts[0].Trim();
            if (!Enum.TryParse(genreRaw, true, out Genre genre) || !Enum.IsDefined(typeof(Genre), genre))
            {
                throw new FormatException($"Невідомий жанр: '{genreRaw}'. Допустимі значення: {string.Join(", ", Enum.GetNames<Genre>())}.");
            }

            string dateRaw = lastParts[1].Trim();
            if (!DateTime.TryParseExact(dateRaw, "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out DateTime releaseDate))
            {
                throw new FormatException($"Невірний формат дати: '{dateRaw}'. Очікується формат дд/мм/рррр.");
            }

            string ratingRaw = lastParts[2].Trim();
            if (!double.TryParse(ratingRaw, out double rating))
            {
                throw new FormatException($"Невірний формат рейтингу: '{ratingRaw}'. Очікується число (наприклад, 8.7).");
            }

            string minutesRaw = lastParts[3].Trim();
            if (!int.TryParse(minutesRaw, out int minutes))
            {
                throw new FormatException($"Невірний формат тривалості: '{minutesRaw}'. Очікується ціле число хвилин.");
            }

            return new Movie(title, director, genre, releaseDate, rating, minutes, actors);
        }

        public static bool TryParse(string s, out Movie obj)
        {
            try
            {
                obj = Parse(s);
                return true;
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex.Message);
                obj = null!;
                return false;
            }
        }

        public override string ToString()
        {
            string actorsString = string.Join(", ", Actors);
            return $"{Title},{Director},[{actorsString}],{Genre},{ReleaseDate:dd/MM/yyyy},{Rating},{Minutes}";
        }

    }
}