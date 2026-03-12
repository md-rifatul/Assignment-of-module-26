using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using QAWebApp.BLL.DTOs;
using QAWebApp.BLL.Services.Interfaces;
using QAWebApp.DAL.Repositories;
using QAWebApp.Entities.Models;

namespace QAWebApp.BLL.Services.Implementations;

public class CommentService : ICommentService
{
    private readonly IGenericRepository<Comment> _commentRepository;
    private readonly ILogger<CommentService> _logger;

    public CommentService(IGenericRepository<Comment> commentRepository, ILogger<CommentService> logger)
    {
        _commentRepository = commentRepository;
        _logger = logger;
    }

    public async Task<(bool Success, string Message, Comment? Comment)> CreateCommentAsync(CommentCreateDto dto, int userId)
    {
        try
        {
            if (dto.QuestionId == null && dto.AnswerId == null)
            {
                return (false, "Comment must be associated with a question or answer", null);
            }

            var comment = new Comment
            {
                Body = dto.Body,
                UserId = userId,
                QuestionId = dto.QuestionId,
                AnswerId = dto.AnswerId,
                CreatedAt = DateTime.UtcNow
            };

            await _commentRepository.AddAsync(comment);
            await _commentRepository.SaveChangesAsync();

            _logger.LogInformation("Comment {CommentId} created by user {UserId}", comment.Id, userId);
            return (true, "Comment posted successfully", comment);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating comment");
            return (false, "An error occurred while posting the comment", null);
        }
    }

    public async Task<(bool Success, string Message)> UpdateCommentAsync(int commentId, CommentUpdateDto dto, int userId)
    {
        try
        {
            var comment = await _commentRepository.GetByIdAsync(commentId);

            if (comment == null)
            {
                return (false, "Comment not found");
            }

            if (comment.UserId != userId)
            {
                _logger.LogWarning("User {UserId} attempted to update comment {CommentId} owned by user {OwnerId}",
                    userId, commentId, comment.UserId);
                return (false, "You do not have permission to update this comment");
            }

            comment.Body = dto.Body;
            comment.UpdatedAt = DateTime.UtcNow;

            await _commentRepository.SaveChangesAsync();

            _logger.LogInformation("Comment {CommentId} updated by user {UserId}", commentId, userId);
            return (true, "Comment updated successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating comment {CommentId}", commentId);
            return (false, "An error occurred while updating the comment");
        }
    }

    public async Task<(bool Success, string Message)> DeleteCommentAsync(int commentId, int userId)
    {
        try
        {
            var comment = await _commentRepository.GetByIdAsync(commentId);

            if (comment == null)
            {
                return (false, "Comment not found");
            }

            if (comment.UserId != userId)
            {
                _logger.LogWarning("User {UserId} attempted to delete comment {CommentId} owned by user {OwnerId}",
                    userId, commentId, comment.UserId);
                return (false, "You do not have permission to delete this comment");
            }

            _commentRepository.Delete(comment);
            await _commentRepository.SaveChangesAsync();

            _logger.LogInformation("Comment {CommentId} deleted by user {UserId}", commentId, userId);
            return (true, "Comment deleted successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting comment {CommentId}", commentId);
            return (false, "An error occurred while deleting the comment");
        }
    }

    public async Task<List<Comment>> GetCommentsByQuestionIdAsync(int questionId)
    {
        try
        {
            return await _commentRepository.GetQueryable()
                .Include(c => c.User)
                .Where(c => c.QuestionId == questionId)
                .OrderBy(c => c.CreatedAt)
                .ToListAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving comments for question {QuestionId}", questionId);
            return new List<Comment>();
        }
    }

    public async Task<List<Comment>> GetCommentsByAnswerIdAsync(int answerId)
    {
        try
        {
            return await _commentRepository.GetQueryable()
                .Include(c => c.User)
                .Where(c => c.AnswerId == answerId)
                .OrderBy(c => c.CreatedAt)
                .ToListAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving comments for answer {AnswerId}", answerId);
            return new List<Comment>();
        }
    }
}
