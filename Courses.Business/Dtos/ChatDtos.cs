namespace Courses.Business.Dtos;

public record ChatGroupItem(int Id, string Name, string LastMessage, DateTime? LastMessageAt, int UnreadCount);

public record ReactionSummary(string Reaction, int Count, List<string> UserIds);

public record ChatMessage(
    int Id, int GroupId, string SenderId, string SenderName, string Text, string Type,
    string? FileUrl, string? FileName, long? FileSize, DateTime SentAt, List<ReactionSummary> Reactions);

public record ChatMember(string UserId, string FullName, bool IsAdmin);

public record ChatPage(
    List<ChatGroupItem> Groups, ChatGroupItem? ActiveGroup, List<ChatMessage> Messages,
    List<ChatMember> Members, bool IsGroupAdmin);
