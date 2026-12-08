namespace Lab;

[TestClass]
[DoNotParallelize]
public sealed class MovieTest
{
    [TestMethod]
    public void Minutes_NegativeValue_ThrowsArgumentException()
    {
        var movie = new Movie();
        var ex = Assert.Throws<ArgumentException>(() => movie.Minutes = -10);
        Assert.AreEqual("Некоректна тривалість: значення не може бути від'ємним.", ex.Message);
    }

    [TestMethod]
    public void Minutes_ValidValue_SetsMinutes()
    {
        var movie = new Movie();
        movie.Minutes = 148;
        Assert.AreEqual(148, movie.Minutes);
    }

    [TestMethod]
    public void TryParse_MissingBracketsAroundActors_ReturnsFalse()
    {
        string input = "Inception, Christopher Nolan, Leonardo DiCaprio, ACTION, 16/07/2010, 8.8, 148";
        bool result = Movie.TryParse(input, out Movie obj);
        Assert.IsFalse(result);
        Assert.IsNull(obj);
    }

    [TestMethod]
    public void TryParse_UnknownGenre_ReturnsFalse()
    {
        string input = "Inception, Christopher Nolan, [Leonardo DiCaprio], FANTASY, 16/07/2010, 8.8, 148";
        bool result = Movie.TryParse(input, out Movie obj);
        Assert.IsFalse(result);
        Assert.IsNull(obj);
    }

    [TestMethod]
    public void TryParse_InvalidDateFormat_ReturnsFalse()
    {
        string input = "Inception, Christopher Nolan, [Leonardo DiCaprio], ACTION, 2010-07-16, 8.8, 148";
        bool result = Movie.TryParse(input, out Movie obj);
        Assert.IsFalse(result);
        Assert.IsNull(obj);
    }

    [TestMethod]
    public void TryParse_RatingOutOfRange_ReturnsFalse()
    {
        string input = "Inception, Christopher Nolan, [Leonardo DiCaprio], ACTION, 16/07/2010, 12.5, 148";
        bool result = Movie.TryParse(input, out Movie obj);
        Assert.IsFalse(result);
        Assert.IsNull(obj);
    }

    [TestMethod]
    public void TryParse_ValidString_ReturnsTrueAndParsesMovie()
    {
        string input = "Inception, Christopher Nolan, [Leonardo DiCaprio], ACTION, 16/07/2010, 8.8, 148";
        bool result = Movie.TryParse(input, out Movie obj);
        Assert.IsTrue(result);
        Assert.IsNotNull(obj);
        Assert.AreEqual("Inception", obj.Title);
        Assert.AreEqual("Christopher Nolan", obj.Director);
        Assert.IsTrue(obj.hasActor("Leonardo DiCaprio"));
        Assert.AreEqual(Genre.ACTION, obj.Genre);
        Assert.AreEqual(new DateTime(2010, 7, 16), obj.ReleaseDate);
        Assert.AreEqual(8.8, obj.Rating);
        Assert.AreEqual(148, obj.Minutes);
    }

    [TestMethod]
    public void Counter_IncrementsOnCreationAndDoesNotDecrementOnListRemoval()
    {
        int initialCounter = Movie.Counter;
        var list = new List<Movie>
        {
            new Movie(),
            new Movie("Inception", "Christopher Nolan"),
        };
        Movie.TryParse("Inception, Christopher Nolan, [Leonardo DiCaprio], ACTION, 16/07/2010, 8.8, 148", out Movie parsed);
        list.Add(parsed);

        Assert.AreEqual(initialCounter + 3, Movie.Counter);

        list.RemoveAt(0);
        Assert.AreEqual(initialCounter + 3, Movie.Counter);
    }

    [TestMethod]
    public void TrendingGenre_And_IsTrending_WorkAsExpected()
    {
        Genre originalTrending = Movie.TrendingGenre;
        try
        {
            Assert.AreEqual(Genre.HORROR, Movie.TrendingGenre);

            var actionMovie = new Movie("Inception", "Christopher Nolan", Genre.ACTION, new DateTime(2010, 7, 16));
            Assert.IsFalse(actionMovie.isTrending());

            var ex = Assert.Throws<ArgumentException>(() => Movie.TrendingGenre = (Genre)99);
            Assert.AreEqual("Невідомий жанр!", ex.Message);

            Movie.TrendingGenre = Genre.ACTION;
            Assert.IsTrue(actionMovie.isTrending());
        }
        finally
        {
            Movie.TrendingGenre = originalTrending;
        }
    }

    [TestMethod]
    public void TimeToString_FormatsMinutesCorrectly()
    {
        Assert.AreEqual("2:28", Movie.TimeToString(148));
    }

