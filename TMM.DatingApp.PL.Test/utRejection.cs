namespace TMM.DatingApp.PL.Test
{
    [TestClass]
    public class utRejection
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
            int actual = dc.tblRejections.Count();
            Assert.AreEqual(1, actual);
        }

        [TestMethod]
        public void Insert()
        {
            int expected = 1;

            // Create a new row that is going to be inserted
            tblRejection entity = new tblRejection();

            // Set the values
            entity.Id = -99;
            entity.UserId = 1;
            entity.RejectedProfileId = 2;

            // Add the entity to the table
            dc.tblRejections.Add(entity);

            // Save Changes
            int results = dc.SaveChanges();

            Assert.AreEqual(expected, results);
        }

        [TestMethod]
        public void UpdateTest()
        {
            tblRejection entity = dc.tblRejections.FirstOrDefault();

            entity.RejectedProfileId = 3;

            int results = dc.SaveChanges();

            Assert.AreEqual(1, results);
        }

        [TestMethod]
        public void DeleteTest()
        {
            tblRejection entity = dc.tblRejections.FirstOrDefault();

            dc.tblRejections.Remove(entity);

            int results = dc.SaveChanges();

            Assert.AreEqual(1, results);
        }

        [TestMethod]
        public void LoadById()
        {
            tblRejection entity = dc.tblRejections.FirstOrDefault(e => e.Id == 1);
            Assert.IsNotNull(entity);
            Assert.AreEqual(1, entity.Id);
        }
    }
}