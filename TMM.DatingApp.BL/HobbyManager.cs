using Microsoft.EntityFrameworkCore.Storage;
using System;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TMM.DatingApp.BL.Models;
using TMM.DatingApp.PL;


namespace TMM.DatingApp.BL
{
    public static class HobbyManager
    {

        public static int Insert(string name,
                                  ref int id,
                                   bool rollback = false)
        {
            try
            {
                Hobby hobby  = new Hobby
                {
                    Name = name
                };

                int results = Insert(hobby, rollback);

                id = hobby.Id;

                return results;

            }
            catch
            {
                throw;
            }
        }

        public static int Insert(Hobby hobby, bool rollback = false)
        {
            try
            {
                int results = 0;
                using (MatchMakerEntities dc = new MatchMakerEntities())
                {
                    IDbContextTransaction transaction = null;
                    if (rollback) transaction = dc.Database.BeginTransaction();

                    tblHobby entity = new tblHobby();
                    entity.Id = dc.tblHobbies.Any() ? dc.tblHobbies.Max(h => h.Id) + 1 : 1;
                    entity.Hobby = hobby.Name;

                    hobby.Id = entity.Id;
                    dc.tblHobbies.Add(entity);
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

        public static int Update(Hobby hobby, bool rollback = false)
        {
            try
            {
                int results = 0;
                using (MatchMakerEntities dc = new MatchMakerEntities())
                {

                    IDbContextTransaction transaction = null;
                    if (rollback) transaction = dc.Database.BeginTransaction();

                    tblHobby entity = dc.tblHobbies.FirstOrDefault(h => h.Id == hobby.Id);

                    if (entity != null)
                    {
                        entity.Hobby = hobby?.Name;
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


                    tblHobby entity = dc.tblHobbies.FirstOrDefault(h => h.Id == id);

                    if (entity != null)
                    {
                        dc.tblHobbies.Remove(entity);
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

        public static Hobby LoadById(int id)
        {

            try
            {
                using (MatchMakerEntities dc = new MatchMakerEntities())
                {
                    tblHobby entity = dc.tblHobbies.FirstOrDefault(h => h.Id == id);

                    if (entity != null)
                    {
                        return new Hobby
                        {
                            Id = entity.Id,
                            Name = entity.Hobby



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

        public static List<Hobby> Load()
        {
            try
            {
                List<Hobby> list = new List<Hobby>();

                using (MatchMakerEntities dc = new MatchMakerEntities())
                {
                    (from h in dc.tblHobbies
                     select new
                     {
                         h.Id,
                         h.Hobby


                     })
                    .ToList()
                     .ForEach(hobby => list.Add(new Hobby
                     {
                         Id = hobby.Id,
                         Name = hobby.Hobby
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