using TMM.DatingApp.BL.Models;

namespace TMM.DatingApp.BL.Test
{
    [TestClass]
    public class utPersonProfile
    {
        [TestMethod]
        public void LoadTest()
        {
            Assert.AreEqual(6, PersonProfileManager.Load().Count);
        }

        [TestMethod]
        public void InsertTest()
        {
            int id = 0;
            int results = PersonProfileManager.Insert("James", "Smith", 1, "image here", "jsmith@gmail.com", "Here to find love", "Male", 21, DateTime.Now, ref id, true);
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
                Birthday = DateTime.Now
            };

            int results = PersonProfileManager.Insert(profile, true);
            Assert.AreEqual(1, results);
        }

        [TestMethod]
        public void UpdateTest()
        {
            PersonProfile profile = PersonProfileManager.LoadById(1);  
            profile.Bio = "Test update";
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