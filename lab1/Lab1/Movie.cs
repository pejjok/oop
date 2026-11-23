namespace Lab
{
    public class Movie
    {
        public string title;
        public string director;
        public List<string> actors = new List<string>();
        public Genre genre;
        public DateTime releaseDate;

        public bool hasActor(string actorName)
        {
            return actors.Contains(actorName);
        }

        public bool addActor(string actorName)
        {
            if (hasActor(actorName))
            {
                return false;
            }
            actors.Add(actorName);
            return true;
        }

        public bool removeActor(string actorName)
        {
            return actors.Remove(actorName);
        }

        public bool isReleased()
        {
            return releaseDate.Date <= DateTime.Today;
        }
    }
}