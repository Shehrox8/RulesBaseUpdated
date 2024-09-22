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
                        where r.Active == true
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
        }

        public void Update(MealsDto item)
        {
            var data = (from r in db.Meals
                        where r.Id == item.Id
                        select r).FirstOrDefault();
            if (data == null)
                throw new DataNotFoundException("Meals");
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
                data.Active = true;
                db.SaveChanges();
            }
        }
    }

 
}