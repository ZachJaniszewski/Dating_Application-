namespace TMM.DatingApp.BL.Models
{
    public class PersonFood
    {
        public int Id { get; set; } 
        public int PersonId { get; set; }
        public int FoodId { get; set; }

        public string FoodName { get; set; } = null!;
    }
}
