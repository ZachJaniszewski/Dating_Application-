namespace TMM.DatingApp.PL.Test
{
    [TestClass]
    public class utInterest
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
            int actual = dc.tblInterests.Count();
            Assert.AreEqual(5, actual);
        }

        [TestMethod]
        public void Insert()
        {
            int expected = 1;

            // Create a new row that is going to be inserted
            tblInterest entity = new tblInterest();

            // Set the values
            entity.Id = -99;
            entity.Interest = "test";

            // Add the entity to the table
            dc.tblInterests.Add(entity);

            // Save Changes
            int results = dc.SaveChanges();

            Assert.AreEqual(expected, results);
        }

        [TestMethod]
        public void UpdateTest()
        {
            tblInterest entity = dc.tblInterests.FirstOrDefault();

            entity.Interest = "test";

            int results = dc.SaveChanges();

            Assert.AreEqual(1, results);
        }

        [TestMethod]
        public void DeleteTest()
        {
            tblInterest entity = dc.tblInterests.FirstOrDefault();

            dc.tblInterests.Remove(entity);

            int results = dc.SaveChanges();

            Assert.AreEqual(1, results);
        }

        [TestMethod]
        public void LoadById()
        {
            tblInterest entity = dc.tblInterests.FirstOrDefault(e => e.Id == 1);
            Assert.IsNotNull(entity);
            Assert.AreEqual(1, entity.Id);
        }
    }
}