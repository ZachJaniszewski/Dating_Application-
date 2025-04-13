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
    public static class RejectionManager
    {

        public static int Insert(int UserId,
                                 int RejectedProfileId,
                                 ref int id,
                                 bool rollback = false)
        {
            try
            {
                Rejection rejection = new Rejection
                {
                    UserId = UserId,
                    RejectedProfileId = RejectedProfileId
                };

                int results = Insert(rejection, rollback);

                id = rejection.Id;

                return results;

            }
            catch
            {
                throw;
            }
        }

        public static int Insert(Rejection rejection, bool rollback = false)
        {
            try
            {
                int results = 0;
                using (MatchMakerEntities dc = new MatchMakerEntities())
                {
                    IDbContextTransaction transaction = null;
                    if (rollback) transaction = dc.Database.BeginTransaction();

                    tblRejection entity = new tblRejection();
                    entity.Id = dc.tblRejections.Any() ? dc.tblRejections.Max(h => h.Id) + 1 : 1;
                    entity.UserId = rejection.UserId;
                    entity.RejectedProfileId = rejection.RejectedProfileId;

                    rejection.Id = entity.Id;
                    dc.tblRejections.Add(entity);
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

        public static int Update(Rejection rejection, bool rollback = false)
        {
            try
            {
                int results = 0;
                using (MatchMakerEntities dc = new MatchMakerEntities())
                {

                    IDbContextTransaction transaction = null;
                    if (rollback) transaction = dc.Database.BeginTransaction();

                    tblRejection entity = dc.tblRejections.FirstOrDefault(h => h.Id == rejection.Id);

                    if (entity != null)
                    {
                        entity.UserId = rejection.UserId;
                        entity.RejectedProfileId = rejection.RejectedProfileId;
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


                    tblRejection entity = dc.tblRejections.FirstOrDefault(h => h.Id == id);

                    if (entity != null)
                    {
                        dc.tblRejections.Remove(entity);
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

        public static Rejection LoadById(int id)
        {

            try
            {
                using (MatchMakerEntities dc = new MatchMakerEntities())
                {
                    tblRejection entity = dc.tblRejections.FirstOrDefault(h => h.Id == id);

                    if (entity != null)
                    {
                        return new Rejection
                        {
                            Id = entity.Id,
                            UserId = entity.UserId,
                            RejectedProfileId = entity.RejectedProfileId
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

        public static List<Rejection> Load(int? userId = null)
        {
            try
            {
                List<Rejection> list = new List<Rejection>();

                using (MatchMakerEntities dc = new MatchMakerEntities())
                {
                    (from r in dc.tblRejections
                     where r.UserId == userId || userId == null
                     select new
                     {
                         r.Id,
                         r.UserId,
                         r.RejectedProfileId,

                     })
                    .ToList()
                     .ForEach(rejection => list.Add(new Rejection
                     {
                         Id = rejection.Id,
                         UserId = rejection.UserId,
                         RejectedProfileId = rejection.RejectedProfileId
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