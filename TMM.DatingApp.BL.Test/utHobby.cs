using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using TMM.DatingApp.BL.Models;

namespace TMM.DatingApp.BL.Test
{
    [TestClass]
    public class utHobby
    {
        [TestMethod]
        public void LoadTest()
        {
            Assert.AreEqual(5, HobbyManager.Load().Count);
        }

        [TestMethod]
        public void InsertTest()
        {
            int id = 0;
            int results = HobbyManager.Insert("Collecting",
                                              ref id,
                                              true);
            Assert.AreEqual(6, id);
            Assert.AreEqual(1, results);
        }

        [TestMethod]
        public void InsertTest2()
        {
            int id = 0;
            Hobby hobby = new Hobby
            {
                Name = "Skydiving"
            };

            int results = HobbyManager.Insert(hobby, true);
            Assert.AreEqual(1, results);
        }

        [TestMethod]
        public void UpdateTest()
        {
            Hobby hobby = HobbyManager.LoadById(3);
            hobby.Name = "Updated Hobby";
            int results = HobbyManager.Update(hobby, true);
            Assert.AreNotEqual(0, results);
        }

        [TestMethod]
        public void DeleteTest()
        {
            int results = HobbyManager.Delete(3, true);
            Assert.AreEqual(1, results);
        }

        [TestMethod]
        public void LoadByIdTest()
        {
            Hobby hobby = HobbyManager.LoadById(1);
            Assert.IsNotNull(hobby);
            Assert.IsFalse(string.IsNullOrEmpty(hobby.Name));
        }
    }
}