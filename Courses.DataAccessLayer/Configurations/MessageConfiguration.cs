using Courses.DataAccessLayer.Models.ChatModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Courses.DataAccessLayer.Configurations
{
    public class MessageConfiguration : IEntityTypeConfiguration<Message>
    {
        public void Configure(EntityTypeBuilder<Message> builder)
        {
            builder.HasQueryFilter(m => !m.IsDeleted);

            builder.HasOne(m => m.Sender)
                .WithMany()
                .HasForeignKey(m => m.SendUserId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasMany(m => m.Reactions)
                .WithOne(r => r.Message)
                .HasForeignKey(r => r.MessageId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(m => m.MessageDetails)
                .WithOne(md => md.Message)
                .HasForeignKey(md => md.MessageId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}