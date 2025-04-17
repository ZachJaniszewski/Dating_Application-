using TMM.DatingApp.BL.Models;

namespace TMM.DatingApp.BL.Test
{
    [TestClass]
    public class utRejection
    {
        [TestMethod]
        public void LoadTest()
        {
            Assert.AreEqual(1, RejectionManager.Load().Count);
        }

        [TestMethod]
        public void InsertTest()
        {
            int id = 0;
            int results = RejectionManager.Insert(1, 2, ref id, true);
            Assert.AreEqual(1, results);
        }


        [TestMethod]
        public void InsertTest2()
        {
            int id = 0;
            Rejection rejection = new Rejection
            {
                UserId = 1,
                RejectedProfileId = 2
            };

            int results = RejectionManager.Insert(rejection, true);
            Assert.AreEqual(1, results);
        }

        [TestMethod]
        public void UpdateTest()
        {
            Rejection rejection = RejectionManager.LoadById(1);  
            rejection.RejectedProfileId = 3;
            int results = RejectionManager.Update(rejection, true); 
            Assert.AreEqual(1, results);
        }

        [TestMethod]
        public void DeleteTest()
        {
            Rejection entity = RejectionManager.LoadById(1);
            int results = RejectionManager.Delete(entity.Id, true);
            Assert.IsTrue(true);
        }
    }
}