using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using TMM.DatingApp.BL.Models;

namespace TMM.DatingApp.BL.Test
{
    [TestClass]

    public class utLocation
    { 
            [TestMethod]
            public void LoadTest()
            {
                Assert.AreEqual(5, LocationManager.Load().Count);
            }

            [TestMethod]
            public void InsertTest()
            {
                int id = 0;
                int results = LocationManager.Insert("888 River Lane", "Milwaukee", "WI", "53219", "414-262-9076".Substring(0,8), 4, ref id, true);
                Assert.AreEqual(6, id);
                Assert.AreEqual(1, results);
            }


            [TestMethod]
            public void InsertTest2()
            {
                int id = 0;
                Location location = new Location
                {
                    Address = "3172 S. 88th St.",
                    City = "Chicago",
                    State = "IL",
                    Zip = "61786",
                    Phone = "212-415-5678".Substring(0, 8),
                    Rating = 5



                };

                int results = LocationManager.Insert(location, true);
                Assert.AreEqual(1, results);
            }

            [TestMethod]
            public void UpdateTest()
            {
                Location location = LocationManager.LoadById(3);
            location.Address = "123 Oklahoma Ave";
                int results = LocationManager.Update(location, true);
                Assert.AreNotEqual(0, results);
            }

            [TestMethod]
            public void DeleteTest()
            {
                int results = LocationManager.Delete(3, true);
                Assert.AreEqual(1, results);
            }
        }
    }