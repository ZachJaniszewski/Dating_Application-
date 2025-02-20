using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TMM.DatingApp.BL.Models;
using TMM.DatingApp.PL;

namespace TMM.DatingApp.BL
{
   public static class FoodManager
    {
        public static int Insert(string name,
                                  ref int id,
                                   bool rollback = false)
        {
            try
            {
                Food food = new Food
                {
                    Name = name
                };

                int results = Insert(food, rollback);

                id = food.Id;

                return results;

            }
            catch
            {
                throw;
            }
        }

        public static int Insert(Food food, bool rollback = false)
        {
            try
            {
                int results = 0;
                using (MatchMakerEntities dc = new MatchMakerEntities())
                {
                    IDbContextTransaction transaction = null;
                    if (rollback) transaction = dc.Database.BeginTransaction();

                    tblFood entity = new tblFood();
                    entity.Id = dc.tblFoods.Any() ? dc.tblFoods.Max(f => f.Id) + 1 : 1;
                    entity.Food = food.Name;

                    food.Id = entity.Id;
                    dc.tblFoods.Add(entity);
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

        public static int Update(Food food, bool rollback = false)
        {
            try
            {
                int results = 0;
                using (MatchMakerEntities dc = new MatchMakerEntities())
                {

                    IDbContextTransaction transaction = null;
                    if (rollback) transaction = dc.Database.BeginTransaction();

                    tblFood entity = dc.tblFoods.FirstOrDefault(f => f.Id == food.Id);

                    if (entity != null)
                    {
                        entity.Food = food?.Name;
                        results = dc.SaveChanges();
                    }
                
                    else
                    {
                        throw new Exception("Row does not exit");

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

        public static int Delete(int id, bool rollback = false)
        {
            try
            {
                int results = 0;
                using (MatchMakerEntities dc = new MatchMakerEntities())
                {
                    IDbContextTransaction transaction = null;
                    if (rollback) transaction = dc.Database.BeginTransaction();


                    tblFood entity = dc.tblFoods.FirstOrDefault(f => f.Id == id);

                    if (entity != null)
                    {
                        dc.tblFoods.Remove(entity);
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

        public static Food LoadById(int id)
        {

            try
            {
                using (MatchMakerEntities dc = new MatchMakerEntities())
                {
                    tblFood entity = dc.tblFoods.FirstOrDefault(f => f.Id == id);

                    if (entity != null)
                    {
                        return new Food
                        {
                            Id = entity.Id,
                            Name = entity.Food



                        };
                    }
                    else
                    {
                        throw new Exception();
                    }
                }

            }
            catch (Exception)
            {

                throw;
            }
        }

        public static List<Food> Load()
        {
            try
            {
                List<Food> list = new List<Food>();

                using (MatchMakerEntities dc = new MatchMakerEntities())
                {
                    (from f in dc.tblFoods
                     select new
                     {
                         f.Id,
                         f.Food


                     })
                    .ToList()
                     .ForEach(food => list.Add(new Food
                     {
                         Id = food.Id,
                         Name = food.Food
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