namespace TMM.DatingApp.BL.Models
{
    public class Match
    {
        public int Id {  get; set; }
        public int PersonId1 { get; set; }
        public int PersonId2 { get; set;}

        public int LocationId { get; set; }

        public bool IsActive { get; set; }



        public string Person1FullName { get; set; }
        public string Person2FullName { get; set; }
        public string Person1Gender { get; set; }
        public string Person2Gender { get; set; }

        public PersonProfile Person1 {  get; set; }
        public PersonProfile Person2 { get; set; }
        public Location PersonLocation { get; set; }
        public List <Message> Messages { get; set; }


    }
}
