using System.ComponentModel;

namespace TMM.DatingApp
{
    public class User
    {
        public int Id { get; set; }

        [DisplayName("User Name")]
        public string UserName { get; set; }

        public string Password { get; set; }
    }
}
