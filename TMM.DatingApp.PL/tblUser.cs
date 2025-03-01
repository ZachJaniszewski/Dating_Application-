using System;
using System.Collections.Generic;

namespace TMM.DatingApp.PL;

public partial class tblUser
{
    public int Id { get; set; }

    public string UserName { get; set; } = null!;

    public string Password { get; set; } = null!;
}
