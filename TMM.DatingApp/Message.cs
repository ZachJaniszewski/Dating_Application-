namespace TMM.DatingApp.BL.Models
{
    public class Message
    {
        public int Id { get; set; }
        public int MatchId { get; set; }
        public int SenderId { get; set; }   
        public string Content { get; set; } = null!;
        public bool IsRead { get; set; }
        public DateTime DateSent { get; set; }

        //public string SenderName { get { return SenderProfile.FirstName + " " + SenderProfile.LastName; } }
        //public Match Match { get; set; } = null!;
        //public PersonProfile SenderProfile { get; set; } = null!;
    }
}
