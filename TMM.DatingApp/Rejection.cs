namespace TMM.DatingApp.BL.Models
{
    public class Rejection
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int RejectedProfileId { get; set; }
    }
}
