using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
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
                using (DatingApplEntities dc = new DVDAppEntities())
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
                using (DatingAppEntities dc = new DatingAppEntities())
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
                using (DatingAppEntities dc = new DatingAppEntities())
                {
                    IDbContextTransaction transaction = null;
                    if (rollback) transaction = dc.Database.BeginTransaction();

                    var entity = dc.tblUsers.FirstOrDefault(u => u.Id == user.Id);
                    if (entity != null)
                    {
                        entity.Username = user.UserName;
                        if( !string.IsNullOrEmpty(user.Password) )
                        {
                            entity.Password = user.Password;    
                        }

                        results = dc.SaveChanges();
                        if (rollback) transaction.Rollback();
                    }
                    else
                    {
                        throw new Exception("User not found.");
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
            using (DatingAppEntities dc = new DatingAppEntities())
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
                using (DatingAppEntities dc = new DatingApplEntities())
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
                using (DatingAppEntities dc = new DatingAppEntities())
                {
                    IDbContextTransaction transaction = null;
                    if (rollback) transaction = dc.Database.BeginTransaction();

                    tblUser entity = new tblUser();

                    entity.Id = dc.tblUsers.Any() ? dc.tblUsers.Max(u => u.Id) + 1 : 1;
                    entity.UserName = user.UserName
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
                        using (DatingAppEntities dc = new DatingAppEntities())
                        {
                            tblUser tblUser = dc.tblUsers.FirstOrDefault(u => u.UserId == user.UserId);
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
            using (DatingAppEntities dc = new DatingAppEntities())
            {

                if (!dc.tblUsers.Any())
                {
                    User user = new User
                    {
                        UserName = "test1",
                        Password = "passwordtest1"
                    };
                    Insert(user);

                    user = new User
                    {
                       UserName = "test2",
                       Password = "passwordtest2"
                    };
                    Insert(user);
                }
            }
        }
    }
}

