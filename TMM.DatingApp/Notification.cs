namespace TMM.DatingApp.BL.Models
{
    public class Notification
    {
        public int Id { get; set; }
        public string Type { get; set; }
        public int SenderId { get; set; }
        public int ReceiverId { get; set; }
        public DateTime DateSent { get; set; }
    }
}
