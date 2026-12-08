using Courses.DataAccessLayer.Models.ChatModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Courses.DataAccessLayer.Configurations
{
    public class UserConnectionIdConfiguration : IEntityTypeConfiguration<UserConnectionId>
    {
        public void Configure(EntityTypeBuilder<UserConnectionId> builder)
        {
            builder.HasOne(uc => uc.AppUser)
                .WithMany()
                .HasForeignKey(uc => uc.AppUserId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}