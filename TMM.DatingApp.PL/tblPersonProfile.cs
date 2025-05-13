using System;
using System.Collections.Generic;

namespace TMM.DatingApp.PL;

public partial class tblPersonProfile
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string? ProfilePicture { get; set; }

    public string Email { get; set; } = null!;

    public string Bio { get; set; } = null!;

    public int Age { get; set; }

    public string Gender { get; set; } = null!;

    public DateTime Birthday { get; set; }

    public double? HomeLatitude { get; set; }

    public double? HomeLongitude { get; set; }

    public string? HomeLocationName { get; set; }

    public string? JobTitle { get; set; }
}
