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
        public List<TimeDto> Fetch()
        {
            var result = from r in db.Time
                        
                         select new TimeDto
                         {
                             Id = r.Id,
                             Name = r.Name,
                             Created_by = r.Created_by,
                             Created_dt = r.Created_dt,
                             Updated_by = r.Updated_by,
                             Updated_dt = r.Updated_dt

                         };
            
            return result.ToList();
        }


        public TimeDto Fetch(int id)
        {
            var result = (from r in db.Time
                          where r.Id == id
                          select new TimeDto
                          {
                              Id = r.Id,
                              Name = r.Name,
                              Created_by = r.Created_by,
                              Created_dt = r.Created_dt,
                              Updated_by = r.Updated_by,
                              Updated_dt = r.Updated_dt



                          }).FirstOrDefault();
            if (result == null)
                throw new DataNotFoundException("Time");
            return result;
        }

        public List<TimeDto> FetchForName(string Name)
        {
            var result = from r in db.Time
                         where r.Name.Contains(Name)
                         select new TimeDto
                         {
                             Id = r.Id,
                             Name = r.Name,
                             Created_by = r.Created_by,
                             Created_dt = r.Created_dt,
                             Updated_by = r.Updated_by,
                             Updated_dt = r.Updated_dt


                         };
            return result.ToList();
        }

        public bool Exists(int Id)
        {
            var result = (from r in db.Time
                          where r.Id == Id
                          select r.Id).Count() > 0;
            return result;
        }

        public void Insert(TimeDto item)
        {
            var newItem = new Time
            {
                Name = item.Name,
                Created_by = item.Created_by,
                Created_dt = item.Created_dt,
                Updated_by = item.Updated_by,
                Updated_dt = item.Updated_dt,
            };

            db.Time.Add(newItem);
            db.SaveChanges();
            item.Id = newItem.Id;
            //item.LastChanged = newItem.LastChanged;
        }

        public void Update(TimeDto item)
        {
            var data = (from r in db.Time
                        where r.Id == item.Id
                        select r).FirstOrDefault();
            if (data == null)
                throw new DataNotFoundException("Time");
            // if (!data.LastChanged.Matches(item.LastChanged))
            // throw new ConcurrencyException("TableRights");
            //  data.Id=item.Id
            data.Name = item.Name;
            data.Created_by = item.Created_by;
            data.Created_dt = item.Created_dt;
            data.Updated_by = item.Updated_by;
            data.Updated_dt = item.Updated_dt;

            var count = db.SaveChanges();
        }

        public void Delete(int id)
        {
            var data = (from r in db.Time
                        where r.Id == id
                        select r).FirstOrDefault();
            if (data != null)
            {
                db.Time.Remove(data);
                db.SaveChanges();
            }
        }
    }

    public class TimeData
    {
        public int Id { get; set; }
        public string Timename { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string? FullName { get; set; }
        public string? PublicEmail { get; set; }
        public string? Bio { get; set; }
        public string? LinkdInProfileURL { get; set; }
        public string? TwitterTimeName { get; set; }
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
        public string? TimeToken { get; set; }
        public string? ImageLink { get; set; }
        public string[]? Roles { get; set; }
    }
}