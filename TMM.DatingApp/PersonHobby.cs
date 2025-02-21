using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TMM.DatingApp.BL.Models
{
    public class PersonHobby
    {
        public int Id { get; set; } 
        public int PersonId {  get; set; }
        public int HobbyId { get; set; }


    }
}
