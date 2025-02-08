using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TMM.DatingApp.BL.Models
{
    public class Message
    {
        public int Id { get; set; }
        public int MatchId { get; set; }
        public int SenderId { get; set; }   
        public string Content { get; set; }
        public bool IsRead { get; set; }
        public DateTime DateSent { get; set; }

        public Match Match { get; set; }    

        public User Sender { get; set; }


    }
}
