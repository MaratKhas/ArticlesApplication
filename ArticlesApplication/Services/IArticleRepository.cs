using ArticlesApplication.Models;

namespace ArticlesApplication.Services;

public interface IArticleRepository
{
    IReadOnlyList<Article> GetAll();

    Article? GetById(int id);

    Article Add(Article article);

    Article? Update(int id, Article article);
}