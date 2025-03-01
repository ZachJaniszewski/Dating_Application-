using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using TMM.DatingApp.BL.Models;

namespace TMM.DatingApp.BL.Test
{
    [TestClass]
    public class utFood
    {

        [TestMethod]
        public void LoadTest()
        {
            Assert.AreEqual(5, FoodManager.Load().Count);
        }

        [TestMethod]
        public void InsertTest()
        {
            int id = 0;
            int results = FoodManager.Insert("Tacos",
                                              ref id,
                                              true);
            Assert.AreEqual(6, id);
            Assert.AreEqual(1, results);
        }

        [TestMethod]
        public void InsertTest2()
        {
            int id = 0;
            Food food = new Food
            {
                Name = "Pizza"
            };

            int results = FoodManager.Insert(food, true);
            Assert.AreEqual(1, results);
        }

        [TestMethod]
        public void UpdateTest()
        {
            Food food = FoodManager.LoadById(3);
            food.Name = "Updated Food";
            int results = FoodManager.Update(food, true);
            Assert.AreNotEqual(0, results);
        }

        [TestMethod]
        public void DeleteTest()
        {
            int results = FoodManager.Delete(3, true);
            Assert.AreEqual(1, results);
        }

        [TestMethod]
        public void LoadByIdTest()
        {
            Food food = FoodManager.LoadById(1);
            Assert.IsNotNull(food);
            Assert.IsFalse(string.IsNullOrEmpty(food.Name));
        }
    }
}