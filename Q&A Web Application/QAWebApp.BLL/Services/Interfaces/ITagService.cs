using QAWebApp.Entities.Models;

namespace QAWebApp.BLL.Services.Interfaces;

public interface ITagService
{
    Task<List<Tag>> GetOrCreateTagsAsync(string tagsString);
    Task<List<Tag>> GetAllTagsAsync();
    Task<List<Tag>> GetPopularTagsAsync(int count = 10);
}
