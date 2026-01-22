using AutoMapper;
using JsonSeedingDatasetsExam.DTOs;
using JsonSeedingDatasetsExam.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace JsonSeedingDatasetsExam.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PostsController : ControllerBase
{
    private readonly IPostRepository _postRepository;
    private readonly IMapper _mapper;
    private readonly ILogger<PostsController> _logger;

    public PostsController(IPostRepository postRepository, IMapper mapper, ILogger<PostsController> logger)
    {
        _postRepository = postRepository;
        _mapper = mapper;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<PostDetailDto>>> GetPosts()
    {
        try
        {
            var posts = await _postRepository.GetWithUserAsync();
            var postDtos = _mapper.Map<IEnumerable<PostDetailDto>>(posts);
            return Ok(postDtos);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error getting posts: {ex.Message}");
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<PostDetailDto>> GetPost(string id)
    {
        try
        {
            var post = await _postRepository.GetByIdAsync(id);
            if (post == null)
                return NotFound();

            var postDto = _mapper.Map<PostDetailDto>(post);
            return Ok(postDto);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error getting post: {ex.Message}");
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpGet("user/{userId}")]
    public async Task<ActionResult<IEnumerable<PostDto>>> GetPostsByUser(string userId)
    {
        try
        {
            var posts = await _postRepository.GetByUserIdAsync(userId);
            var postDtos = _mapper.Map<IEnumerable<PostDto>>(posts);
            return Ok(postDtos);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error getting posts by user: {ex.Message}");
            return StatusCode(500, "Internal server error");
        }
    }
}
