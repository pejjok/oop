namespace Lab;

[TestClass]
[DoNotParallelize]
public sealed class ProgramTest
{
    [TestInitialize]
    public void Setup()
    {
        Program.ClearMovies();
    }

    [TestCleanup]
    public void Cleanup()
    {
        Program.ClearMovies();
    }

    [TestMethod]
    public void AddMovie_ValidMovie_AddsToList()
    {
        var movie = new Movie("Inception", "Christopher Nolan");

        Program.AddMovie(movie);

        var all = Program.GetMovies();
        Assert.AreEqual(1, all.Count);
        Assert.AreSame(movie, all[0]);
    }

    [TestMethod]
    public void CreateRandomMovie_ReturnsMovieAndConstructorInfo()
    {
        Movie movie = Program.CreateRandomMovie(out string constructorInfo);

        Assert.IsNotNull(movie);
        Assert.IsFalse(string.IsNullOrWhiteSpace(constructorInfo));
        Assert.IsFalse(string.IsNullOrWhiteSpace(movie.Title));
        Assert.IsFalse(string.IsNullOrWhiteSpace(movie.Director));
    }

    [TestMethod]
    public void SearchByTitle_ReturnsOnlyMatchingMovies()
    {
        var m1 = new Movie("Inception", "Christopher Nolan");
        var m2 = new Movie("Interstellar", "Christopher Nolan");
        var m3 = new Movie("Inception", "Other Director");
        Program.AddMovie(m1);
        Program.AddMovie(m2);
        Program.AddMovie(m3);

        var results = Program.SearchByTitle("Inception");
        var empty = Program.SearchByTitle("Matrix");

        Assert.AreEqual(2, results.Count);
        Assert.IsTrue(results.Contains(m1));
        Assert.IsTrue(results.Contains(m3));
        Assert.AreEqual(0, empty.Count);
    }

    [TestMethod]
    public void SearchByDirector_ReturnsOnlyMatchingMovies()
    {
        var m1 = new Movie("Inception", "Christopher Nolan");
        var m2 = new Movie("Dune", "Denis Villeneuve");
        Program.AddMovie(m1);
        Program.AddMovie(m2);

        var results = Program.SearchByDirector("Christopher Nolan");
        var empty = Program.SearchByDirector("Ridley Scott");

        Assert.AreEqual(1, results.Count);
        Assert.AreSame(m1, results[0]);
        Assert.AreEqual(0, empty.Count);
    }

    [TestMethod]
    public void SearchByActor_ReturnsOnlyMoviesWithActor()
    {
        var m1 = new Movie("Inception", "Christopher Nolan", Genre.ACTION, new DateTime(2010, 7, 16), 8.8, 148, new List<string> { "Leonardo DiCaprio" });
        var m2 = new Movie("Matrix", "Lana Wachowski", Genre.ACTION, new DateTime(1999, 3, 31), 8.7, 136, new List<string> { "Keanu Reeves" });
        Program.AddMovie(m1);
        Program.AddMovie(m2);

        var results = Program.SearchByActor("Leonardo DiCaprio");
        var empty = Program.SearchByActor("Tom Hardy");

        Assert.AreEqual(1, results.Count);
        Assert.AreSame(m1, results[0]);
        Assert.AreEqual(0, empty.Count);
    }

    [TestMethod]
    public void SearchByGenre_ReturnsOnlyMatchingGenre()
    {
        var m1 = new Movie("Inception", "Christopher Nolan", Genre.ACTION, new DateTime(2010, 7, 16));
        var m2 = new Movie("The Hangover", "Todd Phillips", Genre.COMEDY, new DateTime(2009, 6, 5));
        Program.AddMovie(m1);
        Program.AddMovie(m2);

        var results = Program.SearchByGenre(Genre.ACTION);
        var empty = Program.SearchByGenre(Genre.HORROR);

        Assert.AreEqual(1, results.Count);
        Assert.AreSame(m1, results[0]);
        Assert.AreEqual(0, empty.Count);
    }

    [TestMethod]
    public void RemoveMovieAt_ValidIndex_RemovesMovieAndReturnsTrue()
    {
        var m1 = new Movie("Inception", "Christopher Nolan");
        var m2 = new Movie("Dune", "Denis Villeneuve");
        Program.AddMovie(m1);
        Program.AddMovie(m2);

        bool removed = Program.RemoveMovieAt(0);

        Assert.IsTrue(removed);
        var remaining = Program.GetMovies();
        Assert.AreEqual(1, remaining.Count);
        Assert.AreSame(m2, remaining[0]);
    }

    [TestMethod]
    [DataRow(-1)]
    [DataRow(1)]
    public void RemoveMovieAt_InvalidIndex_ReturnsFalse(int invalidIndex)
    {
        Program.AddMovie(new Movie("Inception", "Christopher Nolan"));

        bool removed = Program.RemoveMovieAt(invalidIndex);

        Assert.IsFalse(removed);
        Assert.AreEqual(1, Program.GetMovies().Count);
    }

