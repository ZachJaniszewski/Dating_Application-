namespace TMM.DatingApp.BL
{
    public static class PersonHobbyManager
    {
        public static int Insert(int personId,
                                               int hobbyId,
                                               ref int id,
                                               bool rollback = false)
        {
            try
            {
                PersonHobby personHobby = new PersonHobby
                {

                    PersonId = personId,
                    HobbyId = hobbyId
                };

                int results = Insert(personHobby, rollback);

                id = personHobby.Id;

                return results;

            }
            catch
            {
                throw;
            }
        }

        public static int Insert(PersonHobby personHobby, bool rollback = false)
        {
            try
            {
                int results = 0;
                using (MatchMakerEntities dc = new MatchMakerEntities())
                {
                    IDbContextTransaction transaction = null;
                    if (rollback) transaction = dc.Database.BeginTransaction();

                    tblPersonHobby entity = new tblPersonHobby();
                    entity.Id = dc.tblPersonHobbies.Any() ? dc.tblPersonHobbies.Max(ph => ph.Id) + 1 : 1;
                    entity.PersonId = personHobby.PersonId;
                    entity.HobbyId = personHobby.HobbyId;


                    personHobby.Id = entity.Id;
                    dc.tblPersonHobbies.Add(entity);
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


                    tblPersonHobby entity = dc.tblPersonHobbies.First(ph => ph.Id == id);

                    if (entity != null)
                    {
                        dc.tblPersonHobbies.Remove(entity);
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

        public static int DeletePersonHobby(int personId, IEnumerable<int> hobbyIds, bool rollback = false)
        {
            try
            {
                int results = 0;

                using (MatchMakerEntities dc = new MatchMakerEntities())
                {
                    IDbContextTransaction transaction = null;
                    if (rollback) transaction = dc.Database.BeginTransaction();

                    var entitiesToRemove = dc.tblPersonHobbies
                                             .Where(ph => ph.PersonId == personId && hobbyIds.Contains(ph.HobbyId))
                                             .ToList();

                    if (entitiesToRemove.Any())
                    {
                        dc.tblPersonHobbies.RemoveRange(entitiesToRemove);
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

        public static PersonHobby LoadById(int id)
        {

            try
            {
                using (MatchMakerEntities dc = new MatchMakerEntities())
                {
                    tblPersonHobby entity = dc.tblPersonHobbies.First(ph => ph.Id == id);

                    if (entity != null)
                    {
                        return new PersonHobby
                        {
                            Id = entity.Id,
                            PersonId = entity.PersonId,
                            HobbyId = entity.HobbyId,
                            HobbyName = dc.tblHobbies.First(h => h.Id == entity.HobbyId).Hobby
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

        public static List<PersonHobby> Load(int? personId = null, int? id = null)
        {
            try
            {
                if (personId != null && id != null) { throw new Exception("Both personid and id are not allowed."); }
                List<PersonHobby> list = new List<PersonHobby>();

                using (MatchMakerEntities dc = new MatchMakerEntities())
                {
                    (from pi in dc.tblPersonHobbies
                     join h in dc.tblHobbies on pi.HobbyId equals h.Id
                     where (pi.PersonId == personId || personId == null) && (pi.Id == id || id == null)
                     select new
                     {
                         pi.Id,
                         pi.PersonId,
                         pi.HobbyId,
                         HobbyName = h.Hobby
                     })
                     .ToList()
                    .ForEach(personHobby => list.Add(new PersonHobby
                    {
                        Id = personHobby.Id,
                        PersonId = personHobby.PersonId,
                        HobbyId = personHobby.HobbyId,
                        HobbyName = personHobby.HobbyName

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