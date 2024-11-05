using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection.Emit;
using Rule.Dal;
using Rule.DalEfCore.Configuration;

namespace Rule.DalEfCore
{
    public class Diet_Plan_TimingDal : IDiet_Plan_TimingDal
    {
        /*  private static readonly List<Diet_Plan_TimingData> Diet_Plan_Timing = new List<Diet_Plan_TimingData>
            {
              new Diet_Plan_TimingData { Diet_Plan_Timingname = "manager", Password = "manager", Roles = new string[] { "ProjectManager" }},
              new Diet_Plan_TimingData { Diet_Plan_Timingname = "admin", Password = "admin", Roles = new string[] { "Administrator" }}
            };
          */

        private readonly SecurityDBContext db;
       

        public Diet_Plan_TimingDal(SecurityDBContext context)
        {
            db = context;
        }
        public List<Diet_Plan_TimingDto> Fetch()
        {
            var result = from r in db.Diet_Plan_Timing
                        join t in db.Meal_Time on r.Timing_Id equals t.Id
                         select new Diet_Plan_TimingDto
                         {
                             Id = r.Id,
                             Diet_Plan_Id = r.Diet_Plan_Id,
                             Timing_Id = r.Timing_Id,
                             Created_by = r.Created_by,
                             Created_dt = r.Created_dt,
                             Updated_by = r.Updated_by,
                             Updated_dt = r.Updated_dt,
                             Time = t.Name,
                         };
            
            return result.ToList();
        }


        public Diet_Plan_TimingDto Fetch(int id)
        {
            var result = (from r in db.Diet_Plan_Timing
                          join t in db.Meal_Time on r.Timing_Id equals t.Id
                          where r.Id == id
                          select new Diet_Plan_TimingDto
                          {
                              Id = r.Id,
                              Diet_Plan_Id = r.Diet_Plan_Id,
                              Timing_Id = r.Timing_Id,
                              Created_by = r.Created_by,
                              Created_dt = r.Created_dt,
                              Updated_by = r.Updated_by,
                              Updated_dt = r.Updated_dt,
                              Time = t.Name,



                          }).FirstOrDefault();
            if (result == null)
                throw new DataNotFoundException("Diet_Plan_Timing");
            return result;
        }
        public Diet_Plan_TimingDto FetchForDietPlanTime(int dietid, int timeid)
        {
            var result = (from r in db.Diet_Plan_Timing
                          join t in db.Meal_Time on r.Timing_Id equals t.Id
                          where r.Diet_Plan_Id == dietid && r.Timing_Id == timeid
                          select new Diet_Plan_TimingDto
                          {
                              Id = r.Id,
                              Diet_Plan_Id = r.Diet_Plan_Id,
                              Timing_Id = r.Timing_Id,
                              Created_by = r.Created_by,
                              Created_dt = r.Created_dt,
                              Updated_by = r.Updated_by,
                              Updated_dt = r.Updated_dt,
                              Time = t.Name,



                          }).FirstOrDefault();
            //if (result == null)
            //    throw new DataNotFoundException("Diet_Plan_Timing");
            return result;
        }
        public List<Diet_Plan_TimingDto> FetchForDietPlanId(int dietPlanId)
        {
            var result = from r in db.Diet_Plan_Timing
                         join t in db.Meal_Time on r.Timing_Id equals t.Id
                         where r.Diet_Plan_Id == dietPlanId
                         orderby r.Timing_Id ascending
                         select new Diet_Plan_TimingDto
                         {
                             Id = r.Id,
                             Diet_Plan_Id = r.Diet_Plan_Id,
                             Timing_Id = r.Timing_Id,
                             Created_by = r.Created_by,
                             Created_dt = r.Created_dt,
                             Updated_by = r.Updated_by,
                             Updated_dt = r.Updated_dt,
                             Time = t.Name,


                         };
            return result.ToList();
        }

        public bool Exists(int Id)
        {
            var result = (from r in db.Diet_Plan_Timing
                          where r.Id == Id
                          select r.Id).Count() > 0;
            return result;
        }

        public void Insert(Diet_Plan_TimingDto item)
        {
            var newItem = new Diet_Plan_Timing
            {
                Diet_Plan_Id = item.Diet_Plan_Id,
                Timing_Id = item.Timing_Id,
                Created_by = item.Created_by,
                Created_dt = item.Created_dt,
                Updated_by = item.Updated_by,
                Updated_dt = item.Updated_dt,
            };

            db.Diet_Plan_Timing.Add(newItem);
            db.SaveChanges();
            item.Id = newItem.Id;
            //item.LastChanged = newItem.LastChanged;
        }

        public void Update(Diet_Plan_TimingDto item)
        {
            var data = (from r in db.Diet_Plan_Timing
                        where r.Id == item.Id
                        select r).FirstOrDefault();
            if (data == null)
                throw new DataNotFoundException("Diet_Plan_Timing");
            // if (!data.LastChanged.Matches(item.LastChanged))
            // throw new ConcurrencyException("TableRights");
            data.Id = item.Id;
            data.Diet_Plan_Id = item.Diet_Plan_Id;
            data.Timing_Id = item.Timing_Id;
            data.Created_by = item.Created_by;
            data.Created_dt = item.Created_dt;
            data.Updated_by = item.Updated_by;
            data.Updated_dt = item.Updated_dt;

            var count = db.SaveChanges();
        }

        public void Delete(int id)
        {
            var data = (from r in db.Diet_Plan_Timing
                        where r.Id == id
                        select r).FirstOrDefault();
            if (data != null)
            {
                db.Diet_Plan_Timing.Remove(data);
                db.SaveChanges();
            }
        }
    }

}