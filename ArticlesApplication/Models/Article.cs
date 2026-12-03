using System.ComponentModel.DataAnnotations;

namespace ArticlesApplication.Models;

public class Article
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Укажите заголовок.")]
    [StringLength(200, MinimumLength = 1, ErrorMessage = "Заголовок не должен быть длиннее 200 символов.")]
    [Display(Name = "Заголовок")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Укажите автора.")]
    [StringLength(100, MinimumLength = 1, ErrorMessage = "Имя автора не должно быть длиннее 100 символов.")]
    [Display(Name = "Автор")]
    public string Author { get; set; } = string.Empty;

    [Required(ErrorMessage = "Введите текст публикации.")]
    [StringLength(10000, MinimumLength = 1, ErrorMessage = "Текст публикации не должен быть длиннее 10000 символов.")]
    [Display(Name = "Текст")]
    public string Content { get; set; } = string.Empty;

    [Display(Name = "Создана")]
    public DateTime CreatedAt { get; set; }

    [Display(Name = "Изменена")]
    public DateTime UpdatedAt { get; set; }
}