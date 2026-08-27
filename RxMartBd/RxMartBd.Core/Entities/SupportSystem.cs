using System;
using System.Collections.Generic;
using System.Text;

namespace RxMartBd.Core.Entities
{
    public class SupportMessage : BaseEntity
    {
        public int UserId { get; set; }
        public string Subject { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public bool IsRead { get; set; } = false;
        public bool IsReplied { get; set; } = false;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation Properties
        public User User { get; set; } = null!;
        public ICollection<MessageReply> Replies { get; set; } = new List<MessageReply>();
    }

    public class MessageReply : BaseEntity
    {
        public int SupportMessageId { get; set; }
        public string ReplyBody { get; set; } = string.Empty;
        public DateTime SentAt { get; set; } = DateTime.UtcNow;

        // Navigation Property
        public SupportMessage SupportMessage { get; set; } = null!;
    }
}