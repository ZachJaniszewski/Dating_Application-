using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using TMM.DatingApp.BL.Models;
using TMM.DatingApp.PL;


namespace TMM.DatingApp.BL
{
    public static class MessageManager
    {
        public static int Insert(int matchId,
                                      int senderId,
                                      string content,
                                      ref int id,
                                      bool rollback = false)
        {
            try
            {
                Message message = new Message
                {

                    MatchId = matchId,
                    SenderId = senderId,
                    Content = content,
                    IsRead = false,
                    DateSent = DateTime.Now,
                };

                int results = Insert(message, rollback);

                id = message.Id;

                return results;

            }
            catch
            {
                throw;
            }
        }

        public static int Insert(Message message, bool rollback = false)
        {
            try
            {
                int results = 0;
                using (MatchMakerEntities dc = new MatchMakerEntities())
                {
                    IDbContextTransaction transaction = null;
                    if (rollback) transaction = dc.Database.BeginTransaction();

                    tblMessage entity = new tblMessage();
                    entity.Id = dc.tblMessages.Any() ? dc.tblMessages.Max(ms => ms.Id) + 1 : 1;
                    entity.MatchId = message.MatchId;
                    entity.SenderId = message.SenderId;
                    entity.Message = message.Content;
                    entity.IsRead = message.IsRead;
                    entity.DateSent = DateTime.Now;

                    message.Id = entity.Id;
                    dc.tblMessages.Add(entity);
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

        public static int Update(Message message, bool rollback = false)
        {
            try
            {
                int results = 0;
                using (MatchMakerEntities dc = new MatchMakerEntities())
                {

                    IDbContextTransaction transaction = null;
                    if (rollback) transaction = dc.Database.BeginTransaction();

                    tblMessage entity = dc.tblMessages.FirstOrDefault(ms => ms.Id == message.Id);

                    if (entity != null)
                    {
                        entity.MatchId = message.MatchId;
                        entity.SenderId = message.SenderId;
                        entity.Message = message.Content;
                        entity.IsRead = message.IsRead;
                        entity.DateSent = DateTime.Now;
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


                    tblMessage entity = dc.tblMessages.FirstOrDefault(ms => ms.Id == id);

                    if (entity != null)
                    {
                        dc.tblMessages.Remove(entity);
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

        public static Message LoadById(int id)
        {

            try
            {
                using (MatchMakerEntities dc = new MatchMakerEntities())
                {
                    tblMessage entity = dc.tblMessages.FirstOrDefault(ms => ms.Id == id);

                    if (entity != null)
                    {
                        return new Message
                        {
                            Id = entity.Id,
                            MatchId = entity.MatchId ?? 0,
                            SenderId = entity.SenderId ?? 0,
                            Content = entity.Message,
                            IsRead = entity.IsRead ?? false,
                            DateSent = entity.DateSent ?? DateTime.Now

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

        public static List<Message> Load()
        {
            try
            {
                List<Message> list = new List<Message>();

                using (MatchMakerEntities dc = new MatchMakerEntities())
                {
                    (from ms in dc.tblMessages
                     select new
                     {
                         ms.Id,
                         ms.MatchId,
                         ms.SenderId,
                         ms.Message,
                         ms.IsRead,
                         ms.DateSent,

                     })
                     .ToList()
                     .ForEach(message => list.Add(new Message
                     {
                         Id = message.Id,
                         MatchId = message.MatchId ?? 0,
                         SenderId = message.SenderId ?? 0,
                         Content = message.Message,
                         IsRead = message.IsRead ?? false,
                         DateSent = message.DateSent ?? DateTime.Now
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

