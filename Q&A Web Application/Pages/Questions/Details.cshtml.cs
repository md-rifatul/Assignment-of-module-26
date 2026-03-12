using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using QAWebApp.Entities.Models;
using QAWebApp.BLL.Services.Interfaces;

namespace QAWebApp.Pages.Questions;

public class DetailsModel : PageModel
{
    private readonly IQuestionService _questionService;

    public DetailsModel(IQuestionService questionService)
    {
        _questionService = questionService;
    }

    public Question? Question { get; set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        Question = await _questionService.GetQuestionByIdAsync(id);

        if (Question == null)
        {
            return NotFound();
        }

        // Only count view once per browser session per question (using cookies)
        var viewedKey = $"viewed_q_{id}";
        if (!Request.Cookies.ContainsKey(viewedKey))
        {
            await _questionService.IncrementViewCountAsync(id);
            // Set cookie that expires when browser closes (session cookie)
            Response.Cookies.Append(viewedKey, "1", new CookieOptions
            {
                HttpOnly = true,
                SameSite = SameSiteMode.Strict,
                IsEssential = true
            });
        }

        return Page();
    }
}
