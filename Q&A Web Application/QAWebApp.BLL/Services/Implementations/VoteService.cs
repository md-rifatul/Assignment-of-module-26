using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using QAWebApp.BLL.DTOs;
using QAWebApp.BLL.Services.Interfaces;
using QAWebApp.DAL.Repositories;
using QAWebApp.Entities.Models;

namespace QAWebApp.BLL.Services.Implementations;

public class VoteService : IVoteService
{
    private readonly IGenericRepository<Vote> _voteRepository;
    private readonly IGenericRepository<Question> _questionRepository;
    private readonly IGenericRepository<Answer> _answerRepository;
    private readonly ILogger<VoteService> _logger;

    public VoteService(
        IGenericRepository<Vote> voteRepository,
        IGenericRepository<Question> questionRepository,
        IGenericRepository<Answer> answerRepository,
        ILogger<VoteService> logger)
    {
        _voteRepository = voteRepository;
        _questionRepository = questionRepository;
        _answerRepository = answerRepository;
        _logger = logger;
    }

    public async Task<(bool Success, string Message)> VoteAsync(VoteDto dto, int userId)
    {
        try
        {
            if (dto.QuestionId == null && dto.AnswerId == null)
            {
                return (false, "Vote must be associated with a question or answer");
            }

            // Check if user already voted
            var existingVote = await _voteRepository.GetQueryable()
                .FirstOrDefaultAsync(v => v.UserId == userId &&
                    v.QuestionId == dto.QuestionId &&
                    v.AnswerId == dto.AnswerId);

            if (existingVote != null)
            {
                // If same vote type, do nothing — user already voted this way
                if (existingVote.Type == dto.Type)
                {
                    return (true, "You have already voted");
                }
                else
                {
                    // Opposite vote type — remove the existing vote (back to 0)
                    _voteRepository.Delete(existingVote);
                    await UpdateVoteCount(dto.QuestionId, dto.AnswerId, -(int)existingVote.Type);
                    await _voteRepository.SaveChangesAsync();
                    _logger.LogInformation("Vote removed by user {UserId}", userId);
                    return (true, "Vote removed");
                }
            }

            // Create new vote
            var vote = new Vote
            {
                Type = dto.Type,
                UserId = userId,
                QuestionId = dto.QuestionId,
                AnswerId = dto.AnswerId,
                CreatedAt = DateTime.UtcNow
            };

            await _voteRepository.AddAsync(vote);
            await UpdateVoteCount(dto.QuestionId, dto.AnswerId, (int)dto.Type);
            await _voteRepository.SaveChangesAsync();

            _logger.LogInformation("Vote created by user {UserId}", userId);
            return (true, "Vote recorded successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing vote");
            return (false, "An error occurred while processing the vote");
        }
    }

    public async Task<int> GetVoteCountAsync(int? questionId, int? answerId)
    {
        try
        {
            if (questionId.HasValue)
            {
                var question = await _questionRepository.GetByIdAsync(questionId.Value);
                return question?.VoteCount ?? 0;
            }

            if (answerId.HasValue)
            {
                var answer = await _answerRepository.GetByIdAsync(answerId.Value);
                return answer?.VoteCount ?? 0;
            }

            return 0;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting vote count");
            return 0;
        }
    }

    public async Task<bool> HasUserVotedAsync(int userId, int? questionId, int? answerId)
    {
        try
        {
            var votes = await _voteRepository.FindAsync(v => v.UserId == userId &&
                    v.QuestionId == questionId &&
                    v.AnswerId == answerId);
            return votes.Any();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking user vote");
            return false;
        }
    }

    private async Task UpdateVoteCount(int? questionId, int? answerId, int delta)
    {
        if (questionId.HasValue)
        {
            var question = await _questionRepository.GetByIdAsync(questionId.Value);
            if (question != null)
            {
                question.VoteCount += delta;
            }
        }

        if (answerId.HasValue)
        {
            var answer = await _answerRepository.GetByIdAsync(answerId.Value);
            if (answer != null)
            {
                answer.VoteCount += delta;
            }
        }
    }
}
