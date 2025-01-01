using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection.Emit;
using Rule.Dal;
using Rule.DalEfCore.Configuration;

namespace Rule.DalEfCore
{
    public class TimeDal : ITimeDal
    {
        /*  private static readonly List<TimeData> Time = new List<TimeData>
            {
              new TimeData { Timename = "manager", Password = "manager", Roles = new string[] { "ProjectManager" }},
              new TimeData { Timename = "admin", Password = "admin", Roles = new string[] { "Administrator" }}
            };
          */

        private readonly SecurityDBContext db;
       

        public TimeDal(SecurityDBContext context)
        {
            db = context;
        }
        public List<Meal_TimeDto> Fetch()
        {
            var result = from r in db.Meal_Time

                         select new Meal_TimeDto
                         {
                             Id = r.Id,
                             Name = r.Name,
                             Description = r.Description,
                             Created_by = r.Created_by,
                             Created_dt = r.Created_dt,
                             Updated_by = r.Updated_by,
                             Updated_dt = r.Updated_dt

                         };
            
            return result.ToList();
        }


        public Meal_TimeDto Fetch(int id)
        {
            var result = (from r in db.Meal_Time
                          where r.Id == id
                          select new Meal_TimeDto
                          {
                              Id = r.Id,
                              Name = r.Name,
                              Description = r.Description,
                              Created_by = r.Created_by,
                              Created_dt = r.Created_dt,
                              Updated_by = r.Updated_by,
                              Updated_dt = r.Updated_dt



                          }).FirstOrDefault();
            if (result == null)
                throw new DataNotFoundException("Time");
            return result;
        }

        public List<Meal_TimeDto> FetchForName(string Name)
        {
            var result = from r in db.Meal_Time
                         where r.Name.Contains(Name)
                         select new Meal_TimeDto
                         {
                             Id = r.Id,
                             Name = r.Name,
                             Description = r.Description,
                             Created_by = r.Created_by,
                             Created_dt = r.Created_dt,
                             Updated_by = r.Updated_by,
                             Updated_dt = r.Updated_dt


                         };
            return result.ToList();
        }

        public bool Exists(int Id)
        {
            var result = (from r in db.Meal_Time
                          where r.Id == Id
                          select r.Id).Count() > 0;
            return result;
        }

        public void Insert(Meal_TimeDto item)
        {
            var newItem = new Meal_Time
            {
                Name = item.Name,
                Description = item.Description,
                Created_by = item.Created_by,
                Created_dt = item.Created_dt,
                Updated_by = item.Updated_by,
                Updated_dt = item.Updated_dt,
            };

            db.Meal_Time.Add(newItem);
            db.SaveChanges();
            item.Id = newItem.Id;
            //item.LastChanged = newItem.LastChanged;
        }

        public void Update(Meal_TimeDto item)
        {
            var data = (from r in db.Meal_Time
                        where r.Id == item.Id
                        select r).FirstOrDefault();
            if (data == null)
                throw new DataNotFoundException("Time");
            // if (!data.LastChanged.Matches(item.LastChanged))
            // throw new ConcurrencyException("TableRights");
            //  data.Id=item.Id
            data.Name = item.Name;
            data.Description = item.Description;
            data.Created_by = item.Created_by;
            data.Created_dt = item.Created_dt;
            data.Updated_by = item.Updated_by;
            data.Updated_dt = item.Updated_dt;

            var count = db.SaveChanges();
        }

        public void Delete(int id)
        {
            var data = (from r in db.Meal_Time
                        where r.Id == id
                        select r).FirstOrDefault();
            if (data != null)
            {
                db.Meal_Time.Remove(data);
                db.SaveChanges();
            }
        }
    }

}