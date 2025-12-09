using DevChatServer.Models;

namespace DevChatServer.Services
{
    public interface IMessageService
    {
        IEnumerable<Message> GetMessages();
        void AddMessage(Message message);
    }

    public class MessageService : IMessageService
    {
        private readonly List<Message> _messages = new();

        public IEnumerable<Message> GetMessages()
        {
            return _messages;
        }

        public void AddMessage(Message message)
        {
            message.Id = _messages.Count + 1;
            message.Timestamp = DateTime.UtcNow;
            _messages.Add(message);
        }
    }
}