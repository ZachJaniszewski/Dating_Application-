using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TMM.DatingApp.BL.Models;
using TMM.DatingApp.PL;

namespace TMM.DatingApp.BL
{
    public static class LocationManager
    {
        public static int Insert(string address,
                                string city,
                                string state,
                                string zip,
                                string phone,
                                int rating,
                                ref int id,
                                bool rollback = false)
        {
            try
            {
                Location location= new Location
                {
                    Address = address,
                    City = city,
                    State = state,
                    Zip = zip,
                    Phone = phone,
                    Rating = rating
                };

                int results = Insert(location, rollback);

                id = location.Id;

                return results;

            }
            catch
            {
                throw;
            }
        }

        public static int Insert(Location location, bool rollback = false)
        {
            try
            {
                int results = 0;
                using (MatchMakerEntities dc = new MatchMakerEntities())
                {
                    IDbContextTransaction transaction = null;
                    if (rollback) transaction = dc.Database.BeginTransaction();

                    tblLocation entity = new tblLocation();
                    entity.Id = dc.tblLocations.Any() ? dc.tblLocations.Max(l => l.Id) + 1 : 1;
                    entity.Address = location.Address;
                    entity.City = location.City;
                    entity.State = location.State;
                    entity.Zip = location.Zip;
                    entity.Phone = location.Phone;
                    entity.Rating = location.Rating;

                    location.Id = entity.Id;
                    dc.tblLocations.Add(entity);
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

        public static int Update(Location location, bool rollback = false)
        {
            try
            {
                int results = 0;
                using (MatchMakerEntities dc = new MatchMakerEntities())
                {

                    IDbContextTransaction transaction = null;
                    if (rollback) transaction = dc.Database.BeginTransaction();

                    tblLocation entity = dc.tblLocations.FirstOrDefault(l => l.Id == location.Id);

                    if (entity != null)
                    {
                        entity.Address = location?.Address;
                        entity.City = location?.City;
                        entity.State = location?.State;
                        entity.Zip = location?.Zip;
                        entity.Phone = location?.Phone;
                        entity.Rating = location?.Rating ?? 0;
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


                    tblLocation entity = dc.tblLocations.FirstOrDefault(l => l.Id == id);

                    if (entity != null)
                    {
                        dc.tblLocations.Remove(entity);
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

        public static Location LoadById(int id)
        {

            try
            {
                using (MatchMakerEntities dc = new MatchMakerEntities())
                {
                    tblLocation entity = dc.tblLocations.FirstOrDefault(l => l.Id == id);

                    if (entity != null)
                    {
                        return new Location
                        {
                            Id = entity.Id,
                            Address = entity.Address,
                            City = entity.City,
                            State = entity.State,
                            Zip = entity.Zip,
                            Phone = entity.Phone,
                            Rating = entity.Rating ?? 0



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

        public static List<Location> Load()
        {
            try
            {
                List<Location> list = new List<Location>();

                using (MatchMakerEntities dc = new MatchMakerEntities())
                {
                    (from l in dc.tblLocations
                     select new
                     {
                         l.Id,
                         l.Address,
                         l.City,
                         l.State,
                         l.Zip,
                         l.Phone,
                         l.Rating
                     

                     })
                    .ToList()
                     .ForEach(location => list.Add(new Location
                     {
                         Id = location.Id,
                         Address = location.Address,
                         City = location.City,
                         State = location.State,
                         Zip = location.Zip,
                         Phone = location.Phone,
                         Rating = location.Rating ?? 0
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
