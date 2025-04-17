using TMM.DatingApp.BL.Models;

namespace TMM.DatingApp.BL.Test
{
    [TestClass]
    public class utNotification
    {
        [TestMethod]
        public void LoadTest()
        {
            Assert.AreEqual(6, NotificationManager.Load().Count);
        }

        [TestMethod]
        public void InsertTest()
        {
            int id = 0;
            int results = NotificationManager.Insert("Message", 1, 2, ref id, true);
            Assert.AreEqual(1, results);
        }


        [TestMethod]
        public void InsertTest2()
        {
            int id = 0;
            Notification profile = new Notification
            {
                Type = "Message",
                SenderId = 1,
                ReceiverId = 2,
                DateSent = new DateTime()
            };

            int results = NotificationManager.Insert(profile, true);
            Assert.AreEqual(1, results);
        }

        [TestMethod]
        public void UpdateTest()
        {
            Notification profile = NotificationManager.LoadById(1);
            profile.Type = "Message";
            int results = NotificationManager.Update(profile, true); 
            Assert.AreEqual(1, results);
        }

        [TestMethod]
        public void DeleteTest()
        {
            Notification entity = NotificationManager.LoadById(1);
            int results = NotificationManager.Delete(entity.Id, true);
            Assert.IsTrue(results != 0);
        }
    }
}