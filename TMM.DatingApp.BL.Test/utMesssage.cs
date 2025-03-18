using TMM.DatingApp.BL.Models;

namespace TMM.DatingApp.BL.Test
{
    [TestClass]
    public class utMesssage
    {
        [TestMethod]
        public void LoadTest()
        {
            Assert.AreEqual(6, MessageManager.Load().Count);
        }

        [TestMethod]
        public void InsertTest()
        {
            int id = 0;
            int results = MessageManager.Insert(1, 2, "How's it going", ref id, true);
            Assert.AreEqual(6, id);
            Assert.AreEqual(1, results);
        }


        [TestMethod]
        public void InsertTest2()
        {
            int id = 0;
            Message message = new Message
            {
                MatchId = 2,
                SenderId = 3,
                Content = "How are you?",
                IsRead = false,
                DateSent = DateTime.Now
            };
        

            int results = MessageManager.Insert(message, true);
            Assert.AreEqual(1, results);
        }

        [TestMethod]
        public void UpdateTest()
        {
            Message message = MessageManager.LoadById(3);
            message.IsRead = true;
            message.Content = "Updated message";
            int results = MessageManager.Update(message, true);
            Assert.AreEqual(0, results);
        }

       

        [TestMethod]
        public void DeleteTest()
        {
            int results = MessageManager.Delete(3, true);
            Assert.AreEqual(1, results);
        }

        [TestMethod]
        public void LoadByIdTest()
        {
            Message message = MessageManager.LoadById(1);
            Assert.IsNotNull(message);
            Assert.AreEqual(1, message.MatchId);
            Assert.IsFalse(string.IsNullOrEmpty(message.Content));
        }

        //[TestMethod]
        //public void LoadUserSentAndRecieved()
        //{
        //    //Sent by User1:
        //    Assert.IsTrue(MessageManager.LoadMessagesSorted(1, 1, true).Count > 0); 

        //    //Recieved by User1:
        //    Assert.IsTrue(MessageManager.LoadMessagesSorted(1, 1, false).Count > 0);
        //}
    }
}


