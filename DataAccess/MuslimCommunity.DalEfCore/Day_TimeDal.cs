using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection.Emit;
using Rule.Dal;
using Rule.DalEfCore.Configuration;

namespace Rule.DalEfCore
{
    public class Day_TimeDal : IDay_TimeDal
    {
        /*  private static readonly List<Day_TimeData> Day_Time = new List<Day_TimeData>
            {
              new Day_TimeData { Day_Timename = "manager", Password = "manager", Roles = new string[] { "ProjectManager" }},
              new Day_TimeData { Day_Timename = "admin", Password = "admin", Roles = new string[] { "Administrator" }}
            };
          */

        private readonly SecurityDBContext db;
       

        public Day_TimeDal(SecurityDBContext context)
        {
            db = context;
        }
        public List<Day_Meal_TimeDto> Fetch()
        {
            var result = from r in db.Day_Time
                        
                         select new Day_Meal_TimeDto
                         {
                             Time_id = r.Time_id,
                             Day_id = r.Day_id,
                             Created_by = r.Created_by,
                             Created_dt = r.Created_dt,
                             Updated_by = r.Updated_by,
                             Updated_dt = r.Updated_dt

                         };
            
            return result.ToList();
        }


        public List<Day_Meal_TimeDto> FetchForTime(int Time_id)
        {
            var result = from r in db.Day_Time
                         where r.Time_id == Time_id
                         select new Day_Meal_TimeDto
                         {
                             Time_id = r.Time_id,
                             Day_id = r.Day_id,
                             Created_by = r.Created_by,
                             Created_dt = r.Created_dt,
                             Updated_by = r.Updated_by,
                             Updated_dt = r.Updated_dt,

                         };

            return result.ToList();
        }

        public List<Day_Meal_TimeDto> FetchForDay(int Day_id)
        {
            var result = from r in db.Day_Time
                         where r.Day_id == Day_id
                         select new Day_Meal_TimeDto
                         {
                             Time_id = r.Time_id,
                             Day_id = r.Day_id,
                             Created_by = r.Created_by,
                             Created_dt = r.Created_dt,
                             Updated_by = r.Updated_by,
                             Updated_dt = r.Updated_dt,

                         };

            return result.ToList();
        }

        public List<Day_Meal_TimeDto> FetchForDayTime(int Day_id, int Time_id)
        {
            var result = from r in db.Day_Time
                         where r.Day_id == Day_id && r.Time_id == Time_id
                         select new Day_Meal_TimeDto
                         {
                             Time_id = r.Time_id,
                             Day_id = r.Day_id,
                             Created_by = r.Created_by,
                             Created_dt = r.Created_dt,
                             Updated_by = r.Updated_by,
                             Updated_dt = r.Updated_dt,

                         };

            return result.ToList();
        }

        public Day_Meal_TimeDto Fetch(int Day_id, int Time_id)
        {
            var result = (from r in db.Day_Time
                          where r.Day_id == Day_id && r.Time_id == Time_id
                          select new Day_Meal_TimeDto
                          {
                              Time_id = r.Time_id,
                              Day_id = r.Day_id,
                              Created_by = r.Created_by,
                              Created_dt = r.Created_dt,
                              Updated_by = r.Updated_by,
                              Updated_dt = r.Updated_dt,
                          }).FirstOrDefault();
            if (result == null)
                throw new DataNotFoundException("Day_Time");
            return result;
        }

        public bool Exists(int Time_id, int Day_id)
        {
            var result = (from r in db.Day_Time
                          where r.Time_id == Time_id && r.Day_id == Day_id
                          select r.Time_id).Count() > 0;
            return result;
        }

        public void Insert(Day_Meal_TimeDto item)
        {
            var newItem = new Day_Time
            {
                Time_id = item.Time_id,
                Day_id = item.Day_id,
                Created_by = item.Created_by,
                Created_dt = item.Created_dt,
                Updated_by = item.Updated_by,
                Updated_dt = item.Updated_dt,
            };

            db.Day_Time.Add(newItem);
            db.SaveChanges();
            //item.LastChanged = newItem.LastChanged;
        }

        public void Update(Day_Meal_TimeDto item)
        {
            var data = (from r in db.Day_Time
                        where r.Time_id == item.Time_id && r.Day_id == item.Day_id
                        select r).FirstOrDefault();
            if (data == null)
                throw new DataNotFoundException("Day_Time");
            // if (!data.LastChanged.Matches(item.LastChanged))
            // throw new ConcurrencyException("TableRights");
            //  data.Id=item.Id
            data.Time_id = item.Time_id;
            data.Day_id = item.Day_id;
            data.Created_by = item.Created_by;
            data.Created_dt = item.Created_dt;
            data.Updated_by = item.Updated_by;
            data.Updated_dt = item.Updated_dt;

            var count = db.SaveChanges();
        }

        public void Delete(int Time_id, int Day_id)
        {
            var data = (from r in db.Day_Time
                        where r.Time_id == Time_id && r.Day_id == Day_id
                        select r).FirstOrDefault();
            if (data != null)
            {
                db.Day_Time.Remove(data);
                db.SaveChanges();
            }
        }
    }

    public class Day_TimeData
    {
        public int Id { get; set; }
        public string Day_Timename { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string? FullName { get; set; }
        public string? PublicEmail { get; set; }
        public string? Bio { get; set; }
        public string? LinkdInProfileURL { get; set; }
        public string? TwitterDay_TimeName { get; set; }
        public string? Company { get; set; }
        public string? Location { get; set; }

        public string? Entered_By { get; set; }
        public string? Modified_By { get; set; }
        public int? Default_Role_Id { get; set; }
        public string Invitation_Code { get; set; }
        //public int? org_id { get; set; }
        //public int? masjid_id { get; set; }
        public string? First_Name { get; set; }
        public string? Middle_Name { get; set; }
        public string? Last_Name { get; set; }
        public string? Phone { get; set; }
        public string? Street_No { get; set; }
        public string? StreetName { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? Country { get; set; }
        public string? ZipCode { get; set; }
        public string? DOB { get; set; }
        public string? HomePhone { get; set; }
        public string? WorkPhone { get; set; }
        public string? StreetAddress { get; set; }
        public string? AptNo { get; set; }
        public string? FacebookProfile { get; set; }
        public string? About { get; set; }
        public int IsForwardAllowed { get; set; }
        public int GroupRequest { get; set; }
        public int AllowGroupJoin { get; set; }
        public string? Day_TimeToken { get; set; }
        public string? ImageLink { get; set; }
        public string[]? Roles { get; set; }
    }
}