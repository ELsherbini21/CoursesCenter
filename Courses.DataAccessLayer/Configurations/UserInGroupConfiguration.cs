using Courses.DataAccessLayer.Models.ChatModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Courses.DataAccessLayer.Configurations
{
    public class UserInGroupConfiguration : IEntityTypeConfiguration<UserInGroup>
    {
        public void Configure(EntityTypeBuilder<UserInGroup> builder)
        {
            builder.HasIndex(x => new { x.GroupId, x.AppUserId }).IsUnique();

            builder.HasOne(ug => ug.AppUser)
                .WithMany()
                .HasForeignKey(ug => ug.AppUserId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}