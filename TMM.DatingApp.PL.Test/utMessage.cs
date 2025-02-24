namespace TMM.DatingApp.PL.Test
{
    [TestClass]
    public class utMessage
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
            int actual = dc.tblMessages.Count();
            Assert.AreEqual(3, actual);
        }

        [TestMethod]
        public void Insert()
        {
            int expected = 1;

            // Create a new row that is going to be inserted
            tblMessage entity = new tblMessage();

            // Set the values
            entity.Id = -99;
            entity.MatchId = 1;
            entity.SenderId = 1;
            entity.Message = "test";
            entity.IsRead = false;
            entity.DateSent = DateTime.Now;

            // Add the entity to the table
            dc.tblMessages.Add(entity);

            // Save Changes
            int results = dc.SaveChanges();

            Assert.AreEqual(expected, results);
        }

        [TestMethod]
        public void UpdateTest()
        {
            tblMessage entity = dc.tblMessages.FirstOrDefault();

            entity.Message = "test";

            int results = dc.SaveChanges();

            Assert.AreEqual(1, results);
        }

        [TestMethod]
        public void DeleteTest()
        {
            tblMessage entity = dc.tblMessages.FirstOrDefault();

            dc.tblMessages.Remove(entity);

            int results = dc.SaveChanges();

            Assert.AreEqual(1, results);
        }

        [TestMethod]
        public void LoadById()
        {
            tblMessage entity = dc.tblMessages.FirstOrDefault(e => e.Id == 1);
            Assert.IsNotNull(entity);
            Assert.AreEqual(1, entity.Id);
        }
    }
}