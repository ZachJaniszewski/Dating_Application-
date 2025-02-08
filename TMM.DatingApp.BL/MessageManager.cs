//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using TMM.DatingApp.BL.Models;

//namespace TMM.DatingApp.BL
//{
//    public static class MessageManager
//    {
//        public static int Insert(string matchId,
//                                      string senderId,
//                                      int message,
//                                      string id,
//                                      bool rollback = false)
//        {
//            try
//            {
//                Message msg = new Message
//                {

//                    MatchId = matchId,
//                    SenderId = senderId,
//                    Content = message,
//                    IsRead = false,
//                    DateSent = DateTime.Now,
//                };

//                int results = Insert(msg, rollback);

//                id = msg.Id;

//                return results;

//            }
//            catch
//            {
//                throw;
//            }
//        }

//        public static int Insert(Message message, bool rollback = false)
//        {
//            try
//            {
//                int results = 0;
//                using (MatchMakerEntities dc = new.MatchMakerEntities())
//                {
//                    IDbContextTransaction transaction = null;
//                    if (rollback) transaction = dc.Database.BeginTransaction();

//                    tblMessage entity = new tblMessage();
//                    entity.Id = dc.tblMessages.Any() ? dc.tblMessages.Max(s => s.Id) + 1 : 1;
//                    entity.MatchId = message.MatchId;
//                    entity.SenderId = message.SenderId;
//                    entity.Message = message.Content;
//                    entity.IsRead = message.IsRead;
//                    entity.DateSent = DateTime.Now;

//                    message.Id = entity.Id;
//                    dc.tblMessages.Add(entity);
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

//        public static int Update(Message message, bool rollback = false)
//        {
//            try
//            {
//                int results = 0;
//                using (MatchMakerEntities dc = new.MatchMakerEntities())
//                {

//                    IDbContextTransaction transaction = null;
//                    if (rollback) transaction = dc.Database.BeginTransaction();

//                    tblMessage entity = dc.tblmessages.FirstorDefault(s => s.Id == message.Id);

//                    if (entity != null)
//                    {
//                        entity.MatchId = message.MatchId;
//                        entity.SenderId = message.SenderId;
//                        entity.Message = message.Content;
//                        entity.IsRead = message.IsRead;
//                        entity.DateSent = DateTime.Now;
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


//                    tblMessage entity = dc.tblMessages.FirstOrDefault(s => s.Id == id);

//                    if (entity != null)
//                    {
//                        dc.tblMessages.Remove(entity);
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

//        public static Message LoadById(int id)
//        {

//            try
//            {
//                using (MatchMakerEntities dc = new MatchMakerEntities())
//                {
//                    tblPersonProfile entity = dc.tblPersonProfiles.FirstOrDefault(s => s.Id == id);

//                    if (entity != null)
//                    {
//                        return new Message
//                        {
//                           Id = entity.Id,
//                           MatchId = entity.MatchId,
//                           SenderId = entity.SenderId,
//                           Content = entity.Message,
//                           IsRead = entity.IsRead,
//                           DateSent = entity.DateSent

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

//        public static List<Message> Load()
//        {
//            try
//            {
//                List<Message> list = new List<Message>();

//                using (MatchMakerEntities dc = new MatchMakerEntities())
//                {
//                    (from s in dc.tblMessages
//                     select new
//                     {
//                         s.Id,
//                         s.MatchId,
//                         s.SenderId,
//                         s.Message,
//                         s.IsRead, 
//                         s.DateSent,






//                     });

//                     .ToList()
//                     .ForEach(message => list.Add(new Message
//                     {
//                        Id = message.Id,
//                        MatchId = message.MatchId,
//                        SenderId = message.SenderId,
//                        Content = message.Message,  
//                        IsRead = message.IsRead,
//                        DateSent = message.DateSent,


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