    [TestMethod]
    [DataRow("")]
    [DataRow("   ")]
    public void Title_EmptyOrWhitespace_ThrowsArgumentException(string invalidTitle)
    {
        var movie = new Movie();
        var ex = Assert.Throws<ArgumentException>(() => movie.Title = invalidTitle);
        Assert.AreEqual("Некоректна назва: поле не може бути порожнім.", ex.Message);
    }

    [TestMethod]
    public void Title_ExceedsMaxLength_ThrowsArgumentException()
    {
        var movie = new Movie();
        var ex = Assert.Throws<ArgumentException>(() =>
            movie.Title = "Дуже довга назва фільму, яка перевищує ліміт у тридцять символів");
        Assert.AreEqual("Некоректна назва: перевищено максимальну довжину.", ex.Message);
    }

    [TestMethod]
    public void Title_ValidValue_SetsTitle()
    {
        var movie = new Movie();
        movie.Title = "Inception";
        Assert.AreEqual("Inception", movie.Title);
    }

    [TestMethod]
    public void Director_Empty_ThrowsArgumentException()
    {
        var movie = new Movie();
        var ex = Assert.Throws<ArgumentException>(() => movie.Director = "");
        Assert.AreEqual("Некоректне ім'я режисера: поле не може бути порожнім.", ex.Message);
    }

    [TestMethod]
    public void Director_ExceedsMaxLength_ThrowsArgumentException()
    {
        var movie = new Movie();
        var ex = Assert.Throws<ArgumentException>(() =>
            movie.Director = "Дуже довге ім'я режисера, яке перевищує тридцять символів");
        Assert.AreEqual("Некоректне ім'я режисера: перевищено максимальну довжину.", ex.Message);
    }

    [TestMethod]
    public void Director_ValidValue_SetsDirector()
    {
        var movie = new Movie();
        movie.Director = "Christopher Nolan";
        Assert.AreEqual("Christopher Nolan", movie.Director);
    }

    [TestMethod]
    public void Actors_AddExceedingLength_ThrowsArgumentException()
    {
        var movie = new Movie();
        var ex = Assert.Throws<ArgumentException>(() =>
            movie.addActor("Дуже довге ім'я актора, яке перевищує ліміт у тридцять символів"));
        Assert.AreEqual("Некоректне ім'я актора: перевищено максимальну довжину.", ex.Message);
    }

    [TestMethod]
    public void Actors_AddUniqueDuplicateAndRemove_WorkAsExpected()
    {
        var movie = new Movie();
        movie.addActor("Leonardo DiCaprio");
        Assert.IsTrue(movie.hasActor("Leonardo DiCaprio"));

        var ex = Assert.Throws<ArgumentException>(() => movie.addActor("Leonardo DiCaprio"));
        Assert.AreEqual("Некоректне ім'я актора: цей актор уже є у списку.", ex.Message);

        Assert.IsTrue(movie.removeActor("Leonardo DiCaprio"));
        Assert.IsFalse(movie.hasActor("Leonardo DiCaprio"));
    }

    [TestMethod]
    public void Genre_InvalidValue_ThrowsArgumentException()
    {
        var movie = new Movie();
        var ex = Assert.Throws<ArgumentException>(() => movie.Genre = (Genre)5);
        Assert.AreEqual("Невідомий жанр!", ex.Message);
    }

    [TestMethod]
    public void Genre_ValidValue_SetsGenre()
    {
        var movie = new Movie();
        movie.Genre = Genre.COMEDY;
        Assert.AreEqual(Genre.COMEDY, movie.Genre);
    }

    [TestMethod]
    [DataRow(-1.0)]
    [DataRow(11.0)]
    public void Rating_OutOfRange_ThrowsArgumentException(double invalidRating)
    {
        var movie = new Movie();
        var ex = Assert.Throws<ArgumentException>(() => movie.Rating = invalidRating);
        Assert.AreEqual("Некоректна оцінка: значення повинне бути в діапазоні від 0 до 10.", ex.Message);
    }

    [TestMethod]
    public void Rating_ValidValue_SetsRating()
    {
        var movie = new Movie();
        movie.Rating = 8.5;
        Assert.AreEqual(8.5, movie.Rating);
    }

    [TestMethod]
    public void IsReleased_ChecksAgainstTodayAndSpecificDate()
    {
        var movie = new Movie("Inception", "Christopher Nolan", Genre.ACTION, new DateTime(2010, 7, 16));
        Assert.IsTrue(movie.isReleased());
        Assert.IsTrue(movie.isReleased(new DateTime(2024, 12, 25)));
        Assert.IsFalse(movie.isReleased(new DateTime(2009, 1, 1)));
    }
}
