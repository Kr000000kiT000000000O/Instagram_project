using AutoMapper;
using JsonSeedingDatasetsExam.DTOs;
using JsonSeedingDatasetsExam.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace JsonSeedingDatasetsExam.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MessagesController : ControllerBase
{
    private readonly IMessageRepository _messageRepository;
    private readonly IMapper _mapper;
    private readonly ILogger<MessagesController> _logger;

    public MessagesController(IMessageRepository messageRepository, IMapper mapper, ILogger<MessagesController> logger)
    {
        _messageRepository = messageRepository;
        _mapper = mapper;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<MessageDetailDto>>> GetMessages()
    {
        try
        {
            var messages = await _messageRepository.GetAllAsync();
            var messageDtos = _mapper.Map<IEnumerable<MessageDetailDto>>(messages);
            return Ok(messageDtos);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error getting messages: {ex.Message}");
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<MessageDetailDto>> GetMessage(string id)
    {
        try
        {
            var message = await _messageRepository.GetByIdAsync(id);
            if (message == null)
                return NotFound();

            var messageDto = _mapper.Map<MessageDetailDto>(message);
            return Ok(messageDto);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error getting message: {ex.Message}");
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpGet("sent/{senderId}")]
    public async Task<ActionResult<IEnumerable<MessageDto>>> GetSentMessages(string senderId)
    {
        try
        {
            var messages = await _messageRepository.GetBySenderIdAsync(senderId);
            var messageDtos = _mapper.Map<IEnumerable<MessageDto>>(messages);
            return Ok(messageDtos);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error getting sent messages: {ex.Message}");
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpGet("received/{receiverId}")]
    public async Task<ActionResult<IEnumerable<MessageDto>>> GetReceivedMessages(string receiverId)
    {
        try
        {
            var messages = await _messageRepository.GetByReceiverIdAsync(receiverId);
            var messageDtos = _mapper.Map<IEnumerable<MessageDto>>(messages);
            return Ok(messageDtos);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error getting received messages: {ex.Message}");
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpGet("conversation/{userId1}/{userId2}")]
    public async Task<ActionResult<IEnumerable<MessageDetailDto>>> GetConversation(string userId1, string userId2)
    {
        try
        {
            var messages = await _messageRepository.GetConversationAsync(userId1, userId2);
            var messageDtos = _mapper.Map<IEnumerable<MessageDetailDto>>(messages);
            return Ok(messageDtos);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error getting conversation: {ex.Message}");
            return StatusCode(500, "Internal server error");
        }
    }
}
