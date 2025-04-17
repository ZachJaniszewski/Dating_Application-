using System;
using System.Collections.Generic;

namespace TMM.DatingApp.PL;

public partial class tblRejection
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public int RejectedProfileId { get; set; }
}
