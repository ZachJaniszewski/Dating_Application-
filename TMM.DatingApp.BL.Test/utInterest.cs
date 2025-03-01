using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using TMM.DatingApp.BL.Models;

namespace TMM.DatingApp.BL.Test
{
    [TestClass]
    public class utInterest
    {
        [TestMethod]
        public void LoadTest()
        {
            Assert.AreEqual(5, InterestManager.Load().Count);
        }

        [TestMethod]
        public void InsertTest()
        {
            int id = 0;
            int results = InterestManager.Insert("Shopping",
                                              ref id,
                                              true);
            Assert.AreEqual(6, id);
            Assert.AreEqual(1, results);
        }

        [TestMethod]
        public void InsertTest2()
        {
            int id = 0;
            Interest interest = new Interest
            {
                Name = "Painting"
            };

            int results = InterestManager.Insert(interest, true);
            Assert.AreEqual(1, results);
        }

        [TestMethod]
        public void UpdateTest()
        {
            Interest interest = InterestManager.LoadById(3);
            interest.Name = "Updated Interest";
            int results = InterestManager.Update(interest, true);
            Assert.AreNotEqual(0, results);
        }

        [TestMethod]
        public void DeleteTest()
        {
            int results = InterestManager.Delete(3, true);
            Assert.AreEqual(1, results);
        }

        [TestMethod]
        public void LoadByIdTest()
        {
            Interest interest = InterestManager.LoadById(1);
            Assert.IsNotNull(interest);
            Assert.IsFalse(string.IsNullOrEmpty(interest.Name));
        }
    }
}
