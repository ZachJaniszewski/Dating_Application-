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
    public static class PersonHobbyManager
    {
        public static int Insert(int? personId,
                                               int? hobbyId,
                                               ref int id,
                                               bool rollback = false)
        {
            try
            {
                PersonHobby personHobby = new PersonHobby
                {

                    PersonId = personId ?? 0,
                    HobbyId = hobbyId ?? 0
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


                    tblPersonHobby entity = dc.tblPersonHobbies.FirstOrDefault(ph => ph.Id == id);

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

        public static PersonHobby LoadById(int id)
        {

            try
            {
                using (MatchMakerEntities dc = new MatchMakerEntities())
                {
                    tblPersonHobby entity = dc.tblPersonHobbies.FirstOrDefault(ph => ph.Id == id);

                    if (entity != null)
                    {
                        return new PersonHobby
                        {
                            Id = entity.Id,
                            PersonId = entity.PersonId ?? 0,
                            HobbyId = entity.HobbyId ?? 0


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

        public static List<PersonHobby> Load()
        {
            try
            {
                List<PersonHobby> list = new List<PersonHobby>();

                using (MatchMakerEntities dc = new MatchMakerEntities())
                {
                    (from ph in dc.tblPersonHobbies
                     select new
                     {
                         ph.Id,
                         ph.PersonId,
                         ph.HobbyId
                     

                     })
                     .ToList()
                     .ForEach(personHobby => list.Add(new PersonHobby
                     {
                         Id = personHobby.Id,
                         PersonId = personHobby.PersonId ?? 0,
                         HobbyId = personHobby.HobbyId ?? 0

                     }));

                }

                return list;
            }
            catch (Exception)
            {

                throw;
            }


        }

        public static List<PersonHobby> LoadByPersonId(int personId)
        {
            try
            {
                List<PersonHobby> list = new List<PersonHobby>();

                using (MatchMakerEntities dc = new MatchMakerEntities())
                {
                    (from ph in dc.tblPersonHobbies
                     where ph.PersonId == personId
                     select new
                     {
                         ph.Id,
                         ph.PersonId,
                         ph.HobbyId
                     })
                     .ToList()
                     .ForEach(personHobby => list.Add(new PersonHobby
                     {
                         Id = personHobby.Id,
                         PersonId = personHobby.PersonId ?? 0,
                         HobbyId = personHobby.HobbyId ?? 0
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