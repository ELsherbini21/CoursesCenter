using Courses.DataAccess.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Courses.DataAccess.Configurations;

public class ChatConfiguration :
    IEntityTypeConfiguration<Group>,
    IEntityTypeConfiguration<UserInGroup>,
    IEntityTypeConfiguration<Message>,
    IEntityTypeConfiguration<MessageDetails>,
    IEntityTypeConfiguration<MessageReaction>
{
    public void Configure(EntityTypeBuilder<Group> builder)
    {
        builder.Property(g => g.Name).HasMaxLength(100);
        builder.Property(g => g.Description).HasMaxLength(500);
        builder.HasOne(g => g.CreatedBy).WithMany().HasForeignKey(g => g.CreatedByUserId)
            .OnDelete(DeleteBehavior.NoAction);
        builder.HasOne(g => g.Teacher).WithMany().HasForeignKey(g => g.TeacherId)
            .OnDelete(DeleteBehavior.NoAction);
    }

    public void Configure(EntityTypeBuilder<UserInGroup> builder)
    {
        builder.HasIndex(x => new { x.GroupId, x.AppUserId }).IsUnique();
        builder.HasOne(ug => ug.Group).WithMany(g => g.Members).HasForeignKey(ug => ug.GroupId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(ug => ug.AppUser).WithMany().HasForeignKey(ug => ug.AppUserId)
            .OnDelete(DeleteBehavior.NoAction);
    }

    public void Configure(EntityTypeBuilder<Message> builder)
    {
        builder.Property(m => m.Text).HasMaxLength(2000);
        builder.HasQueryFilter(m => !m.IsDeleted);
        builder.HasOne(m => m.Group).WithMany(g => g.Messages).HasForeignKey(m => m.GroupId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(m => m.Sender).WithMany().HasForeignKey(m => m.SenderId)
            .OnDelete(DeleteBehavior.NoAction);
        builder.HasOne(m => m.DeletedBy).WithMany().HasForeignKey(m => m.DeletedByUserId)
            .OnDelete(DeleteBehavior.NoAction);
    }

    // The two filters below match the Message filter, so a deleted message hides its receipts and reactions too.
    public void Configure(EntityTypeBuilder<MessageDetails> builder)
    {
        builder.HasQueryFilter(d => !d.Message.IsDeleted);
        builder.HasOne(d => d.Message).WithMany(m => m.Details).HasForeignKey(d => d.MessageId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(d => d.Receiver).WithMany().HasForeignKey(d => d.ReceiverUserId)
            .OnDelete(DeleteBehavior.NoAction);
    }

    public void Configure(EntityTypeBuilder<MessageReaction> builder)
    {
        builder.Property(r => r.Reaction).HasMaxLength(16);
        builder.HasIndex(r => new { r.MessageId, r.UserId }).IsUnique();
        builder.HasQueryFilter(r => !r.Message.IsDeleted);
        builder.HasOne(r => r.Message).WithMany(m => m.Reactions).HasForeignKey(r => r.MessageId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(r => r.User).WithMany().HasForeignKey(r => r.UserId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}
