using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection.Emit;
using Rule.Dal;
using Rule.DalEfCore.Configuration;

namespace Rule.DalEfCore
{
    public class Meal_FoodItemsDal : IMeal_FoodItemsDal
    {
        /*  private static readonly List<Meal_FoodItemsData> Meal_FoodItems = new List<Meal_FoodItemsData>
            {
              new Meal_FoodItemsData { Meal_FoodItemsname = "manager", Password = "manager", Roles = new string[] { "ProjectManager" }},
              new Meal_FoodItemsData { Meal_FoodItemsname = "admin", Password = "admin", Roles = new string[] { "Administrator" }}
            };
          */

        private readonly SecurityDBContext db;
       

        public Meal_FoodItemsDal(SecurityDBContext context)
        {
            db = context;
        }
        public List<Meal_FoodItemsDto> Fetch()
        {
            var result = from r in db.Meal_FoodItems
                        
                         select new Meal_FoodItemsDto
                         {
                             Id = r.Id,
                             Meal_id = r.Meal_id,
                             FoodItem_id = r.FoodItem_id,
                             Serving_Size = r.Serving_Size,
                             Serving_Unit = r.Serving_Unit,
                             Sequence_no = r.Sequence_no,
                             Calories = r.Calories,
                             Created_by = r.Created_by,
                             Created_dt = r.Created_dt,
                             Updated_by = r.Updated_by,
                             Updated_dt = r.Updated_dt

                         };
            
            return result.ToList();
        }


        public Meal_FoodItemsDto Fetch(int id)
        {
            var result = (from r in db.Meal_FoodItems
                          where r.Id == id
                          select new Meal_FoodItemsDto
                          {
                              Id = r.Id,
                              Meal_id=r.Meal_id,
                              FoodItem_id=r.FoodItem_id,
                              Serving_Size=r.Serving_Size,
                              Serving_Unit=r.Serving_Unit,
                              Sequence_no = r.Sequence_no,
                              Calories = r.Calories,
                              Created_by = r.Created_by,
                              Created_dt = r.Created_dt,
                              Updated_by = r.Updated_by,
                              Updated_dt = r.Updated_dt



                          }).FirstOrDefault();
            if (result == null)
                throw new DataNotFoundException("Meal_FoodItems");
            return result;
        }

        public List<Meal_FoodItemsDto> FetchForMeal(int Meal_id)
        {
            var result = from r in db.Meal_FoodItems
                         join f in db.Food_Item on r.FoodItem_id equals f.Id
                         where r.Meal_id == Meal_id

                         select new Meal_FoodItemsDto
                         {
                             Id = r.Id,
                             Meal_id = r.Meal_id,
                             FoodItem_id = r.FoodItem_id,
                             Serving_Size = r.Serving_Size,
                             Serving_Unit = r.Serving_Unit,
                             Sequence_no = r.Sequence_no,
                             Calories = r.Calories,
                             Food_item_Name = f.Name,
                             Food_item_Description = f.Description,
                             Created_by = r.Created_by,
                             Created_dt = r.Created_dt,
                             Updated_by = r.Updated_by,
                             Updated_dt = r.Updated_dt

                         };

            return result.ToList();
        }

        public List<Meal_FoodItemsDto> FetchForFood(int Food_id)
        {
            var result = from r in db.Meal_FoodItems
                         where r.FoodItem_id == Food_id

                         select new Meal_FoodItemsDto
                         {
                             Id = r.Id,
                             Meal_id = r.Meal_id,
                             FoodItem_id = r.FoodItem_id,
                             Serving_Size = r.Serving_Size,
                             Serving_Unit = r.Serving_Unit,
                             Sequence_no = r.Sequence_no,
                             Calories = r.Calories,
                             Created_by = r.Created_by,
                             Created_dt = r.Created_dt,
                             Updated_by = r.Updated_by,
                             Updated_dt = r.Updated_dt

                         };

            return result.ToList();
        }

        public bool Exists(int Id)
        {
            var result = (from r in db.Meal_FoodItems
                          where r.Id == Id
                          select r.Id).Count() > 0;
            return result;
        }

        public void Insert(Meal_FoodItemsDto item)
        {
            var newItem = new Meal_FoodItems
            {
                Meal_id = item.Meal_id,
                FoodItem_id = item.FoodItem_id,
                Serving_Size = item.Serving_Size,
                Serving_Unit = item.Serving_Unit,
                Sequence_no = item.Sequence_no,
                Calories = item.Calories,
                Created_by = item.Created_by,
                Created_dt = item.Created_dt,
                Updated_by = item.Updated_by,
                Updated_dt = item.Updated_dt,
            };

            db.Meal_FoodItems.Add(newItem);
            db.SaveChanges();
            item.Id = newItem.Id;
            //item.LastChanged = newItem.LastChanged;
        }

        public void Update(Meal_FoodItemsDto item)
        {
            var data = (from r in db.Meal_FoodItems
                        where r.Id == item.Id
                        select r).FirstOrDefault();
            if (data == null)
                throw new DataNotFoundException("Meal_FoodItems");
            // if (!data.LastChanged.Matches(item.LastChanged))
            // throw new ConcurrencyException("TableRights");
            //  data.Id=item.Id
            data.Meal_id = item.Meal_id;
            data.FoodItem_id = item.FoodItem_id;
            data.Serving_Size = item.Serving_Size;
            data.Serving_Unit = item.Serving_Unit;
            data.Sequence_no = item.Sequence_no;
            data.Calories = item.Calories;
            data.Created_by = item.Created_by;
            data.Created_dt = item.Created_dt;
            data.Updated_by = item.Updated_by;
            data.Updated_dt = item.Updated_dt;

            var count = db.SaveChanges();
        }

        public void Delete(int id)
        {
            var data = (from r in db.Meal_FoodItems
                        where r.Id == id
                        select r).FirstOrDefault();
            if (data != null)
            {
                db.Meal_FoodItems.Remove(data);
                db.SaveChanges();
            }
        }
    }

    public class Meal_FoodItemsData
    {
        public int Id { get; set; }
        public string Meal_FoodItemsname { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string? FullName { get; set; }
        public string? PublicEmail { get; set; }
        public string? Bio { get; set; }
        public string? LinkdInProfileURL { get; set; }
        public string? TwitterMeal_FoodItemsName { get; set; }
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
        public string? Meal_FoodItemsToken { get; set; }
        public string? ImageLink { get; set; }
        public string[]? Roles { get; set; }
    }
}