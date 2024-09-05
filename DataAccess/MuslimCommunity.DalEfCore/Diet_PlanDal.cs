using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection.Emit;
using Rule.Dal;
using Rule.DalEfCore.Configuration;

namespace Rule.DalEfCore
{
    public class Diet_PlanDal : IDiet_PlanDal
    {
        /*  private static readonly List<Diet_PlanData> Diet_Plan = new List<Diet_PlanData>
            {
              new Diet_PlanData { Diet_Planname = "manager", Password = "manager", Roles = new string[] { "ProjectManager" }},
              new Diet_PlanData { Diet_Planname = "admin", Password = "admin", Roles = new string[] { "Administrator" }}
            };
          */

        private readonly SecurityDBContext db;
       

        public Diet_PlanDal(SecurityDBContext context)
        {
            db = context;
        }
        public List<Diet_PlanDto> Fetch()
        {
            var result = from r in db.Diet_Plan
                        where r.Active == true
                         select new Diet_PlanDto
                         {
                             Id = r.Id,
                             Name = r.Name,
                             Active = r.Active,
                             Description = r.Description,
                             Created_by = r.Created_by,
                             Created_dt = r.Created_dt,
                             Updated_by = r.Updated_by,
                             Updated_dt = r.Updated_dt

                         };
            
            return result.ToList();
        }


        public Diet_PlanDto Fetch(int id)
        {
            var result = (from r in db.Diet_Plan
                          where r.Id == id && r.Active == true
                          select new Diet_PlanDto
                          {
                              Id = r.Id,
                              Name = r.Name,
                              Active = r.Active,
                              Description = r.Description,
                              Created_by = r.Created_by,
                              Created_dt = r.Created_dt,
                              Updated_by = r.Updated_by,
                              Updated_dt = r.Updated_dt



                          }).FirstOrDefault();
            if (result == null)
                throw new DataNotFoundException("Diet_Plan");
            return result;
        }

        public List<Diet_PlanDto> FetchForName(string Name)
        {
            var result = from r in db.Diet_Plan
                         where r.Name.Contains(Name) && r.Active == true
                         select new Diet_PlanDto
                         {
                             Id = r.Id,
                             Name = r.Name,
                             Active = r.Active,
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
            var result = (from r in db.Diet_Plan
                          where r.Id == Id
                          select r.Id).Count() > 0;
            return result;
        }

        public void Insert(Diet_PlanDto item)
        {
            var newItem = new Diet_Plan
            {
                Name = item.Name,
                Active = item.Active,
                Description = item.Description,
                Created_by = item.Created_by,
                Created_dt = item.Created_dt,
                Updated_by = item.Updated_by,
                Updated_dt = item.Updated_dt,
            };

            db.Diet_Plan.Add(newItem);
            db.SaveChanges();
            item.Id = newItem.Id;
            //item.LastChanged = newItem.LastChanged;
        }

        public void Update(Diet_PlanDto item)
        {
            var data = (from r in db.Diet_Plan
                        where r.Id == item.Id
                        select r).FirstOrDefault();
            if (data == null)
                throw new DataNotFoundException("Diet_Plan");
            // if (!data.LastChanged.Matches(item.LastChanged))
            // throw new ConcurrencyException("TableRights");
            //  data.Id=item.Id
            data.Name = item.Name;
            data.Active = item.Active;
            data.Description = item.Description;
            data.Created_by = item.Created_by;
            data.Created_dt = item.Created_dt;
            data.Updated_by = item.Updated_by;
            data.Updated_dt = item.Updated_dt;

            var count = db.SaveChanges();
        }

        public void Delete(int id)
        {
            var data = (from r in db.Diet_Plan
                        where r.Id == id
                        select r).FirstOrDefault();
            if (data != null)
            {
                db.Diet_Plan.Remove(data);
                db.SaveChanges();
            }
        }
    }

    public class Diet_PlanData
    {
        public int Id { get; set; }
        public string Diet_Planname { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string? FullName { get; set; }
        public string? PublicEmail { get; set; }
        public string? Bio { get; set; }
        public string? LinkdInProfileURL { get; set; }
        public string? TwitterDiet_PlanName { get; set; }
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
        public string? Diet_PlanToken { get; set; }
        public string? ImageLink { get; set; }
        public string[]? Roles { get; set; }
    }
}