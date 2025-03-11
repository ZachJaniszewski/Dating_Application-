namespace TMM.DatingApp.BL.Models
{
    public class PersonInterest
    {
        public int Id { get; set; }
        public int PersonId { get; set; }
        public int InterestId { get; set; }

        public string InterestName { get; set; } = null!;
    }
}
