namespace TMM.DatingApp.PL.Test
{
    [TestClass]
    public class utMatch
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
            int actual = dc.tblMatches.Count();
            Assert.AreEqual(3, actual);
        }

        [TestMethod]
        public void Insert()
        {
            int expected = 1;

            // Create a new row that is going to be inserted
            tblMatch entity = new tblMatch();

            // Set the values
            entity.Id = -99;
            entity.PersonId1 = 1;
            entity.PersonId2 = 2;
            entity.LocationId = 1;
            entity.IsActive = true;

            // Add the entity to the table
            dc.tblMatches.Add(entity);

            // Save Changes
            int results = dc.SaveChanges();

            Assert.AreEqual(expected, results);
        }

        [TestMethod]
        public void UpdateTest()
        {
            tblMatch entity = dc.tblMatches.FirstOrDefault();

            entity.IsActive = false;

            int results = dc.SaveChanges();

            Assert.AreEqual(1, results);
        }

        [TestMethod]
        public void DeleteTest()
        {
            tblMatch entity = dc.tblMatches.FirstOrDefault();

            dc.tblMatches.Remove(entity);

            int results = dc.SaveChanges();

            Assert.AreEqual(1, results);
        }

        [TestMethod]
        public void LoadById()
        {
            tblMatch entity = dc.tblMatches.FirstOrDefault(e => e.Id == 1);
            Assert.IsNotNull(entity);
            Assert.AreEqual(1, entity.Id);
        }
    }
}