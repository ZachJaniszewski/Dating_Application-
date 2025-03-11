namespace TMM.DatingApp.BL.Models
{
    public class Match
    {
        public int Id {  get; set; }
        public int PersonId1 { get; set; }
        public int PersonId2 { get; set;}
        public int LocationId { get; set; }
        public bool IsActive { get; set; }

        public string Person1FullName { get { return Person1.FirstName + " " + Person1.LastName; } }
        public string Person2FullName { get { return Person2.FirstName + " " + Person2.LastName; } }

        public PersonProfile Person1 {  get; set; } = null!;
        public PersonProfile Person2 { get; set; } = null!;
        public Location PersonLocation { get; set; } = null!;
    }
}
