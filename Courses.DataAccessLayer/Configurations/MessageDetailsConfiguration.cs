using Courses.DataAccessLayer.Models.ChatModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Courses.DataAccessLayer.Configurations
{
    public class MessageDetailsConfiguration : IEntityTypeConfiguration<MessageDetails>
    {
        public void Configure(EntityTypeBuilder<MessageDetails> builder)
        {
            builder.HasOne(md => md.Receiver)
                .WithMany()
                .HasForeignKey(md => md.RecieverUserId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}