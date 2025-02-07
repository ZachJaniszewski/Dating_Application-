using System;
using System.Collections.Generic;

namespace TMM.DatingApp.PL;

public partial class tblLocation
{
    public int Id { get; set; }

    public string? Address { get; set; }

    public string? City { get; set; }

    public string? State { get; set; }

    public string? Zip { get; set; }

    public string? Phone { get; set; }

    public int? Rating { get; set; }

    public virtual ICollection<tblMatch> tblMatches { get; set; } = new List<tblMatch>();
}
