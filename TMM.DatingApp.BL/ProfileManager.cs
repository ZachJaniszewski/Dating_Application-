//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using TMM.DatingApp.BL.Models;

//namespace TMM.DatingApp.BL
//{
//    public static class ProfileManager
//    {
//        public static int Insert(string firstName,
//                                   string lastName,
//                                   int userId,
//                                   string profilPicture,
//                                   string email, 
//                                   string bio, 
//                                   ref int id,
//                                   bool rollback = false)
//        {
//            try
//            {
//                PersonProfile profile = new PersonProfile
//                {

//                    FirstName = firstName,
//                    LastName = lastName,
//                    UserId = userId,
//                    ProfilePicture = profilPicture,
//                    Email = email,  
//                    Bio = bio,
                
//                };

//                int results = Insert(profile, rollback);

//                id = profile.Id;

//                return results;

//            }
//            catch
//            {
//                throw;
//            }
//        }

//        public static int Insert(PersonProfile profile, bool rollback = false)
//        {
//            try
//            {
//                int results = 0;
//                using (MatchMakerEntities dc = new.MatchMakerEntities())
//                {
//                    IDbContextTransaction transaction = null;
//                    if (rollback) transaction = dc.Database.BeginTransaction();

//                    tblPersonProfile entity = new tblPersonProfile();
//                    entity.Id = dc.tblUsers.Any() ? dc.tblUsers.Max(u => u.Id) + 1 : 1;
//                    entity.FirstName = profile.FirstName;
//                    entity.LastName = profile.LastName;
//                    entity.UserId = profile.UserId;
//                    entity.ProfilePicture = profile.ProfilePicture;
//                    entity.Email = profile.Email;
//                    entity.Bio = profile.Bio;

//                    profile.Id = entity.Id;
//                    dc.tblUsers.Add(entity);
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

//        public static int Update(PersonProfile profile, bool rollback = false)
//        {
//            try
//            {
//                int results = 0;
//                using (MatchMakerEntities dc = new.MatchMakerEntities())
//                {

//                    IDbContextTransaction transaction = null;
//                    if (rollback) transaction = dc.Database.BeginTransaction();

//                    tblPersonProfile entity = dc.tblPersonProfiles.FirstorDefault(p => p.Id == profile.Id);

//                    if (entity != null)
//                    {
//                        entity.FirstName = profile?.FirstName;
//                        entity.LastName = profile?.LastName;
//                        entity.UserId = profile?.UserId;
//                        entity.ProfilePicture = profile?.ProfilePicture;
//                        entity.Email = profile?.Email;
//                        entity.Bio = profile?.Bio;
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


//                    tblPersonProfile entity = dc.tblMPersonProfiles.FirstOrDefault(u => u.Id == id);

//                    if (entity != null)
//                    {
//                        dc.tblPersonProfile.Remove(entity);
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

//        public static PersonProfile LoadById(int id)
//        {

//            try
//            {
//                using (MatchMakerEntities dc = new MatchMakerEntities())
//                {
//                    tblPersonProfile entity = dc.tblPersonProfiles.FirstOrDefault(p => p.Id == id);

//                    if (entity != null)
//                    {
//                        return new PersonProfile
//                        {
//                            Id = entity.Id,
//                            FirstName = entity.FirstName,
//                            LastName = entity.LastName,
//                            UserId = entity.UserId,
//                            ProfilePicture = entity.ProfilePicture,
//                            Email = entity.Email,
//                            Bio = entity.Bio,
                          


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

//        public static List<PersonProfile> Load()
//        {
//            try
//            {
//                List<PersonProfile> list = new List<PersonProfile>();

//                using (MatchMakerEntities dc = new MatchMakerEntities())
//                {
//                    (from p in dc.tblPersonProfiles
//                     select new
//                     {
//                         p.Id,
//                         p.FirstName,
//                         p.LastName,
//                         p.UserId,
//                         p.ProfilePicture,
//                         p.Email,
//                         p.Bio

                       

//                     })
//                     .ToList()
//                     .ForEach( profile=> list.Add(new PersonProfile
//                     {
//                         Id = profile.Id,
//                         FirstName = profile.FirstName,
//                         LastName = profile.LastName,
//                         UserId = profile.UserId,
//                         ProfilePicture = profile.ProfilePicture,
//                         Email = profile.Email,
//                         Bio = profile.Bio
                      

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
