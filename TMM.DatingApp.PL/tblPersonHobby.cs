using System;
using System.Collections.Generic;

namespace TMM.DatingApp.PL;

public partial class tblPersonHobby
{
    public int Id { get; set; }

    public int? PersonId { get; set; }

    public int? HobbyId { get; set; }
}
