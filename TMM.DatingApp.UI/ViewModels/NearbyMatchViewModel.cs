using TMM.DatingApp.BL;
using TMM.DatingApp.BL.Models;

namespace TMM.DatingApp.UI.ViewModels
{
    public class NearbyMatchViewModel
    {
        public PersonProfile Profile { get; set; }
        public double Distance { get; set; }

        public double TempLatitude { get; set; }
        public double TempLongitude { get; set; }

        public string DisplayDistance => $"{Math.Round(Distance, 1)} miles away";

    }
}
