using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TMM.DatingApp.BL.Models
{
    public class Location
    {
        public int Id { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public string State {  get; set; }
        public string Zip {  get; set; }
        public string Phone { get; set; }
        public int Rating { get; set; }


    }
}
