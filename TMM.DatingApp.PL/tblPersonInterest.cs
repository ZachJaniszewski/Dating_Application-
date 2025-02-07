using System;
using System.Collections.Generic;

namespace TMM.DatingApp.PL;

public partial class tblPersonInterest
{
    public int Id { get; set; }

    public int? PersonId { get; set; }

    public int? InterestId { get; set; }
}
