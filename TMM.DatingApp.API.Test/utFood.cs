using TMM.DatingApp.BL.Models;

namespace TMM.DatingApp.API.Test
{
    [TestClass]
    public class utFood : utBase<Food>
    {

        [TestMethod]
        public async Task LoadTestAsync()
        {
            await base.LoadTestAsync<Food>(4);
        }

        [TestMethod]
        public async Task InsertTestAsync()
        {
            await base.InsertTestAsync<Food>(new Food { Name = "Test" });
        }

        [TestMethod]
        public async Task DeleteTestAsync()
        {
            await base.DeleteTestAsync<Food>(e => e.Name == "Pizza");
        }

        [TestMethod]
        public async Task LoadByIdTestAsync()
        {
            await base.LoadByIdTestAsync<Food>(e => e.Name == "Pizza");
        }

        [TestMethod]
        public async Task UpdateTestAsync()
        {
            await base.UpdateTestAsync<Food>(e => e.Name == "Pizza", new Food {Name = "Test" });

        }
    }
}