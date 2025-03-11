namespace TMM.DatingApp.BL.Models
{
    public class PersonHobby
    {
        public int Id { get; set; } 
        public int PersonId {  get; set; }
        public int HobbyId { get; set; }

        public string HobbyName { get; set; } = null!;

    }
}
