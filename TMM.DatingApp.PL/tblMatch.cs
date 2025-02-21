using System;
using System.Collections.Generic;

namespace TMM.DatingApp.PL;

public partial class tblMatch
{
    public int Id { get; set; }

    public int? PersonId1 { get; set; }

    public int? PersonId2 { get; set; }

    public int? LocationId { get; set; }

    public bool? IsActive { get; set; }
}
