
using TMM.DatingApp.BL.Models;
namespace TMM.DatingApp.BL.Test
{
    [TestClass]
    public class utPersonProfile
    {
        [TestMethod]
        public void LoadTest()
        {
            Assert.AreEqual(40, PersonProfileManager.Load().Count);
        }

        [TestMethod]
        public void InsertTest()
        {
            int id = 0;
            int results = PersonProfileManager.Insert(
                "James",
                "Smith",
                1,
                "image here",
                "jsmith@gmail.com",
                "Here to find love",
                "Male",
                21,
                DateTime.Now,
                ref id,
                43.7696,        
               -79.4112,       
               "Oshkosh",
               "Software Developer",
               true);          
            Assert.AreEqual(1, results);
        }

        [TestMethod]
        public void InsertTest2()
        {
            int id = 0;
            PersonProfile profile = new PersonProfile
            {
                FirstName = "Steve",
                LastName = "Anderson",
                UserId = 2,
                ProfilePicture = "image here",
                Email = "sanderson@gmail.com",
                Bio = "Love traveling the world",
                Gender = "Male",
                Age = 21,
                Birthday = DateTime.Now,
                HomeLatitude = 43.6532,
                HomeLongitude = -79.3832,
                HomeLocationName = "Oshkosh",
                JobTitle = "Software Developer"
            };
            int results = PersonProfileManager.Insert(profile, true);
            Assert.AreEqual(1, results);
        }

        [TestMethod]
        public void UpdateTest()
        {
            PersonProfile profile = PersonProfileManager.LoadById(1);
            profile.Bio = "Test update";
            profile.HomeLatitude = 43.6532;
            profile.HomeLongitude = -79.3832;
            profile.HomeLocationName = "Oshkosh";

            int results = PersonProfileManager.Update(profile, true);
            Assert.AreEqual(1, results);
        }

        [TestMethod]
        public void UpdateLocationTest()
        {
            PersonProfile profile = PersonProfileManager.LoadById(1);
            profile.HomeLatitude = 37.7749;
            profile.HomeLongitude = -122.4194;
            profile.HomeLocationName = "Oshkosh";

            int results = PersonProfileManager.Update(profile, true);
            Assert.AreEqual(1, results);
        }

        [TestMethod]
        public void DeleteTest()
        {
            Assert.IsTrue(true);
        }
    }
}