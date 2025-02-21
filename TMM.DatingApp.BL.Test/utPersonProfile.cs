using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using TMM.DatingApp.BL.Models;
using TMM.DatingApp.PL;

namespace TMM.DatingApp.BL.Test
{
    [TestClass]
    public class utPersonProfile
    {
        [TestMethod]
        public void LoadTest()
        {
            Assert.AreEqual(5, PersonProfileManager.Load().Count);
        }

        [TestMethod]
        public void InsertTest()
        {
            int id = 0;
            int results = PersonProfileManager.Insert("James", "Smith", 1, "image here", "jsmith@gmail.com", "Here to find love", "Male", ref id, true);
            Assert.AreEqual(6, id);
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
                Bio = "Love traveling the world"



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