namespace TMM.DatingApp.PL.Test
{
    [TestClass]
    public class utPersonHobby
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
            int actual = dc.tblPersonHobbies.Count();
            Assert.AreEqual(80, actual);
        }

        [TestMethod]
        public void Insert()
        {
            int expected = 1;

            // Create a new row that is going to be inserted
            tblPersonHobby entity = new tblPersonHobby();

            // Set the values
            entity.Id = -99;
            entity.PersonId = 1;
            entity.HobbyId = 1;

            // Add the entity to the table
            dc.tblPersonHobbies.Add(entity);

            // Save Changes
            int results = dc.SaveChanges();

            Assert.AreEqual(expected, results);
        }

        [TestMethod]
        public void UpdateTest()
        {
            tblPersonHobby entity = dc.tblPersonHobbies.FirstOrDefault();

            entity.HobbyId = 2;

            int results = dc.SaveChanges();

            Assert.AreEqual(1, results);
        }

        [TestMethod]
        public void DeleteTest()
        {
            tblPersonHobby entity = dc.tblPersonHobbies.FirstOrDefault();

            dc.tblPersonHobbies.Remove(entity);

            int results = dc.SaveChanges();

            Assert.AreEqual(1, results);
        }

        [TestMethod]
        public void LoadById()
        {
            tblPersonHobby entity = dc.tblPersonHobbies.FirstOrDefault(e => e.Id == 1);
            Assert.IsNotNull(entity);
            Assert.AreEqual(1, entity.Id);
        }
    }
}