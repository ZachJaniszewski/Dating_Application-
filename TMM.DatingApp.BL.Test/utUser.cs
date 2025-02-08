using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TMM.DatingApp.BL;
using TMM.DatingApp.BL.Models;

namespace TMM.DatingApp.BL.Test
{
   
        [TestClass]
        public class utUser
        {
            [TestMethod]
            public void LoginSucessfulTest()
            {
                Seed();
                Assert.IsTrue(UserManager.Login(new User { UserName = "test1", Password = "passwordtest1" }));
                Assert.IsTrue(UserManager.Login(new User { UserName = "test2", Password = "passwordtest2" }));
            }

            public void Seed()
            {
                UserManager.Seed();
            }

            [TestMethod]
            public void InsertTest()
            {
                User newUser = new User { UserName = "newUser", Password = "password" };
                int expected = 1;

                int actual = UserManager.Insert(newUser);

                Assert.AreEqual(expected, actual);


            }

            [TestMethod]
            public void LoadTest()
            {
                UserManager.DeleteAll();
                UserManager.Seed();
                List<User> users = UserManager.Load();
                var userExists = users.Any(u => u.UserName == "test1");
                Assert.IsTrue(userExists);
            }



            [TestMethod]
            public void LoginFailureNoUserId()
            {
                try
                {
                    Seed();
                    Assert.IsFalse(UserManager.Login(new User { UserName = "", Password = "maple" }));
                }
                catch (LoginFailureException)
                {
                    Assert.IsTrue(true);
                }
                catch (Exception ex)
                {
                    Assert.Fail(ex.Message);
                }
            }
            [TestMethod]
            public void LoginFailureBadPassword()
            {
                try
                {
                    Seed();
                    Assert.IsFalse(UserManager.Login(new User { UserName = "test1", Password = "passwordtest1" }));
                }
                catch (LoginFailureException)
                {
                    Assert.IsTrue(true);
                }
                catch (Exception ex)
                {
                    Assert.Fail(ex.Message);
                }
            }
            [TestMethod]
            public void LoginFailureBadUserId()
            {
                try
                {
                    Seed();
                    Assert.IsFalse(UserManager.Login(new User { UserName = "test1", Password = "passwordtest1" }));
                }
                catch (LoginFailureException)
                {
                    Assert.IsTrue(true);
                }
                catch (Exception ex)
                {
                    Assert.Fail(ex.Message);
                }
            }
            [TestMethod]
            public void LoginFailureNoPassword()
            {
                try
                {
                    Seed();
                    Assert.IsFalse(UserManager.Login(new User { UserName = "test1", Password = "passwordtest1" }));
                }
                catch (LoginFailureException)
                {
                    Assert.IsTrue(true);
                }
                catch (Exception ex)
                {
                    Assert.Fail(ex.Message);
                }
            }
        }
    }
