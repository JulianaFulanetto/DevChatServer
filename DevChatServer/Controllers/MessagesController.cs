using DevChatServer.Models;
using DevChatServer.Services;
using Microsoft.AspNetCore.Mvc;

namespace DevChatServer.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MessagesController : ControllerBase
    {
        private readonly IMessageService _messageService;

        public MessagesController(IMessageService messageService)
        {
            _messageService = messageService;
        }

        [HttpGet]
        public IActionResult GetMessages()
        {
            var messages = _messageService.GetMessages();
            return Ok(messages);
        }

        [HttpPost]
        public IActionResult AddMessage([FromBody] Message message)
        {
            _messageService.AddMessage(message);
            return Ok();
        }
    }
}