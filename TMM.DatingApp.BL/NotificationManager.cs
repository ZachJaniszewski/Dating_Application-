using Microsoft.EntityFrameworkCore.Storage;
using System;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TMM.DatingApp.BL.Models;
using TMM.DatingApp.PL;


namespace TMM.DatingApp.BL
{
    public static class NotificationManager
    {

        public static int Insert(string type,
                                  int senderId,
                                  int receiverId,
                                  ref int id,
                                  bool rollback = false)
        {
            try
            {
                Notification notification = new Notification
                {
                    Type = type,
                    SenderId = senderId,
                    ReceiverId = receiverId,
                    DateSent = new DateTime()
                };

                int results = Insert(notification, rollback);

                id = notification.Id;

                return results;

            }
            catch
            {
                throw;
            }
        }

        public static int Insert(Notification notification, bool rollback = false)
        {
            try
            {
                int results = 0;
                using (MatchMakerEntities dc = new MatchMakerEntities())
                {
                    IDbContextTransaction transaction = null;
                    if (rollback) transaction = dc.Database.BeginTransaction();

                    tblNotification entity = new tblNotification();
                    entity.Id = dc.tblNotifications.Any() ? dc.tblNotifications.Max(h => h.Id) + 1 : 1;
                    entity.Type = notification.Type;
                    entity.SenderId = notification.SenderId;
                    entity.RecieverId = notification.ReceiverId;
                    entity.DateSent = DateTime.Now;

                    notification.Id = entity.Id;
                    dc.tblNotifications.Add(entity);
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

        public static int Update(Notification notification, bool rollback = false)
        {
            try
            {
                int results = 0;
                using (MatchMakerEntities dc = new MatchMakerEntities())
                {

                    IDbContextTransaction transaction = null;
                    if (rollback) transaction = dc.Database.BeginTransaction();

                    tblNotification entity = dc.tblNotifications.FirstOrDefault(h => h.Id == notification.Id);

                    if (entity != null)
                    {
                        entity.Type = notification.Type;
                        entity.SenderId = notification.SenderId;
                        entity.RecieverId = notification.ReceiverId;
                        entity.DateSent = notification.DateSent;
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


                    tblNotification entity = dc.tblNotifications.FirstOrDefault(h => h.Id == id);

                    if (entity != null)
                    {
                        dc.tblNotifications.Remove(entity);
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

        public static Notification LoadById(int id)
        {

            try
            {
                using (MatchMakerEntities dc = new MatchMakerEntities())
                {
                    tblNotification entity = dc.tblNotifications.FirstOrDefault(h => h.Id == id);

                    if (entity != null)
                    {
                        return new Notification
                        {
                            Id = entity.Id,
                            Type = entity.Type,
                            SenderId = entity.SenderId,
                            ReceiverId = entity.RecieverId,
                            DateSent = entity.DateSent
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

        public static List<Notification> Load(int? recieverId = null)
        {
            try
            {
                List<Notification> list = new List<Notification>();

                using (MatchMakerEntities dc = new MatchMakerEntities())
                {
                    (from n in dc.tblNotifications
                     where n.RecieverId == recieverId
                     select new
                     {
                         n.Id,
                         n.Type,
                         n.SenderId,
                         n.RecieverId,
                         n.DateSent
                     })  
                    .ToList()
                     .ForEach(notification => list.Add(new Notification
                     {
                         Id = notification.Id,
                         Type = notification.Type,
                         SenderId = notification.SenderId,
                         ReceiverId = notification.RecieverId,
                         DateSent = notification.DateSent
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