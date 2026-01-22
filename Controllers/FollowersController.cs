using AutoMapper;
using JsonSeedingDatasetsExam.DTOs;
using JsonSeedingDatasetsExam.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace JsonSeedingDatasetsExam.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FollowersController : ControllerBase
{
    private readonly IFollowerRepository _followerRepository;
    private readonly IMapper _mapper;
    private readonly ILogger<FollowersController> _logger;

    public FollowersController(IFollowerRepository followerRepository, IMapper mapper, ILogger<FollowersController> logger)
    {
        _followerRepository = followerRepository;
        _mapper = mapper;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<FollowerDetailDto>>> GetFollowers()
    {
        try
        {
            var followers = await _followerRepository.GetAllAsync();
            var followerDtos = _mapper.Map<IEnumerable<FollowerDetailDto>>(followers);
            return Ok(followerDtos);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error getting followers: {ex.Message}");
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<FollowerDetailDto>> GetFollower(string id)
    {
        try
        {
            var follower = await _followerRepository.GetByIdAsync(id);
            if (follower == null)
                return NotFound();

            var followerDto = _mapper.Map<FollowerDetailDto>(follower);
            return Ok(followerDto);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error getting follower: {ex.Message}");
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpGet("followers/{userId}")]
    public async Task<ActionResult<IEnumerable<FollowerDetailDto>>> GetUserFollowers(string userId)
    {
        try
        {
            var followers = await _followerRepository.GetFollowersAsync(userId);
            var followerDtos = _mapper.Map<IEnumerable<FollowerDetailDto>>(followers);
            return Ok(followerDtos);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error getting user followers: {ex.Message}");
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpGet("following/{userId}")]
    public async Task<ActionResult<IEnumerable<FollowerDetailDto>>> GetUserFollowing(string userId)
    {
        try
        {
            var following = await _followerRepository.GetFollowingAsync(userId);
            var followingDtos = _mapper.Map<IEnumerable<FollowerDetailDto>>(following);
            return Ok(followingDtos);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error getting user following: {ex.Message}");
            return StatusCode(500, "Internal server error");
        }
    }
}
