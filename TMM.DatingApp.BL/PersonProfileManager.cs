namespace TMM.DatingApp.BL
{
    public static class PersonProfileManager
    {
        public static int Insert(string firstName,
                                   string lastName,
                                   int userId,
                                   string profilPicture,
                                   string email,
                                   string bio,
                                   string gender,
                                   int age,
                                   DateTime birthday,
                                   ref int id,
                                   double? homeLatitude = null,
                                   double? homeLongitude = null,
                                   string homeLocationName = null,
                                   string jobTitle = null,
                                   bool rollback = false)
        {
            try
            {
                PersonProfile profile = new PersonProfile
                {

                    FirstName = firstName,
                    LastName = lastName,
                    UserId = userId,
                    ProfilePicture = profilPicture,
                    Email = email,
                    Bio = bio,
                    Gender = gender,
                    Age = age,
                    Birthday = birthday,
                    HomeLatitude = homeLatitude,
                    HomeLongitude = homeLongitude,
                    HomeLocationName = homeLocationName,
                    JobTitle = jobTitle
                };

                int results = Insert(profile, rollback);

                id = profile.Id;

                return results;

            }
            catch
            {
                throw;
            }
        }

        public static int Insert(PersonProfile profile, bool rollback = false)
        {
            try
            {
                int results = 0;
                using (MatchMakerEntities dc = new MatchMakerEntities())
                {
                    IDbContextTransaction transaction = null;
                    if (rollback) transaction = dc.Database.BeginTransaction();

                    tblPersonProfile entity = new tblPersonProfile();
                    entity.Id = dc.tblPersonProfiles.Any() ? dc.tblPersonProfiles.Max(pp => pp.Id) + 1 : 1;
                    entity.FirstName = profile.FirstName;
                    entity.LastName = profile.LastName;
                    entity.UserId = profile.UserId;
                    entity.ProfilePicture = profile.ProfilePicture;
                    entity.Email = profile.Email;
                    entity.Bio = profile.Bio;
                    entity.Gender = profile.Gender;
                    entity.Age = profile.Age;
                    entity.Birthday = (DateTime)profile.Birthday!;
                    entity.HomeLatitude = 0.0;
                    entity.HomeLongitude = 0.0;
                    entity.HomeLocationName = "";
                    entity.JobTitle = profile.JobTitle;

                    profile.Id = entity.Id;
                    dc.tblPersonProfiles.Add(entity);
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

        //public static int Update(PersonProfile profile, bool rollback = false)
        //{
        //    try
        //    {
        //        int results = 0;
        //        using (MatchMakerEntities dc = new MatchMakerEntities())
        //        {

        //            IDbContextTransaction transaction = null;
        //            if (rollback) transaction = dc.Database.BeginTransaction();

        //            tblPersonProfile entity = dc.tblPersonProfiles.First(pp => pp.Id == profile.Id);

        //            if (entity != null)
        //            {
        //                entity.FirstName = profile.FirstName;
        //                entity.LastName = profile.LastName;
        //                entity.UserId = profile.UserId;
        //                entity.ProfilePicture = profile.ProfilePicture;
        //                entity.Email = profile.Email;
        //                entity.Bio = profile.Bio;
        //                entity.Gender = profile.Gender;
        //                entity.Age = profile.Age;
        //                results = dc.SaveChanges();
        //            }
        //            else
        //            {
        //                throw new Exception("Row does not exit");
        //            }

        //            if (rollback) transaction.Rollback();

        //        }
        //        return results;
        //    }
        //    catch (Exception)
        //    {
        //        throw;
        //    }

        //}

            public static int Update(PersonProfile profile, bool rollback = false)
            {
                try
                {
                    int results = 0;
                    using (MatchMakerEntities dc = new MatchMakerEntities())
                    {
                        IDbContextTransaction transaction = null;
                        if (rollback) transaction = dc.Database.BeginTransaction();

                        var entity = dc.tblPersonProfiles.FirstOrDefault(p => p.Id == profile.Id);
                        if (entity != null)
                        {
                            entity.FirstName = profile.FirstName;
                            entity.LastName = profile.LastName;
                            entity.Email = profile.Email;
                            entity.Bio = profile.Bio;
                            entity.Gender = profile.Gender;
                            entity.Age = profile.Age;
                            entity.Birthday = (DateTime)profile.Birthday!;
                            entity.HomeLatitude = profile.HomeLatitude;
                            entity.HomeLongitude = profile.HomeLongitude;
                            entity.HomeLocationName = profile.HomeLocationName;
                            entity.JobTitle = profile.JobTitle;

                        if (!string.IsNullOrEmpty(profile.ProfilePicture)) entity.ProfilePicture = profile.ProfilePicture;

                            results = dc.SaveChanges();

                            if (rollback) transaction.Rollback(); 
                        }
                        else
                        {
                            throw new Exception($"Profile with ID {profile.Id} not found.");
                        }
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


                    tblPersonProfile entity = dc.tblPersonProfiles.First(u => u.Id == id);

                    if (entity != null)
                    {
                        dc.tblPersonProfiles.Remove(entity);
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

        public static PersonProfile LoadById(int id)
        {

            try
            {
                using (MatchMakerEntities dc = new MatchMakerEntities())
                {
                    tblPersonProfile entity = dc.tblPersonProfiles.FirstOrDefault(p => p.Id == id);

                    if (entity != null)
                    {
                        return new PersonProfile
                        {
                            Id = entity.Id,
                            FirstName = entity.FirstName,
                            LastName = entity.LastName,
                            UserId = entity.UserId,
                            ProfilePicture = entity.ProfilePicture,
                            Email = entity.Email,
                            Bio = entity.Bio,
                            Gender = entity.Gender,
                            Age = entity.Age,
                            Birthday = entity.Birthday,
                            JobTitle = entity.JobTitle,
                            HomeLatitude = entity.HomeLatitude,
                            HomeLongitude = entity.HomeLongitude,
                            HomeLocationName = entity.HomeLocationName,
                            PersonFoods = PersonFoodManager.Load(entity.Id),
                            PersonHobbies = PersonHobbyManager.Load(entity.Id),
                            PersonInterests = PersonInterestManager.Load(entity.Id),
                            Foods = LoadFoods(PersonFoodManager.Load(entity.Id).Select(f => f.FoodId)),
                            Hobbies = LoadHobbies(PersonHobbyManager.Load(entity.Id).Select(f => f.HobbyId)),
                            Interests = LoadInterests(PersonInterestManager.Load(entity.Id).Select(f => f.InterestId)),
                            User = UserManager.LoadById(entity.UserId),
                            RejectionList = RejectionManager.Load(entity.UserId)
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

        public static List<PersonProfile> Load()
        {
            try
            {
                List<PersonProfile> list = new List<PersonProfile>();

                using (MatchMakerEntities dc = new MatchMakerEntities())
                {
                    (from p in dc.tblPersonProfiles
                     select new
                     {
                         p.Id,
                         p.FirstName,
                         p.LastName,
                         p.UserId,
                         p.ProfilePicture,
                         p.Email,
                         p.Bio,
                         p.Age,
                         p.Gender,
                         p.JobTitle,
                         p.Birthday,
                         p.HomeLatitude,
                         p.HomeLongitude,
                         p.HomeLocationName,
                         p.JobTitle
                     })
                     .ToList()
                     .ForEach(profile => list.Add(new PersonProfile
                     {
                         Id = profile.Id,
                         FirstName = profile.FirstName,
                         LastName = profile.LastName,
                         UserId = profile.UserId,
                         ProfilePicture = profile.ProfilePicture,
                         Email = profile.Email,
                         Bio = profile.Bio,
                         Gender = profile.Gender,
                         Age = profile.Age,
                         JobTitle = profile.JobTitle,
                         Birthday = profile.Birthday,
                         HomeLatitude = profile.HomeLatitude,
                         HomeLongitude = profile.HomeLongitude,
                         HomeLocationName = profile.HomeLocationName,
                         JobTitle = profile.JobTitle,
                         PersonFoods = PersonFoodManager.Load(profile.Id),
                         PersonHobbies = PersonHobbyManager.Load(profile.Id),
                         PersonInterests = PersonInterestManager.Load(profile.Id),
                         Foods = LoadFoods(PersonFoodManager.Load(profile.Id).Select(f => f.FoodId)),
                         Hobbies = LoadHobbies(PersonHobbyManager.Load(profile.Id).Select(f => f.HobbyId)),
                         Interests = LoadInterests(PersonInterestManager.Load(profile.Id).Select(f => f.InterestId)),
                         User = UserManager.LoadById(profile.UserId),
                         RejectionList = RejectionManager.Load(profile.Id)
                     }));

                }

                return list;
            }
            catch (Exception)
            {

                throw;
            }
        }
        public static List<Food> LoadFoods(IEnumerable<int> personFoodIds)
        {
            try
            {
                List<Food> list = new List<Food>();
                foreach (int id in personFoodIds)
                {
                    list.Add(FoodManager.LoadById(id));
                }
                return list;
            }
            catch (Exception)
            {

                throw;
            }
        }
        public static List<Hobby> LoadHobbies(IEnumerable<int> personHobbyIds)
        {
            try
            {
                List<Hobby> list = new List<Hobby>();
                foreach (int id in personHobbyIds)
                {
                    list.Add(HobbyManager.LoadById(id));
                }
                return list;
            }
            catch (Exception)
            {

                throw;
            }
        }
        public static List<Interest> LoadInterests(IEnumerable<int> personInterestIds)
        {
            try
            {
                List<Interest> list = new List<Interest>();
                foreach (int id in personInterestIds)
                {
                    list.Add(InterestManager.LoadById(id));
                }
                return list;
            }
            catch (Exception)
            {

                throw;
            }
        }

        public static PersonProfile LoadByUserId(int userId)
        {
            try
            {
                using (MatchMakerEntities dc = new MatchMakerEntities())
                {
                    tblPersonProfile entity = dc.tblPersonProfiles.FirstOrDefault(p => p.UserId == userId);

                    if (entity != null)
                    {
                        return new PersonProfile
                        {
                            Id = entity.Id,
                            FirstName = entity.FirstName,
                            LastName = entity.LastName,
                            UserId = entity.UserId,
                            ProfilePicture = entity.ProfilePicture,
                            JobTitle = entity.JobTitle,
                            Email = entity.Email,
                            Bio = entity.Bio,
                            Gender = entity.Gender,
                            Birthday = entity.Birthday,
                            HomeLatitude = entity.HomeLatitude,
                            HomeLongitude = entity.HomeLongitude,
                            HomeLocationName = entity.HomeLocationName,
                            JobTitle = entity.JobTitle,
                            PersonFoods = PersonFoodManager.Load(entity.Id),
                            PersonHobbies = PersonHobbyManager.Load(entity.Id),
                            PersonInterests = PersonInterestManager.Load(entity.Id),
                            Foods = LoadFoods(PersonFoodManager.Load(entity.Id).Select(f => f.FoodId)),
                            Hobbies = LoadHobbies(PersonHobbyManager.Load(entity.Id).Select(f => f.HobbyId)),
                            Interests = LoadInterests(PersonInterestManager.Load(entity.Id).Select(f => f.InterestId)),
                            User = UserManager.LoadById(entity.UserId)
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
    }

}
