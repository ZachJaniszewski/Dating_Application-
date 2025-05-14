using TMM.DatingApp.BL;

namespace TMM.DatingApp.PL.Test
{
    [TestClass]
    public class utUser
    {
        protected MatchMakerEntities dc;
        protected IDbContextTransaction transaction;

        [TestInitialize]
        public void Initialize()
        {
            UserManager.Seed();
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
            int actual = dc.tblUsers.Count();
            Assert.AreEqual(40, actual);
        }

        [TestMethod]
        public void Insert()
        {
            int expected = 1;

            // Create a new row that is going to be inserted
            tblUser entity = new tblUser();

            // Set the values
            entity.Id = -99;
            entity.UserName = "test1";
            entity.Password = "test1";

            // Add the entity to the table
            dc.tblUsers.Add(entity);

            // Save Changes
            int results = dc.SaveChanges();

            Assert.AreEqual(expected, results);
        }

        [TestMethod]
        public void UpdateTest()
        {
            tblUser entity = dc.tblUsers.FirstOrDefault();

            entity.Password = "test";

            int results = dc.SaveChanges();

            Assert.AreEqual(1, results);
        }

        [TestMethod]
        public void DeleteTest()
        {
            tblUser entity = dc.tblUsers.FirstOrDefault();

            dc.tblUsers.Remove(entity);

            int results = dc.SaveChanges();

            Assert.AreEqual(1, results);
        }

        [TestMethod]
        public void LoadById()
        {
            tblUser entity = dc.tblUsers.FirstOrDefault(e => e.Id == 1);
            Assert.IsNotNull(entity);
            Assert.AreEqual(1, entity.Id);
        }
    }
}