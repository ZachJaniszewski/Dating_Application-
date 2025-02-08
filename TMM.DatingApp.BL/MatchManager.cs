//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using TMM.DatingApp.BL.Models;

//namespace TMM.DatingApp.BL
//{
//    public static class MatchManager
//    {
//        public static int Insert(string personId1,
//                                string personId2,
//                                string locationId,
//                                ref int id,
//                                bool rollback = false)
//        {
//            try
//            {
//                Match match = new Match
//                {
//                    PersonId1 = personId1,
//                    PersonId2 = personId2,
//                    LocationId = locationId,
//                    IsActive = true
                    
//                };

//                int results = Insert(match, rollback);

//                id = match.Id;

//                return results;

//            }
//            catch
//            {
//                throw;
//            }
//        }

//        public static int Insert(Match match, bool rollback = false)
//        {
//            try
//            {
//                int results = 0;
//                using (MatchMakerEntities dc = new.MatchMakerEntities())
//                {
//                    IDbContextTransaction transaction = null;
//                    if (rollback) transaction = dc.Database.BeginTransaction();

//                    tblMatch entity = new tblMatch();
//                    entity.Id = dc.tblMatches.Any() ? dc.tblMatches.Max(m => m.Id) + 1 : 1;
//                    entity.PersonId1 = match.PersonId1;
//                    entity.PersonId2 = match.PersonId2;
//                    entity.LocationId = match.LocationId;
//                    entity.IsActive = match.IsActive;

//                    match.Id = entity.Id;
//                    dc.tblMatches.Add(entity);
//                    results = dc.SaveChanges();

//                    if (rollback) transaction.Rollback();
//                }

//                return results;
//            }
//            catch
//            {
//                throw;
//            }

//        }

//        public static int Update(Match match, bool rollback = false)
//        {
//            try
//            {
//                int results = 0;
//                using (MatchMakerEntities dc = new.MatchMakerEntities())
//                {

//                    IDbContextTransaction transaction = null;
//                    if (rollback) transaction = dc.Database.BeginTransaction();

//                    tblMatches entity = dc.tblMatches.FirstorDefault(m => m.Id == match.Id);

//                    if (entity != null)
//                    {
//                        entity.PersonId1 = match.PersonId1;
//                        entity.PersonId2 = match.PersonId2;
//                        entity.LocationId = match.LocationId;
//                        entity.IsActive = match.IsActive;
//                        results = dc.SaveChanges();
//                    }
//                    else
//                    {
//                        throw new Exception("Row does not exit");

//                    }

//                    if (rollback) transaction.Rollback();

//                }
//                return results;
//            }
//            catch (Exception)
//            {
//                throw;
//            }

//        }

//        public static int Delete(int id, bool rollback = false)
//        {
//            try
//            {
//                int results = 0;
//                using (MatchMakerEntities dc = new MatchMakerEntities())
//                {
//                    IDbContextTransaction transaction = null;
//                    if (rollback) transaction = dc.Database.BeginTransaction();


//                    tblMatches entity = dc.tblMatches.FirstOrDefault(m => m.Id == id);

//                    if (entity != null)
//                    {
//                        dc.tblMatches.Remove(entity);
//                        results = dc.SaveChanges();
//                    }
//                    else
//                    {
//                        throw new Exception("Row does not exist");
//                    }

//                    if (rollback) transaction.Rollback();
//                }
//                return results;
//            }
//            catch (Exception)
//            {

//                throw;
//            }
//        }

//        public static Match LoadById(int id)
//        {

//            try
//            {
//                using (MatchMakerEntities dc = new MatchMakerEntities())
//                {
//                    tblMatches entity = dc.tblUser.FirstOrDefault(m => m.Id == id);

//                    if (entity != null)
//                    {
//                        return new Match
//                        {
//                            Id = entity.Id,
//                            PersonId1 = entity.PersonId1,
//                            PersonId2 = entity.PersonId2,
//                            LocationId = entity.LocationId,
//                            IsActive = entity.IsActive,
                           


//                        };
//                    }
//                    else
//                    {
//                        throw new Exception();
//                    }
//                }

//            }
//            catch (Exception)
//            {

//                throw;
//            }
//        }

//        public static List<Match> Load()
//        {
//            try
//            {
//                List<Match> list = new List<Match>();

//                using (MatchMakerEntities dc = new MatchMakerEntities())
//                {
//                    (from m in dc.tblMatches
//                     select new
//                     {
//                         m.Id,
//                         m.PersonId1,
//                         m.PersonId2,
//                         m.LocationId,
//                         m.IsActive,

//                     })
//                     .ToList()
//                     .ForEach(match => list.Add(new Match
//                     {
//                         Id = user.Id,
//                         PersonId1 = match.PersonId1,
//                         PersonId2 = match.PersonId2,
//                         LocationId = match.LocationId,
//                         IsActive = match.IsActive,

//                     }));

//                }

//                return list;
//            }
//            catch (Exception)
//            {

//                throw;
//            }


//        }



//    }

//}
