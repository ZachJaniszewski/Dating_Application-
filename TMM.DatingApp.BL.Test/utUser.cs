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
        [ClassInitialize]
        public static void ClassInit(TestContext context)
        {
            UserManager.Seed();
        }

        [TestMethod]
        public void LoginSucessfulTest()
        {
            Assert.IsTrue(UserManager.Login(new User { UserName = "Test", Password = "Test" }));
        }

        [TestMethod]
        public void InsertTest()
        {
            User newUser = new User { UserName = "newUser", Password = "password" };
            int expected = 1;

            int actual = UserManager.Insert(newUser, true);

            Assert.AreEqual(expected, actual);


        }

        [TestMethod]
        public void LoadTest()
        {
            List<User> users = UserManager.Load();
            var userExists = users.Any(u => u.UserName == "Test");
            Assert.IsTrue(userExists);
        }



        [TestMethod]
        public void LoginFailureNoUserId()
        {
            try
            {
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
                Assert.IsFalse(UserManager.Login(new User { UserName = "Test", Password = "wrongpass" }));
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
                Assert.IsFalse(UserManager.Login(new User { UserName = "nouser", Password = "Test" }));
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
                Assert.IsFalse(UserManager.Login(new User { UserName = "Test", Password = "" }));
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
