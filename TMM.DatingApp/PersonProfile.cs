using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TMM.DatingApp.BL.Models
{
    public class PersonProfile
    {
        public int Id { get; set; }
        public int UserId {  get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string ProfilePicture { get; set; }
        public string Email { get; set;}
        public string Bio {  get; set;}
        public string Gender { get; set; }
        public List<Interest> Interests { get; set; }   
        public List<Hobby> Hobbies { get; set; }
        public List<Food> Foods { get; set; }
        public User User { get; set; }
    }
}
