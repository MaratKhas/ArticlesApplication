using ArticlesApplication.Models;
using ArticlesApplication.Services;
using Microsoft.AspNetCore.Mvc;

namespace ArticlesApplication.Controllers;

[Route("articles")]
[ApiExplorerSettings(IgnoreApi = true)]
public class ArticlesController : Controller
{
    private readonly IArticleRepository _repository;

    public ArticlesController(IArticleRepository repository)
    {
        _repository = repository;
    }

    [HttpGet("")]
    public IActionResult Index()
    {
        return View(_repository.GetAll());
    }

    [HttpGet("create")]
    public IActionResult Create()
    {
        return View(new Article());
    }

    [HttpPost("create")]
    [ValidateAntiForgeryToken]
    public IActionResult Create([Bind("Title,Author,Content")] Article article)
    {
        if (!ModelState.IsValid)
        {
            return View(article);
        }

        _repository.Add(article);

        return RedirectToAction(nameof(Index));
    }

    [HttpGet("{id:int}/edit")]
    public IActionResult Edit(int id)
    {
        var article = _repository.GetById(id);
        if (article is null)
        {
            return NotFound();
        }

        return View(article);
    }

    [HttpPost("{id:int}/edit")]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(int id, [Bind("Title,Author,Content")] Article article)
    {
        if (!ModelState.IsValid)
        {
            article.Id = id;
            return View(article);
        }

        var updated = _repository.Update(id, article);
        if (updated is null)
        {
            return NotFound();
        }

        return RedirectToAction(nameof(Index));
    }
}