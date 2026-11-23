# Система управління фільмами (ООП, Лабораторна робота №1)

Консольна програма мовою C# для роботи з базою даних фільмів. Розроблено в рамках лабораторної роботи №1 з дисципліни «Об’єктно-орієнтоване програмування».

## Основні можливості

- Динамічна ініціалізація: задання максимальної кількості об'єктів ($N > 0$) при старті програми.
- Валідація даних: перевірка вхідних даних (обмеження довжини 1–30 символів, унікальність акторів, формат дати `дд/мм/рррр`, перевірка enum).
- Пункти головного меню:
  1. Додати об'єкт
  2. Переглянути всі об'єкти
  3. Знайти об'єкт
  4. Продемонструвати поведінку
  5. Видалити об'єкт
  0. Вийти з програми

## Структура класів

### Genre.cs
```csharp
namespace Lab
{
    public enum Genre
    {
        COMEDY = 1,
        DRAMA,
        ACTION,
        HORROR
    }
}
```

### Movie.cs
```csharp
namespace Lab
{
    public class Movie
    {
        public string title;
        public string director;
        public List<string> actors = new List<string>();
        public Genre genre;
        public DateTime releaseDate;

        public bool hasActor(string actorName);
        public bool addActor(string actorName);
        public bool removeActor(string actorName);
        public bool isReleased();
    }
}
```