    [TestMethod]
    public void RemoveMoviesByTitle_RemovesAllMatchingAndReturnsCount()
    {
        var m1 = new Movie("Inception", "Christopher Nolan");
        var m2 = new Movie("Inception", "Other Director");
        var m3 = new Movie("Dune", "Denis Villeneuve");
        Program.AddMovie(m1);
        Program.AddMovie(m2);
        Program.AddMovie(m3);

        int removedCount = Program.RemoveMoviesByTitle("Inception");
        int notFoundCount = Program.RemoveMoviesByTitle("Matrix");

        Assert.AreEqual(2, removedCount);
        Assert.AreEqual(0, notFoundCount);
        var remaining = Program.GetMovies();
        Assert.AreEqual(1, remaining.Count);
        Assert.AreSame(m3, remaining[0]);
    }

    [TestMethod]
    public void SaveToCsv_And_LoadFromCsv_WritesHeaderSkipsInvalidAndAppendsToNonEmptyList()
    {
        string tempFile = Path.Combine(Path.GetTempPath(), $"movies_test_{Guid.NewGuid()}.csv");
        try
        {
            var m1 = new Movie("Inception", "Christopher Nolan", Genre.ACTION, new DateTime(2010, 7, 16), 8.8, 148, new List<string> { "Leonardo DiCaprio" });
            var m2 = new Movie("Dune", "Denis Villeneuve", Genre.DRAMA, new DateTime(2021, 10, 22), 8.0, 155, new List<string> { "Timothee Chalamet" });
            Program.AddMovie(m1);
            Program.AddMovie(m2);

            Program.SaveToCsv(tempFile);

            string[] lines = File.ReadAllLines(tempFile);
            Assert.AreEqual("Title,Director,Actors,Genre,ReleaseDate,Rating,Minutes", lines[0]);
            Assert.AreEqual(3, lines.Length);

            // Append an invalid line to verify it gets skipped
            File.AppendAllLines(tempFile, new[] { "Invalid,Line,Without,Brackets", "" });

            Program.ClearMovies();
            var existing = new Movie("Existing", "Director");
            Program.AddMovie(existing);

            int loaded = Program.LoadFromCsv(tempFile);

            Assert.AreEqual(2, loaded);
            var all = Program.GetMovies();
            Assert.AreEqual(3, all.Count);
            Assert.AreSame(existing, all[0]);
            Assert.AreEqual("Inception", all[1].Title);
            Assert.AreEqual("Dune", all[2].Title);
        }
        finally
        {
            if (File.Exists(tempFile)) File.Delete(tempFile);
        }
    }

    [TestMethod]
    public void SaveToJson_And_LoadFromJson_RenamesPropertiesIgnoresSecondaryAndAppendsToNonEmptyList()
    {
        string tempFile = Path.Combine(Path.GetTempPath(), $"movies_test_{Guid.NewGuid()}.json");
        try
        {
            var m1 = new Movie("Inception", "Christopher Nolan", Genre.ACTION, new DateTime(2010, 7, 16), 8.8, 148, new List<string> { "Leonardo DiCaprio" });
            Program.AddMovie(m1);

            Program.SaveToJson(tempFile);

            string json = File.ReadAllText(tempFile);
            Assert.IsTrue(json.Contains("\"film_title\""));
            Assert.IsTrue(json.Contains("\"film_director\""));
            Assert.IsTrue(json.Contains("\"film_actors\""));
            Assert.IsTrue(json.Contains("\"film_genre\""));
            Assert.IsTrue(json.Contains("\"release_date\""));
            Assert.IsTrue(json.Contains("\"rating_score\""));
            Assert.IsTrue(json.Contains("\"duration_minutes\""));
            Assert.IsFalse(json.Contains("\"TableString\""));

            Program.ClearMovies();
            var existing = new Movie("Existing", "Director");
            Program.AddMovie(existing);

            int loaded = Program.LoadFromJson(tempFile);

            Assert.AreEqual(1, loaded);
            var all = Program.GetMovies();
            Assert.AreEqual(2, all.Count);
            Assert.AreSame(existing, all[0]);
            Assert.AreEqual("Inception", all[1].Title);
            Assert.AreEqual("Christopher Nolan", all[1].Director);
            Assert.IsTrue(all[1].hasActor("Leonardo DiCaprio"));
            Assert.AreEqual(Genre.ACTION, all[1].Genre);
            Assert.AreEqual(new DateTime(2010, 7, 16), all[1].ReleaseDate);
            Assert.AreEqual(8.8, all[1].Rating);
            Assert.AreEqual(148, all[1].Minutes);
        }
        finally
        {
            if (File.Exists(tempFile)) File.Delete(tempFile);
        }
    }
}
