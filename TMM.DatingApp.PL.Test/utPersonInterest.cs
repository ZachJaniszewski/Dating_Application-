namespace TMM.DatingApp.PL.Test
{
    [TestClass]
    public class utPersonInterest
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
            int actual = dc.tblPersonInterests.Count();
            Assert.AreEqual(56, actual);
        }

        [TestMethod]
        public void Insert()
        {
            int expected = 1;

            // Create a new row that is going to be inserted
            tblPersonInterest entity = new tblPersonInterest();

            // Set the values
            entity.Id = -99;
            entity.PersonId = 1;
            entity.InterestId = 1;

            // Add the entity to the table
            dc.tblPersonInterests.Add(entity);

            // Save Changes
            int results = dc.SaveChanges();

            Assert.AreEqual(expected, results);
        }

        [TestMethod]
        public void UpdateTest()
        {
            tblPersonInterest entity = dc.tblPersonInterests.FirstOrDefault();

            entity.InterestId = 2;

            int results = dc.SaveChanges();

            Assert.AreEqual(1, results);
        }

        [TestMethod]
        public void DeleteTest()
        {
            tblPersonInterest entity = dc.tblPersonInterests.FirstOrDefault();

            dc.tblPersonInterests.Remove(entity);

            int results = dc.SaveChanges();

            Assert.AreEqual(1, results);
        }

        [TestMethod]
        public void LoadById()
        {
            tblPersonInterest entity = dc.tblPersonInterests.FirstOrDefault(e => e.Id == 1);
            Assert.IsNotNull(entity);
            Assert.AreEqual(1, entity.Id);
        }
    }
}