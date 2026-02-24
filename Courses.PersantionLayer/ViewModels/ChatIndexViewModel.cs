namespace Dummy.PersentLayer.Models
{
    public class ChatIndexViewModel
    {
        public int ActiveGroupId { get; set; }
        public string? ActiveGroupName { get; set; }
        public string? ActiveGroupImage { get; set; }
        public List<GroupViewModel> AvailableGroups { get; set; } = new();
        public List<MessageViewModel> Messages { get; set; } = new();
        public List<MemberViewModel> Members { get; set; } = new();
        public StatisticsViewModel? GroupStatistics { get; set; }
        public int MaxFileSizeMB { get; set; } = 50;



    }
}
