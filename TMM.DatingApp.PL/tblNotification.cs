using System;
using System.Collections.Generic;

namespace TMM.DatingApp.PL;

public partial class tblNotification
{
    public int Id { get; set; }

    public string Type { get; set; } = null!;

    public int SenderId { get; set; }

    public int RecieverId { get; set; }

    public DateTime DateSent { get; set; }
}
