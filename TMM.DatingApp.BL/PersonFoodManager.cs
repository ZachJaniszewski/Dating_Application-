namespace TMM.DatingApp.BL
{
    public static class PersonFoodManager
    {
        public static int Insert(int personId,
                                      int foodId,
                                       ref int id,
                                      bool rollback = false)
        {
            try
            {
                PersonFood personFood = new PersonFood
                {
                    PersonId = personId,
                    FoodId = foodId
                };

                int results = Insert(personFood, rollback);

                id = personFood.Id;

                return results;

            }
            catch
            {
                throw;
            }
        }

        public static int Insert(PersonFood personFood, bool rollback = false)
        {
            try
            {
                int results = 0;
                using (MatchMakerEntities dc = new MatchMakerEntities())
                {
                    IDbContextTransaction transaction = null;
                    if (rollback) transaction = dc.Database.BeginTransaction();

                    tblPersonFood entity = new tblPersonFood();
                    entity.Id = dc.tblPersonFoods.Any() ? dc.tblPersonFoods.Max(pf => pf.Id) + 1 : 1;
                    entity.PersonId = personFood.PersonId;
                    entity.FoodId = personFood.FoodId;



                    personFood.Id = entity.Id;
                    dc.tblPersonFoods.Add(entity);
                    results = dc.SaveChanges();

                    if (rollback) transaction.Rollback();
                }

                return results;
            }
            catch
            {
                throw;
            }

        }

        public static int Delete(int id, bool rollback = false)
        {
            try
            {
                int results = 0;
                using (MatchMakerEntities dc = new MatchMakerEntities())
                {
                    IDbContextTransaction transaction = null;
                    if (rollback) transaction = dc.Database.BeginTransaction();


                    tblPersonFood entity = dc.tblPersonFoods.FirstOrDefault(pf => pf.Id == id);

                    if (entity != null)
                    {
                        dc.tblPersonFoods.Remove(entity);
                        results = dc.SaveChanges();
                    }
                    else
                    {
                        throw new Exception("Row does not exist");
                    }

                    if (rollback) transaction.Rollback();
                }
                return results;
            }
            catch (Exception)
            {

                throw;
            }
        }


        public static int DeletePersonFood(int personId, IEnumerable<int> foodIds, bool rollback = false)
        {
            try
            {
                int results = 0;

                using (MatchMakerEntities dc = new MatchMakerEntities())
                {
                    IDbContextTransaction transaction = null;
                    if (rollback) transaction = dc.Database.BeginTransaction();

                    var entitiesToRemove = dc.tblPersonFoods
                                             .Where(pf => pf.PersonId == personId && foodIds.Contains(pf.FoodId))
                                             .ToList();

                    if (entitiesToRemove.Any())
                    {
                        dc.tblPersonFoods.RemoveRange(entitiesToRemove);
                        results = dc.SaveChanges();
                    }

                    if (rollback) transaction.Rollback();
                }

                return results;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static List<PersonFood> Load(int? personId = null, int? id = null)
        {
            try
            {
                if (personId != null && id != null) { throw new Exception("Both personid and id are not allowed."); }
                List<PersonFood> list = new List<PersonFood>();

                using (MatchMakerEntities dc = new MatchMakerEntities())
                {
                    (from pf in dc.tblPersonFoods
                     join f in dc.tblFoods on pf.FoodId equals f.Id
                     where (pf.PersonId == personId || personId == null) && (pf.Id == id || id == null)
                     select new
                     {
                         pf.Id,
                         pf.PersonId,
                         pf.FoodId,
                         FoodName = f.Food
                     })
                     .ToList()
                    .ForEach(personFood => list.Add(new PersonFood
                    {
                        Id = personFood.Id,
                        PersonId = personFood.PersonId,
                        FoodId = personFood.FoodId,
                        FoodName = personFood.FoodName
                    }));
                }
                return list;
            }
            catch (Exception)
            {

                throw;
            }
        }
    }
}
