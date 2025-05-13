namespace TMM.DatingApp.PL.Test
{
    [TestClass]
    public class utPersonFood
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
            int actual = dc.tblPersonFoods.Count();
            Assert.AreEqual(52, actual);
        }

        [TestMethod]
        public void Insert()
        {
            int expected = 1;

            // Create a new row that is going to be inserted
            tblPersonFood entity = new tblPersonFood();

            // Set the values
            entity.Id = -99;
            entity.PersonId = 1;
            entity.FoodId = 1;

            // Add the entity to the table
            dc.tblPersonFoods.Add(entity);

            // Save Changes
            int results = dc.SaveChanges();

            Assert.AreEqual(expected, results);
        }

        [TestMethod]
        public void UpdateTest()
        {
            tblPersonFood entity = dc.tblPersonFoods.FirstOrDefault();

            entity.FoodId = 2;

            int results = dc.SaveChanges();

            Assert.AreEqual(1, results);
        }

        [TestMethod]
        public void DeleteTest()
        {
            tblPersonFood entity = dc.tblPersonFoods.FirstOrDefault();

            dc.tblPersonFoods.Remove(entity);

            int results = dc.SaveChanges();

            Assert.AreEqual(1, results);
        }

        [TestMethod]
        public void LoadById()
        {
            tblPersonFood entity = dc.tblPersonFoods.FirstOrDefault(e => e.Id == 1);
            Assert.IsNotNull(entity);
            Assert.AreEqual(1, entity.Id);
        }
    }
}