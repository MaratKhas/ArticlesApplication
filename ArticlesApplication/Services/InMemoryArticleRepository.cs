using ArticlesApplication.Models;

namespace ArticlesApplication.Services;

public class InMemoryArticleRepository : IArticleRepository
{
    private readonly object _sync = new();
    private readonly List<Article> _articles = new();
    private int _nextId = 1;

    public InMemoryArticleRepository()
    {
        Add(new Article
        {
            Title = "Паттерн MVC",
            Author = "Марат",
            Content = string.Join(Environment.NewLine,
                "MVC разделяет приложение на модель, представление и контроллер.",
                "Модель хранит данные и правила, представление отвечает за отображение,",
                "а контроллер обрабатывает запросы и связывает их между собой.")
        });

        Add(new Article
        {
            Title = "API-контроллер",
            Author = "Марат",
            Content = string.Join(Environment.NewLine,
                "Страницы для людей и JSON для программ удобнее держать раздельно.",
                "Контроллер страниц возвращает представления, а API-контроллер — данные,",
                "поэтому его можно использовать из любых клиентов.")
        });
    }

    public IReadOnlyList<Article> GetAll()
    {
        lock (_sync)
        {
            return _articles
                .OrderByDescending(article => article.UpdatedAt)
                .ToList();
        }
    }

    public Article? GetById(int id)
    {
        lock (_sync)
        {
            return _articles.FirstOrDefault(article => article.Id == id);
        }
    }

    public Article Add(Article article)
    {
        lock (_sync)
        {
            var now = DateTime.UtcNow;

            article.Id = _nextId++;
            article.CreatedAt = now;
            article.UpdatedAt = now;
            _articles.Add(article);

            return article;
        }
    }

    public Article? Update(int id, Article article)
    {
        lock (_sync)
        {
            var existing = _articles.FirstOrDefault(item => item.Id == id);
            if (existing is null)
            {
                return null;
            }

            existing.Title = article.Title;
            existing.Author = article.Author;
            existing.Content = article.Content;
            existing.UpdatedAt = DateTime.UtcNow;

            return existing;
        }
    }
}