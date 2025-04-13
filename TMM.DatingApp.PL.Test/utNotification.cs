namespace TMM.DatingApp.PL.Test
{
    [TestClass]
    public class utNotification
    {
        protected MatchMakerEntities dc;
        protected IDbContextTransaction transaction;

        [TestInitialize]
        public void Initialize()
        {
            dc = new MatchMakerEntities();
            transaction = dc.Database.BeginTransaction();
        }

        [TestCleanup]
        public void Cleanup()
        {
            transaction.Rollback();
            transaction.Dispose();
            dc = null;
        }

        [TestMethod]
        public void LoadTest()
        {
            int actual = dc.tblNotifications.Count();
            Assert.AreEqual(6, actual);
        }

        [TestMethod]
        public void Insert()
        {
            int expected = 1;

            // Create a new row that is going to be inserted
            tblNotification entity = new tblNotification();

            // Set the values
            entity.Id = -99;
            entity.Type = "test";
            entity.SenderId = 1;
            entity.RecieverId = 2;
            entity.DateSent = DateTime.Now;

            // Add the entity to the table
            dc.tblNotifications.Add(entity);

            // Save Changes
            int results = dc.SaveChanges();

            Assert.AreEqual(expected, results);
        }

        [TestMethod]
        public void UpdateTest()
        {
            tblNotification entity = dc.tblNotifications.FirstOrDefault();

            entity.Type = "message";

            int results = dc.SaveChanges();

            Assert.AreEqual(1, results);
        }

        [TestMethod]
        public void DeleteTest()
        {
            tblNotification entity = dc.tblNotifications.FirstOrDefault();

            dc.tblNotifications.Remove(entity);

            int results = dc.SaveChanges();

            Assert.AreEqual(1, results);
        }

        [TestMethod]
        public void LoadById()
        {
            tblNotification entity = dc.tblNotifications.FirstOrDefault(e => e.Id == 1);
            Assert.IsNotNull(entity);
            Assert.AreEqual(1, entity.Id);
        }
    }
}