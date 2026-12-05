
namespace Lab
{
    public class Movie
    {
        private string title;
        private string director;
        private List<string> actors = new List<string>();
        private Genre genre;
        private DateTime releaseDate;

        public Movie()
        {
            title = "Невідомий фільм";
            director = "Невідомий режисер";
            genre = Genre.DRAMA;
            releaseDate = DateTime.Today;
            Rating = 0.0;
        }

        public Movie(string title, string director)
            : this(title, director, Genre.DRAMA, DateTime.Today, 0.0, null)
        {
        }

        public Movie(string title, string director, Genre genre, DateTime releaseDate)
            : this(title, director, genre, releaseDate, 0.0, null)
        {
        }

        public Movie(string title, string director, Genre genre, DateTime releaseDate, double rating, List<string>? actors)
        {
            Title = title;
            Director = director;
            Genre = genre;
            ReleaseDate = releaseDate;
            Rating = rating;
            if (actors != null)
            {
                foreach (var actor in actors)
                {
                    addActor(actor);
                }
            }
        }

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

        public DateTime ReleaseDate
        {
            get { return releaseDate; }
            set
            {
                releaseDate = value;
            }
        }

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

        public string TableString
        {
            get
            {
                var actrosString = string.Join(", ", this.Actors);
                return $"|{this.Title,-30}|{this.Director,-30}|{actrosString.Substring(0, Math.Min(50, actrosString.Length)),-50}|{this.Genre,-10}|{this.ReleaseDate.ToShortDateString(),-12}|{this.Rating,-7}|";
            }
        }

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
    }
}