using System;
using System.Collections.Generic;

namespace TMM.DatingApp.PL;

public partial class tblMessage
{
    public int Id { get; set; }

    public int MatchId { get; set; }

    public int SenderId { get; set; }

    public string Message { get; set; } = null!;

    public bool IsRead { get; set; }

    public DateTime DateSent { get; set; }
}
