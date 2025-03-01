using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using TMM.DatingApp.BL.Models;

namespace TMM.DatingApp.BL.Test
{
    [TestClass]
    public class utMatch
    {
        [TestMethod]
        public void LoadTest()
        {
            Assert.AreEqual(5, MatchManager.Load().Count);
        }

        [TestMethod]
        public void InsertTest()
        {
            int id = 0;
            int results = MatchManager.Insert(1, 2, 3, ref id, true);
            Assert.AreEqual(6, id);
            Assert.AreEqual(1, results);
        }


        [TestMethod]
        public void InsertTest2()
        {
            int id = 0;
            Match match = new Match
            {
                PersonId1 = 2,
                PersonId2 = 3,
                LocationId = 1,
                IsActive = true
            };


            int results = MatchManager.Insert(match, true);
            Assert.AreEqual(1, results);
        }

        [TestMethod]
        public void UpdateTest()
        {
            Match match = MatchManager.LoadById(3);
            match.IsActive = false;
            match.LocationId = 1;
            int results = MatchManager.Update(match, true);
            Assert.AreNotEqual(0, results);
        }



        [TestMethod]
        public void DeleteTest()
        {
            int results = MatchManager.Delete(3, true);
            Assert.AreEqual(1, results);
        }

        [TestMethod]
        public void LoadByIdTest()
        {
            Match match = MatchManager.LoadById(1);
            Assert.IsNotNull(match);
            Assert.IsTrue(match.PersonId1 > 0);
            Assert.IsTrue(match.PersonId2 > 0);
            Assert.IsTrue(match.LocationId > 0);
        }
    }
}
