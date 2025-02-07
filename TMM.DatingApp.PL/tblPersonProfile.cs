using System;
using System.Collections.Generic;

namespace TMM.DatingApp.PL;

public partial class tblPersonProfile
{
    public int Id { get; set; }

    public int? UserId { get; set; }

    public string? FirstName { get; set; }

    public string? LastName { get; set; }

    public string? ProfilePicture { get; set; }

    public string? Email { get; set; }

    public string? Bio { get; set; }

    public virtual ICollection<tblMatch> tblMatchPersonId1Navigations { get; set; } = new List<tblMatch>();

    public virtual ICollection<tblMatch> tblMatchPersonId2Navigations { get; set; } = new List<tblMatch>();
}
