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
    public static class PersonFoodManager
    { 
    public static int Insert(int? personId,
                                  int? foodId,
                                   ref int id,
                                  bool rollback = false)
    {
        try
        {
            PersonFood personFood = new PersonFood
            {

                PersonId = personId ?? 0,
                FoodId = foodId ?? 0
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

    public static PersonFood LoadById(int id)
    {

        try
        {
            using (MatchMakerEntities dc = new MatchMakerEntities())
            {
                tblPersonFood entity = dc.tblPersonFoods.FirstOrDefault(pf => pf.Id == id);

                if (entity != null)
                {
                    return new PersonFood
                    {
                        Id = entity.Id,
                        PersonId = entity.PersonId ?? 0,
                        FoodId = entity.FoodId ?? 0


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

    public static List<PersonFood> Load()
    {
        try
        {
            List<PersonFood> list = new List<PersonFood>();

            using (MatchMakerEntities dc = new MatchMakerEntities())
            {
                (from pf in dc.tblPersonFoods
                 select new
                 {
                     pf.Id,
                     pf.PersonId,
                     pf.FoodId


                 })
                 .ToList()
                 .ForEach(personFood => list.Add(new PersonFood
                 {
                     Id = personFood.Id,
                     PersonId = personFood.PersonId ?? 0,
                     FoodId = personFood.FoodId ?? 0

                 }));

            }

            return list;
        }
        catch (Exception)
        {

            throw;
        }


    }
        public static List<PersonFood> LoadByPersonId(int personId)
        {
            try
            {
                List<PersonFood> list = new List<PersonFood>();

                using (MatchMakerEntities dc = new MatchMakerEntities())
                {
                    (from pf in dc.tblPersonFoods
                     where pf.PersonId == personId
                     select new
                     {
                         pf.Id,
                         pf.PersonId,
                         pf.FoodId
                     })
                     .ToList()
                     .ForEach(personFood => list.Add(new PersonFood
                     {
                         Id = personFood.Id,
                         PersonId = personFood.PersonId ?? 0,
                         FoodId = personFood.FoodId ?? 0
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