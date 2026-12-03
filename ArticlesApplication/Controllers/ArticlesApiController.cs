using ArticlesApplication.Models;
using ArticlesApplication.Services;
using Microsoft.AspNetCore.Mvc;

namespace ArticlesApplication.Controllers;

/// <summary>
/// API сервиса 
/// </summary>
[ApiController]
[Route("api/articles")]
[Produces("application/json")]
public class ArticlesApiController : ControllerBase
{
    private readonly IArticleRepository _repository;

    public ArticlesApiController(IArticleRepository repository)
    {
        _repository = repository;
    }

    /// <summary>
    /// Возвращает все публикации, отсортированные по дате последнего изменения (сначала свежие).
    /// </summary>
    /// <response code="200">Список публикаций.</response>
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<Article>>(StatusCodes.Status200OK)]
    public ActionResult<IReadOnlyList<Article>> Get()
    {
        return Ok(_repository.GetAll());
    }

    /// <summary>
    /// Возвращает одну публикацию по её идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор публикации.</param>
    /// <response code="200">Публикация найдена.</response>
    /// <response code="404">Публикация с указанным идентификатором отсутствует.</response>
    [HttpGet("{id:int}")]
    [ProducesResponseType<Article>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<Article> Get(int id)
    {
        var article = _repository.GetById(id);
        if (article is null)
        {
            return NotFound($"Публикация с идентификатором {id} не найдена.");
        }

        return Ok(article);
    }
}