namespace TMM.DatingApp.BL
{
    public static class MessageManager
    {
        public static int Insert(int matchId,
                                      int senderId,
                                      string content,
                                      Boolean isRead,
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
                    IsRead = isRead,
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

                    tblMessage entity = dc.tblMessages.First(ms => ms.Id == message.Id);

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
                    tblMessage entity = dc.tblMessages.First(ms => ms.Id == id);

                    if (entity != null)
                    {
                        return new Message
                        {
                            Id = entity.Id,
                            MatchId = entity.MatchId,
                            SenderId = entity.SenderId,
                            Content = entity.Message,
                            IsRead = entity.IsRead,
                            DateSent = entity.DateSent,
                            //SenderProfile = PersonProfileManager.LoadById(entity.senderid),
                            //match = matchmanager.loadbyid(entity.matchid)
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

        public static List<Message> LoadMessagesSorted(int matchId, int userId, bool isSent = true)
        {
            //Grabs all messages sent or recieved by the User
            try
            {
                List<Message> allMessages = Load(matchId);
                if (allMessages.Count < 0) return new List<Message>();

                PersonProfile profile = PersonProfileManager.LoadByUserId(userId);
                if (profile == null) throw new Exception("User not found");

                List<Message> Messages = new List<Message>();
                //foreach (Message message in allMessages)
                //{
                //    if (isSent && message.SenderProfile.Id == profile.Id)
                //    {
                //        //Grab all messages sent by User
                //        Messages.Add(message);
                //    }
                //    else if(!isSent && message.SenderProfile.Id != profile.Id)
                //    {
                //        //Grab all messages recieved by User
                //        Messages.Add(message);
                //    } 
                //}

                //Sort by date before returning
                //If date is not in desired order, replace with Messages.OrderByDescending(...
                List<Message> results = Messages.OrderBy(o => o.DateSent).ToList();

                return results;
            }
            catch (Exception)
            {

                throw;
            }
        }

        public static List<Message> Load(int? matchid = null)
        {
            try
            {
                List<Message> list = new List<Message>();

                using (MatchMakerEntities dc = new MatchMakerEntities())
                {
                    (from ms in dc.tblMessages
                     join pf in dc.tblPersonProfiles on ms.SenderId equals pf.Id
                     where ms.MatchId == matchid || matchid == null
                     select new
                     {
                         ms.Id,
                         ms.MatchId,
                         ms.SenderId,
                         ms.Message,
                         ms.IsRead,
                         ms.DateSent
                     })
                     .Distinct()
                     .ToList()
                     .ForEach(message => list.Add(new Message
                     {
                         Id = message.Id,
                         MatchId = message.MatchId,
                         SenderId = message.SenderId,
                         Content = message.Message,
                         IsRead = message.IsRead,
                         DateSent = message.DateSent,
                         //Match = MatchManager.LoadById(message.MatchId),
                         //SenderProfile = PersonProfileManager.LoadById(message.SenderId)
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

