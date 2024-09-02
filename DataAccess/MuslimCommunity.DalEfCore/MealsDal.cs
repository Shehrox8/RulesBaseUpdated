using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection.Emit;
using Rule.Dal;
using Rule.DalEfCore.Configuration;

namespace Rule.DalEfCore
{
    public class MealsDal : IMealsDal
    {
        /*  private static readonly List<MealsData> Meals = new List<MealsData>
            {
              new MealsData { Mealsname = "manager", Password = "manager", Roles = new string[] { "ProjectManager" }},
              new MealsData { Mealsname = "admin", Password = "admin", Roles = new string[] { "Administrator" }}
            };
          */

        private readonly SecurityDBContext db;
       

        public MealsDal(SecurityDBContext context)
        {
            db = context;
        }
        public List<MealsDto> Fetch()
        {
            var result = from r in db.Meals
                        
                         select new MealsDto
                         {
                             Id = r.Id,
                             Name = r.Name,
                             Description = r.Description,
                             Calories = r.Calories,
                             Active = r.Active,
                             Catagory_id = r.Catagory_id,
                             Deleted = r.Deleted,
                             Created_by = r.Created_by,
                             Created_dt = r.Created_dt,
                             Updated_by = r.Updated_by,
                             Updated_dt = r.Updated_dt

                         };
            
            return result.ToList();
        }


        public MealsDto Fetch(int id)
        {
            var result = (from r in db.Meals
                          where r.Id == id
                          select new MealsDto
                          {
                              Id = r.Id,
                              Name = r.Name,
                              Description = r.Description,
                              Calories = r.Calories,
                              Active = r.Active,
                              Catagory_id = r.Catagory_id,
                              Deleted = r.Deleted,
                              Created_by = r.Created_by,
                              Created_dt = r.Created_dt,
                              Updated_by = r.Updated_by,
                              Updated_dt = r.Updated_dt



                          }).FirstOrDefault();
            if (result == null)
                throw new DataNotFoundException("Meals");
            return result;
        }

        public List<MealsDto> FetchForName(string Name)
        {
            var result = from r in db.Meals
                         where r.Name.Contains(Name)
                         select new MealsDto
                         {
                             Id = r.Id,
                             Name = r.Name,
                             Description = r.Description,
                             Calories = r.Calories,
                             Active = r.Active,
                             Catagory_id = r.Catagory_id,
                             Deleted = r.Deleted,
                             Created_by = r.Created_by,
                             Created_dt = r.Created_dt,
                             Updated_by = r.Updated_by,
                             Updated_dt = r.Updated_dt


                         };
            return result.ToList();
        }



        public bool Exists(int Id)
        {
            var result = (from r in db.Meals
                          where r.Id == Id
                          select r.Id).Count() > 0;
            return result;
        }

        public void Insert(MealsDto item)
        {
            var newItem = new Meals
            {
                Name = item.Name,
                Description = item.Description,
                Calories= item.Calories,
                Active = item.Active,
                Catagory_id = item.Catagory_id,
                Deleted= item.Deleted,
                Created_by = item.Created_by,
                Created_dt = item.Created_dt,
                Updated_by = item.Updated_by,
                Updated_dt = item.Updated_dt,
            };

            db.Meals.Add(newItem);
            db.SaveChanges();
            item.Id = newItem.Id;
            //item.LastChanged = newItem.LastChanged;
        }

        public void Update(MealsDto item)
        {
            var data = (from r in db.Meals
                        where r.Id == item.Id
                        select r).FirstOrDefault();
            if (data == null)
                throw new DataNotFoundException("Meals");
            // if (!data.LastChanged.Matches(item.LastChanged))
            // throw new ConcurrencyException("TableRights");
            //  data.Id=item.Id
            data.Name = item.Name;
            data.Description = item.Description;
            data.Calories = item.Calories;
            data.Active = item.Active;
            data.Catagory_id= item.Catagory_id;
            data.Deleted = item.Deleted;
            data.Created_by = item.Created_by;
            data.Created_dt = item.Created_dt;
            data.Updated_by = item.Updated_by;
            data.Updated_dt = item.Updated_dt;

            var count = db.SaveChanges();
        }

        public void Delete(int id)
        {
            var data = (from r in db.Meals
                        where r.Id == id
                        select r).FirstOrDefault();
            if (data != null)
            {
                db.Meals.Remove(data);
                db.SaveChanges();
            }
        }
    }

    public class MealsData
    {
        public int Id { get; set; }
        public string Mealsname { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string? FullName { get; set; }
        public string? PublicEmail { get; set; }
        public string? Bio { get; set; }
        public string? LinkdInProfileURL { get; set; }
        public string? TwitterMealsName { get; set; }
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
        public string? MealsToken { get; set; }
        public string? ImageLink { get; set; }
        public string[]? Roles { get; set; }
    }
}