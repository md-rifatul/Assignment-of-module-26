using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using QAWebApp.BLL.Services.Interfaces;
using QAWebApp.DAL.Repositories;
using QAWebApp.Entities.Models;

namespace QAWebApp.BLL.Services.Implementations;

public class TagService : ITagService
{
    private readonly IGenericRepository<Tag> _tagRepository;
    private readonly ILogger<TagService> _logger;

    public TagService(IGenericRepository<Tag> tagRepository, ILogger<TagService> logger)
    {
        _tagRepository = tagRepository;
        _logger = logger;
    }

    public async Task<List<Tag>> GetOrCreateTagsAsync(string tagsString)
    {
        try
        {
            var tagNames = tagsString.Split(',')
                .Select(t => t.Trim().ToLower())
                .Where(t => !string.IsNullOrWhiteSpace(t))
                .Distinct()
                .ToList();

            var tags = new List<Tag>();

            foreach (var tagName in tagNames)
            {
                var existingTag = await _tagRepository.GetQueryable()
                    .FirstOrDefaultAsync(t => t.Name == tagName);

                if (existingTag != null)
                {
                    tags.Add(existingTag);
                }
                else
                {
                    var newTag = new Tag
                    {
                        Name = tagName,
                        CreatedAt = DateTime.UtcNow
                    };
                    await _tagRepository.AddAsync(newTag);
                    await _tagRepository.SaveChangesAsync();
                    tags.Add(newTag);
                    _logger.LogInformation("New tag created: {TagName}", tagName);
                }
            }

            return tags;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting or creating tags");
            return new List<Tag>();
        }
    }

    public async Task<List<Tag>> GetAllTagsAsync()
    {
        try
        {
            return await _tagRepository.GetQueryable()
                .OrderBy(t => t.Name)
                .ToListAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving all tags");
            return new List<Tag>();
        }
    }

    public async Task<List<Tag>> GetPopularTagsAsync(int count = 10)
    {
        try
        {
            return await _tagRepository.GetQueryable()
                .Include(t => t.Questions)
                .OrderByDescending(t => t.Questions.Count)
                .Take(count)
                .ToListAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving popular tags");
            return new List<Tag>();
        }
    }
}
