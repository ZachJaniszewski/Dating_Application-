namespace TMM.DatingApp.UI.ViewModels
{
    public class MapWithMatchesViewModel
    {
        //List that holds all of the potential matches
        public List<NearbyMatchViewModel> Matches { get; set; } = new List<NearbyMatchViewModel>();
        public double UserLatitude { get; set; }
        public double UserLongitude { get; set; }
        public double? HomeLatitude { get; set; }
        public double? HomeLongitude { get; set; }
        public bool HasHomeLocation => HomeLatitude.HasValue && HomeLongitude.HasValue;

        // Check whether the user is using their home location 
        public bool UseHomeLocation { get; set; }
        public int Radius { get; set; } = 25;

        //track whether the user has set their location
        public bool LocationSet { get; set; } = false;
    }
}
