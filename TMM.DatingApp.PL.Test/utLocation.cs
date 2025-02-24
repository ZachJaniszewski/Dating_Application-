namespace TMM.DatingApp.PL.Test
{
    [TestClass]
    public class utLocation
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
            int actual = dc.tblLocations.Count();
            Assert.AreEqual(3, actual);
        }

        [TestMethod]
        public void Insert()
        {
            int expected = 1;

            // Create a new row that is going to be inserted
            tblLocation entity = new tblLocation();

            // Set the values
            entity.Id = -99;
            entity.Address = "test";
            entity.City = "test";
            entity.State = "test";
            entity.Zip = "test";
            entity.Phone = "test";
            entity.Rating = 5;

            // Add the entity to the table
            dc.tblLocations.Add(entity);

            // Save Changes
            int results = dc.SaveChanges();

            Assert.AreEqual(expected, results);
        }

        [TestMethod]
        public void UpdateTest()
        {
            tblLocation entity = dc.tblLocations.FirstOrDefault();

            entity.Rating = 5;

            int results = dc.SaveChanges();

            Assert.AreEqual(1, results);
        }

        [TestMethod]
        public void DeleteTest()
        {
            tblLocation entity = dc.tblLocations.FirstOrDefault();

            dc.tblLocations.Remove(entity);

            int results = dc.SaveChanges();

            Assert.AreEqual(1, results);
        }

        [TestMethod]
        public void LoadById()
        {
            tblLocation entity = dc.tblLocations.FirstOrDefault(e => e.Id == 1);
            Assert.IsNotNull(entity);
            Assert.AreEqual(1, entity.Id);
        }
    }
}