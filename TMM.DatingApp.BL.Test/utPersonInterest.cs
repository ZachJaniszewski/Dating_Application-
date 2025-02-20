using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using TMM.DatingApp.BL.Models;

namespace TMM.DatingApp.BL.Test
{
    [TestClass]
    public class utPersonInterest
    {
        [TestMethod]
        public void LoadTest()
        {
            Assert.AreEqual(5, PersonInterestManager.Load().Count);
        }

        [TestMethod]
        public void InsertTest()
        {
            int id = 0;
            int results = PersonInterestManager.Insert(1,2, ref id, true);
            Assert.AreEqual(6, id);
            Assert.AreEqual(1, results);
        }


        [TestMethod]
        public void InsertTest2()
        {
            int id = 0;
            PersonInterest personInterest = new PersonInterest
            {
                PersonId = 2,
                InterestId = 5

            };

            int results = PersonInterestManager.Insert(personInterest, true);
            Assert.AreEqual(1, results);
        }

        [TestMethod]

        public void LoadByPersonIdTest()
        {
            List<PersonInterest> interests = PersonInterestManager.LoadByPersonId(1);
            Assert.IsTrue(interests.Count > 0);
            Assert.AreEqual(1, interests[0].PersonId);
        }

    

        [TestMethod]
        public void DeleteTest()
        {
            int results = PersonInterestManager.Delete(3, true);
            Assert.AreEqual(1, results);
        }
    }
}