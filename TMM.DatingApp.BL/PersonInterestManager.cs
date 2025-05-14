namespace TMM.DatingApp.BL
{
    public static class PersonInterestManager
    {
        public static int Insert(int personId,
                                        int interestId,
                                        ref int id,
                                        bool rollback = false)
        {
            try
            {
                PersonInterest personInterest = new PersonInterest
                {

                    PersonId = personId,
                    InterestId = interestId
                };

                int results = Insert(personInterest, rollback);

                id = personInterest.Id;

                return results;

            }
            catch
            {
                throw;
            }
        }

        public static int Insert(PersonInterest personInterest, bool rollback = false)
        {
            try
            {
                int results = 0;
                using (MatchMakerEntities dc = new MatchMakerEntities())
                {
                    IDbContextTransaction transaction = null;
                    if (rollback) transaction = dc.Database.BeginTransaction();

                    tblPersonInterest entity = new tblPersonInterest();
                    entity.Id = dc.tblPersonInterests.Any() ? dc.tblPersonInterests.Max(pi => pi.Id) + 1 : 1;
                    entity.PersonId = personInterest.PersonId;
                    entity.InterestId = personInterest.InterestId;

                    personInterest.Id = entity.Id;
                    dc.tblPersonInterests.Add(entity);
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


                    tblPersonInterest entity = dc.tblPersonInterests.First(pi => pi.Id == id);

                    if (entity != null)
                    {
                        dc.tblPersonInterests.Remove(entity);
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

        public static int DeletePersonInterest(int personId, IEnumerable<int> interestIds, bool rollback = false)
        {
            try
            {
                int results = 0;

                using (MatchMakerEntities dc = new MatchMakerEntities())
                {
                    IDbContextTransaction transaction = null;
                    if (rollback) transaction = dc.Database.BeginTransaction();

                    var entitiesToRemove = dc.tblPersonInterests
                                             .Where(pi => pi.PersonId == personId && interestIds.Contains(pi.InterestId))
                                             .ToList();

                    if (entitiesToRemove.Any())
                    {
                        dc.tblPersonInterests.RemoveRange(entitiesToRemove);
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

        public static List<PersonInterest> Load(int? personId = null, int? id = null)
        {
            try
            {
                if (personId != null && id != null) { throw new Exception("Both personid and id are not allowed."); }
                List<PersonInterest> list = new List<PersonInterest>();

                using (MatchMakerEntities dc = new MatchMakerEntities())
                {
                    (from pi in dc.tblPersonInterests
                     join i in dc.tblInterests on pi.InterestId equals i.Id
                     where (pi.PersonId == personId || personId == null) && (pi.Id == id || id == null)
                     select new
                     {
                         pi.Id,
                         pi.PersonId,
                         pi.InterestId,
                         InterestName = i.Interest
                     })
                     .ToList()
                    .ForEach(personInterest => list.Add(new PersonInterest
                    {
                        Id = personInterest.Id,
                        PersonId = personInterest.PersonId,
                        InterestId = personInterest.InterestId,
                        InterestName = personInterest.InterestName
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