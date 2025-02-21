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
    public static class InterestManager
    {
        public static int Insert(string name,
                                ref int id,
                                bool rollback = false)
        {
            try
            {
                Interest interest = new Interest
                {
                    Name = name
                };

                int results = Insert(interest, rollback);

                id = interest.Id;

                return results;

            }
            catch
            {
                throw;
            }
        }

        public static int Insert(Interest interest, bool rollback = false)
        {
            try
            {
                int results = 0;
                using (MatchMakerEntities dc = new MatchMakerEntities())
                {
                    IDbContextTransaction transaction = null;
                    if (rollback) transaction = dc.Database.BeginTransaction();

                    tblInterest entity = new tblInterest();
                    entity.Id = dc.tblInterests.Any() ? dc.tblInterests.Max(i => i.Id) + 1 : 1;
                    entity.Interest = interest.Name;


                    interest.Id = entity.Id;
                    dc.tblInterests.Add(entity);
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

        public static int Update(Interest interest, bool rollback = false)
        {
            try
            {
                int results = 0;
                using (MatchMakerEntities dc = new MatchMakerEntities())
                {

                    IDbContextTransaction transaction = null;
                    if (rollback) transaction = dc.Database.BeginTransaction();

                    tblInterest entity = dc.tblInterests.FirstOrDefault(i => i.Id == interest.Id);

                    if (entity != null)
                    {
                        entity.Interest = interest?.Name;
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


                    tblInterest entity = dc.tblInterests.FirstOrDefault(i => i.Id == id);

                    if (entity != null)
                    {
                        dc.tblInterests.Remove(entity);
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

        public static Interest LoadById(int id)
        {

            try
            {
                using (MatchMakerEntities dc = new MatchMakerEntities())
                {
                    tblInterest entity = dc.tblInterests.FirstOrDefault(i => i.Id == id);

                    if (entity != null)
                    {
                        return new Interest
                        {
                            Id = entity.Id,
                             Name = entity.Interest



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

        public static List<Interest> Load()
        {
            try
            {
                List<Interest> list = new List<Interest>();

                using (MatchMakerEntities dc = new MatchMakerEntities())
                {
                    (from i in dc.tblInterests
                     select new
                     {
                         i.Id,
                         i.Interest


                     })
                    .ToList()

                     .ForEach(interest => list.Add(new Interest
                     {
                         Id = interest.Id,
                         Name = interest.Interest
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