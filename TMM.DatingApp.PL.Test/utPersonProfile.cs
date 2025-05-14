namespace TMM.DatingApp.PL.Test
{
    [TestClass]
    public class utPersonProfile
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
            int actual = dc.tblPersonProfiles.Count();
            Assert.AreEqual(40, actual);
        }

        [TestMethod]
        public void Insert()
        {
            int expected = 1;

            // Create a new row that is going to be inserted
            tblPersonProfile entity = new tblPersonProfile();

            // Set the values
            entity.Id = -99;
            entity.UserId = 1;
            entity.FirstName = "test";
            entity.LastName = "test";
            entity.ProfilePicture = "test";
            entity.Email = "test";
            entity.Bio = "test";
            entity.Gender = "Male";
            entity.Birthday = DateTime.Now;
            entity.HomeLatitude = 43.6532;
            entity.HomeLongitude = -79.3832;
            entity.HomeLocationName = "Oshkosh";
            entity.JobTitle = "Software Developer";

            // Add the entity to the table
            dc.tblPersonProfiles.Add(entity);

            // Save Changes
            int results = dc.SaveChanges();

            Assert.AreEqual(expected, results);
        }

        [TestMethod]
        public void UpdateTest()
        {
            tblPersonProfile entity = dc.tblPersonProfiles.FirstOrDefault();

            entity.Email = "test";

            int results = dc.SaveChanges();

            Assert.AreEqual(1, results);
        }

        [TestMethod]
        public void DeleteTest()
        {
            tblPersonProfile entity = dc.tblPersonProfiles.FirstOrDefault();

            dc.tblPersonProfiles.Remove(entity);

            int results = dc.SaveChanges();

            Assert.AreEqual(1, results);
        }

        [TestMethod]
        public void LoadById()
        {
            tblPersonProfile entity = dc.tblPersonProfiles.FirstOrDefault(e => e.Id == 1);
            Assert.IsNotNull(entity);
            Assert.AreEqual(1, entity.Id);
        }
    }
}