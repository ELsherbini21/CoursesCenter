using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Courses.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class REfactorAppDbContextFile : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FileAttachment_Messages_MessageId",
                table: "FileAttachment");

            migrationBuilder.DropForeignKey(
                name: "FK_MessageReaction_AspNetUsers_UserId",
                table: "MessageReaction");

            migrationBuilder.DropForeignKey(
                name: "FK_MessageReaction_Messages_MessageId",
                table: "MessageReaction");

            migrationBuilder.DropForeignKey(
                name: "FK_Messages_Group_GroupId",
                table: "Messages");

            migrationBuilder.DropForeignKey(
                name: "FK_UserInGroups_Group_GroupId",
                table: "UserInGroups");

            migrationBuilder.DropPrimaryKey(
                name: "PK_MessageReaction",
                table: "MessageReaction");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Group",
                table: "Group");

            migrationBuilder.DropPrimaryKey(
                name: "PK_FileAttachment",
                table: "FileAttachment");

            migrationBuilder.RenameTable(
                name: "MessageReaction",
                newName: "MessageReactions");

            migrationBuilder.RenameTable(
                name: "Group",
                newName: "Groups");

            migrationBuilder.RenameTable(
                name: "FileAttachment",
                newName: "FileAttachments");

            migrationBuilder.RenameIndex(
                name: "IX_MessageReaction_UserId",
                table: "MessageReactions",
                newName: "IX_MessageReactions_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_MessageReaction_MessageId",
                table: "MessageReactions",
                newName: "IX_MessageReactions_MessageId");

            migrationBuilder.RenameIndex(
                name: "IX_FileAttachment_MessageId",
                table: "FileAttachments",
                newName: "IX_FileAttachments_MessageId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_MessageReactions",
                table: "MessageReactions",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Groups",
                table: "Groups",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_FileAttachments",
                table: "FileAttachments",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_FileAttachments_Messages_MessageId",
                table: "FileAttachments",
                column: "MessageId",
                principalTable: "Messages",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_MessageReactions_AspNetUsers_UserId",
                table: "MessageReactions",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_MessageReactions_Messages_MessageId",
                table: "MessageReactions",
                column: "MessageId",
                principalTable: "Messages",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Messages_Groups_GroupId",
                table: "Messages",
                column: "GroupId",
                principalTable: "Groups",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_UserInGroups_Groups_GroupId",
                table: "UserInGroups",
                column: "GroupId",
                principalTable: "Groups",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FileAttachments_Messages_MessageId",
                table: "FileAttachments");

            migrationBuilder.DropForeignKey(
                name: "FK_MessageReactions_AspNetUsers_UserId",
                table: "MessageReactions");

            migrationBuilder.DropForeignKey(
                name: "FK_MessageReactions_Messages_MessageId",
                table: "MessageReactions");

            migrationBuilder.DropForeignKey(
                name: "FK_Messages_Groups_GroupId",
                table: "Messages");

            migrationBuilder.DropForeignKey(
                name: "FK_UserInGroups_Groups_GroupId",
                table: "UserInGroups");

            migrationBuilder.DropPrimaryKey(
                name: "PK_MessageReactions",
                table: "MessageReactions");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Groups",
                table: "Groups");

            migrationBuilder.DropPrimaryKey(
                name: "PK_FileAttachments",
                table: "FileAttachments");

            migrationBuilder.RenameTable(
                name: "MessageReactions",
                newName: "MessageReaction");

            migrationBuilder.RenameTable(
                name: "Groups",
                newName: "Group");

            migrationBuilder.RenameTable(
                name: "FileAttachments",
                newName: "FileAttachment");

            migrationBuilder.RenameIndex(
                name: "IX_MessageReactions_UserId",
                table: "MessageReaction",
                newName: "IX_MessageReaction_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_MessageReactions_MessageId",
                table: "MessageReaction",
                newName: "IX_MessageReaction_MessageId");

            migrationBuilder.RenameIndex(
                name: "IX_FileAttachments_MessageId",
                table: "FileAttachment",
                newName: "IX_FileAttachment_MessageId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_MessageReaction",
                table: "MessageReaction",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Group",
                table: "Group",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_FileAttachment",
                table: "FileAttachment",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_FileAttachment_Messages_MessageId",
                table: "FileAttachment",
                column: "MessageId",
                principalTable: "Messages",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_MessageReaction_AspNetUsers_UserId",
                table: "MessageReaction",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_MessageReaction_Messages_MessageId",
                table: "MessageReaction",
                column: "MessageId",
                principalTable: "Messages",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Messages_Group_GroupId",
                table: "Messages",
                column: "GroupId",
                principalTable: "Group",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_UserInGroups_Group_GroupId",
                table: "UserInGroups",
                column: "GroupId",
                principalTable: "Group",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
