using Microsoft.EntityFrameworkCore.Storage;
using TMM.DatingApp.BL.Models;

namespace TMM.DatingApp.BL
{
    public static class MatchManager
    {
        public static int Insert(int personId1,
                                int personId2,
                                int locationId,
                                ref int id,
                                bool rollback = false)
        {
            try
            {
                Match match = new Match
                {
                    PersonId1 = personId1,
                    PersonId2 = personId2,
                    LocationId = locationId,
                    IsActive = true

                };

                int results = Insert(match, rollback);

                id = match.Id;

                return results;

            }
            catch
            {
                throw;
            }
        }

        public static int Insert(Match match, bool rollback = false)
        {
            try
            {
                int results = 0;
                using (MatchMakerEntities dc = new MatchMakerEntities())
                {
                    IDbContextTransaction transaction = null;
                    if (rollback) transaction = dc.Database.BeginTransaction();

                    tblMatch entity = new tblMatch();
                    entity.Id = dc.tblMatches.Any() ? dc.tblMatches.Max(m => m.Id) + 1 : 1;
                    entity.PersonId1 = match.PersonId1;
                    entity.PersonId2 = match.PersonId2;
                    entity.LocationId = match.LocationId;
                    entity.IsActive = match.IsActive;

                    match.Id = entity.Id;
                    dc.tblMatches.Add(entity);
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

        public static int Update(Match match, bool rollback = false)
        {
            try
            {
                int results = 0;
                using (MatchMakerEntities dc = new MatchMakerEntities())
                {

                    IDbContextTransaction transaction = null;
                    if (rollback) transaction = dc.Database.BeginTransaction();

                    tblMatch entity = dc.tblMatches.FirstOrDefault(m => m.Id == match.Id);

                    if (entity != null)
                    {
                        entity.PersonId1 = match.PersonId1;
                        entity.PersonId2 = match.PersonId2;
                        entity.LocationId = match.LocationId;
                        entity.IsActive = match.IsActive;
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


                    tblMatch entity = dc.tblMatches.FirstOrDefault(m => m.Id == id);

                    if (entity != null)
                    {
                        dc.tblMatches.Remove(entity);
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

        public static Match LoadById(int id)
        {

            try
            {
                using (MatchMakerEntities dc = new MatchMakerEntities())
                {
                    tblMatch entity = dc.tblMatches.FirstOrDefault(m => m.Id == id);

                    if (entity != null)
                    {
                        return new Match
                        {
                            Id = entity.Id,
                            PersonId1 = entity.PersonId1,
                            PersonId2 = entity.PersonId2,
                            LocationId = entity.LocationId,
                            IsActive = entity.IsActive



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

        public static List<Match> Load(int? personId = null)
        {
            try
            {
                List<Match> list = new List<Match>();

                using (MatchMakerEntities dc = new MatchMakerEntities())
                {
                    (from m in dc.tblMatches
                     join pp1 in dc.tblPersonProfiles on m.PersonId1 equals pp1.Id
                     join pp2 in dc.tblPersonProfiles on m.PersonId2 equals pp2.Id
                     join l in dc.tblLocations on m.LocationId equals l.Id
                     where m.PersonId1 == personId || m.PersonId2 == personId || personId == null
                     select new
                     {
                         m.Id,
                         m.PersonId1,
                         m.PersonId2,
                         m.LocationId,
                         m.IsActive,
                         Person1FullName = pp1.FirstName + " " + pp1.LastName,
                         Person2FullName = pp2.FirstName + " " + pp2.LastName,
                         Person1Gender = pp1.Gender,
                         Person2Gender = pp2.Gender
                     })
                     .Distinct()
                     .ToList()
                     .ForEach(match => list.Add(new Match
                     {
                         Id = match.Id,
                         PersonId1 = match.PersonId1,
                         PersonId2 = match.PersonId2,
                         LocationId = match.LocationId,
                         IsActive = match.IsActive,
                         Person1 = PersonProfileManager.LoadById(match.PersonId1),
                         Person2 = PersonProfileManager.LoadById(match.PersonId2),
                         PersonLocation = LocationManager.LoadById(match.LocationId),
                         Person1FullName = match.Person1FullName,
                         Person2FullName = match.Person2FullName,
                         Person1Gender = match.Person1Gender,
                         Person2Gender = match.Person2Gender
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
