using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using TMM.DatingApp.BL.Models;

namespace TMM.DatingApp.BL
{
    public class LoginFailureException : Exception
    {
        public LoginFailureException() : base("Cannot log in with these credentials.  Your IP Address has been saved.")
        {

        }
        public LoginFailureException(string message) : base(message)
        {

        }

    }
    public class UserManager
    {

        public static string GetHash(string password)
        {
            using (var hasher = SHA1.Create())
            {
                var hashbytes = Encoding.UTF8.GetBytes(password);
                return Convert.ToBase64String(hasher.ComputeHash(hashbytes));
            }
        }


        public static User LoadById(int id)
        {
            try
            {
                using (MatchMakerEntities dc = new MatchMakerEntities())
                {
                    var tblUser = dc.tblUsers.FirstOrDefault(u => u.Id == id);
                    if (tblUser != null)
                    {
                        return new User
                        {
                            Id = tblUser.Id,
                            UserName = tblUser.UserName,
                            Password = tblUser.Password,
                            
                        };
                    }
                    else
                    {
                        throw new Exception("User not found.");
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static List<User> Load()
        {
            try
            {
                using (MatchMakerEntities dc = new MatchMakerEntities())
                {
                    var users = dc.tblUsers.Select(u => new User
                    {
                        Id = u.Id,
                        UserName = u.UserName,
                       
                    }).ToList();

                    return users;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static int Update(User user, bool rollback = false)
        {
            try
            {
                int results = 0;
                using (MatchMakerEntities dc = new MatchMakerEntities())
                {
                    IDbContextTransaction transaction = null;
                    if (rollback) transaction = dc.Database.BeginTransaction();

                    var entity = dc.tblUsers.FirstOrDefault(u => u.Id == user.Id);
                    if (entity != null)
                    {
                        entity.UserName = user.UserName;
                        if( !string.IsNullOrEmpty(user.Password) )
                        {
                            entity.Password = user.Password;    
                        }

                        results = dc.SaveChanges();
                        if (rollback) transaction.Rollback();
                    }
                    else
                    {
                        throw new Exception();
                    }
                }
                return results;
            }
            catch (Exception)
            {
                throw;
            }
        }
        public static void HashExistingPasswords()
        {
            using (MatchMakerEntities dc = new MatchMakerEntities())
            {
                var users = dc.tblUsers.ToList();
                foreach (var user in users)
                {
                    user.Password = GetHash(user.Password);
                }
                dc.SaveChanges();
            }
        }



        public static int DeleteAll()
        {
            try
            {
                using (MatchMakerEntities dc = new MatchMakerEntities())
                {
                    dc.tblUsers.RemoveRange(dc.tblUsers.ToList());
                    return dc.SaveChanges();
                }
            }
            catch (Exception)
            {

                throw;
            }
        }

        public static int Insert(User user, bool rollback = false)
        {
            try
            {
                int results = 0;
                using (MatchMakerEntities dc = new MatchMakerEntities())
                {
                    // Check for duplicate name
                    if (dc.tblUsers.Any(u => u.UserName.ToLower() == user.UserName.ToLower()))
                    {
                        throw new Exception("Username already exists.");
                    }

                    IDbContextTransaction transaction = null;
                    if (rollback) transaction = dc.Database.BeginTransaction();

                    tblUser entity = new tblUser();

                    entity.Id = dc.tblUsers.Any() ? dc.tblUsers.Max(u => u.Id) + 1 : 1;
                    entity.UserName = user.UserName;
                    entity.Password = GetHash(user.Password);

                    // IMPORTANT - BACK FILL THE ID
                    user.Id = entity.Id;

                    dc.tblUsers.Add(entity);
                    results = dc.SaveChanges();

                    if (rollback) transaction.Rollback();
                }

                return results;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static bool Login(User user)
        {
            try
            {
                if (!string.IsNullOrEmpty(user.UserName))
                {
                    if (!string.IsNullOrEmpty(user.Password))
                    {
                        using (MatchMakerEntities dc = new MatchMakerEntities())
                        {
                            tblUser tblUser = dc.tblUsers.FirstOrDefault(u => u.UserName == user.UserName);
                            if (tblUser != null)
                            {
                                if (tblUser.Password == GetHash(user.Password))
                                {
                                    // Login successful
                                    user.Id = tblUser.Id;
                                    return true;
                                }
                                else
                                {
                                    throw new LoginFailureException();
                                }
                            }
                            else
                            {
                                throw new LoginFailureException("UserId was not found.");
                            }
                        }
                    }
                    else
                    {
                        throw new LoginFailureException("Password was not set.");
                    }
                }
                else
                {
                    throw new LoginFailureException("UserId was not set.");
                }
            }
            catch (LoginFailureException)
            {
                throw;
            }
            catch (Exception)
            {

                throw;
            }
        }

        public static void Seed()
        {
            using (var dc = new MatchMakerEntities())
            {
                if (dc.tblUsers.Any()) return;   // already seeded

                // ─── original six ──────────────────────────────────────────────────────────
                Insert(new User { UserName = "Test", Password = "Test" });
                Insert(new User { UserName = "StevenJirschele", Password = "StevenJirschele" });
                Insert(new User { UserName = "MikaylaPeach", Password = "mpeach" });
                Insert(new User { UserName = "ZachJaniszewski", Password = "ZachJaniszewski" });
                Insert(new User { UserName = "DuskoMilanovik", Password = "DuskoMilanovik" });
                Insert(new User { UserName = "MichaelDessables", Password = "MichaelDessables" });

                // ─── new 34 users (Ids 7-40) – keep **this** order ─────────────────────────
                Insert(new User { UserName = "MichaelSmith", Password = "MichaelSmith" }); // 7
                Insert(new User { UserName = "JessicaThompson", Password = "JessicaThompson" }); // 8
                Insert(new User { UserName = "WilliamMiller", Password = "WilliamMiller" }); // 9
                Insert(new User { UserName = "EmilyMiller", Password = "EmilyMiller" }); // 10
                Insert(new User { UserName = "DanielMiller", Password = "DanielMiller" }); // 11
                Insert(new User { UserName = "PatriciaWilson", Password = "PatriciaWilson" }); // 12
                Insert(new User { UserName = "PaulGarcia", Password = "PaulGarcia" }); // 13
                Insert(new User { UserName = "BarbaraWhite", Password = "BarbaraWhite" }); // 14
                Insert(new User { UserName = "AnthonyDavis", Password = "AnthonyDavis" }); // 15
                Insert(new User { UserName = "MichelleAnderson", Password = "MichelleAnderson" }); // 16
                Insert(new User { UserName = "DonaldWilliams", Password = "DonaldWilliams" }); // 17
                Insert(new User { UserName = "MargaretThomas", Password = "MargaretThomas" }); // 18
                Insert(new User { UserName = "JosephWilliams", Password = "JosephWilliams" }); // 19
                Insert(new User { UserName = "LindaWhite", Password = "LindaWhite" }); // 20
                Insert(new User { UserName = "PaulHarris", Password = "PaulHarris" }); // 21
                Insert(new User { UserName = "JessicaDavis", Password = "JessicaDavis" }); // 22
                Insert(new User { UserName = "WilliamJennings", Password = "WilliamJennings" }); // 23
                Insert(new User { UserName = "JenniferRobinson", Password = "JenniferRobinson" }); // 24
                Insert(new User { UserName = "ChristopherWilson", Password = "ChristopherWilson" }); // 25
                Insert(new User { UserName = "SarahBrown", Password = "SarahBrown" }); // 26
                Insert(new User { UserName = "ThomasJones", Password = "ThomasJones" }); // 27
                Insert(new User { UserName = "SarahJohnson", Password = "SarahJohnson" }); // 28
                Insert(new User { UserName = "JohnThomas", Password = "JohnThomas" }); // 29
                Insert(new User { UserName = "JessicaJennings", Password = "JessicaJennings" }); // 30
                Insert(new User { UserName = "JosephMiller", Password = "JosephMiller" }); // 31
                Insert(new User { UserName = "DonnaAnderson", Password = "DonnaAnderson" }); // 32
                Insert(new User { UserName = "MatthewMartinez", Password = "MatthewMartinez" }); // 33
                Insert(new User { UserName = "KimberlyTaylor", Password = "KimberlyTaylor" }); // 34
                Insert(new User { UserName = "AnthonyMartinez", Password = "AnthonyMartinez" }); // 35
                Insert(new User { UserName = "JessicaMiller", Password = "JessicaMiller" }); // 36
                Insert(new User { UserName = "JamesJones", Password = "JamesJones" }); // 37
                Insert(new User { UserName = "DonnaHarris", Password = "DonnaHarris" }); // 38
                Insert(new User { UserName = "ChristopherAnderson", Password = "ChristopherAnderson" }); // 39
                Insert(new User { UserName = "BettyJackson", Password = "BettyJackson" }); // 40
            }
        }
    }
}

