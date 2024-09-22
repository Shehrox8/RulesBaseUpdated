using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection.Emit;
using Rule.Dal;
using Rule.DalEfCore.Configuration;

namespace Rule.DalEfCore
{
    public class Food_ItemDal : IFood_ItemDal
    {
        /*  private static readonly List<Food_ItemData> Food_Item = new List<Food_ItemData>
            {
              new Food_ItemData { Food_Itemname = "manager", Password = "manager", Roles = new string[] { "ProjectManager" }},
              new Food_ItemData { Food_Itemname = "admin", Password = "admin", Roles = new string[] { "Administrator" }}
            };
          */

        private readonly SecurityDBContext db;
       

        public Food_ItemDal(SecurityDBContext context)
        {
            db = context;
        }
        public List<Food_ItemDto> Fetch()
        {
            var result = from r in db.Food_Item
                        where r.Active == true
                         select new Food_ItemDto
                         {
                             Id = r.Id,
                             Name = r.Name,
                             Description = r.Description,
                             Standard_Quantity = r.Standard_Quantity,
                             Standard_Unit = r.Standard_Unit,
                             User_Friendly_Quantity = r.User_Friendly_Quantity,
                             User_Friendly_Unit = r.User_Friendly_Unit,
                             Active = r.Active,
                             Created_by = r.Created_by,
                             Created_dt = r.Created_dt,
                             Updated_by = r.Updated_by,
                             Updated_dt = r.Updated_dt

                         };
            
            return result.ToList();
        }


        public Food_ItemDto Fetch(int id)
        {
            var result = (from r in db.Food_Item
                          where r.Id == id
                          select new Food_ItemDto
                          {
                              Id = r.Id,
                              Name = r.Name,
                              Description = r.Description,
                              Standard_Quantity = r.Standard_Quantity,
                              Standard_Unit = r.Standard_Unit,
                              User_Friendly_Quantity = r.User_Friendly_Quantity,
                              User_Friendly_Unit = r.User_Friendly_Unit,
                              Active = r.Active,

                              Created_by = r.Created_by,
                              Created_dt = r.Created_dt,
                              Updated_by = r.Updated_by,
                              Updated_dt = r.Updated_dt



                          }).FirstOrDefault();
            if (result == null)
                throw new DataNotFoundException("Food_Item");
            return result;
        }

        public Food_ItemDto FetchCalories(int id)
        {
            var result = (from r in db.Food_Item
                          join n in db.Nutrition_Facts on r.Id equals n.Food_id
                          where r.Id == id
                          select new Food_ItemDto
                          {
                              Id = r.Id,
                              Name = r.Name,
                              Description = r.Description,
                              Standard_Quantity = r.Standard_Quantity,
                              Standard_Unit = r.Standard_Unit,
                              User_Friendly_Quantity = r.User_Friendly_Quantity,
                             Active = r.Active,
                              User_Friendly_Unit = r.User_Friendly_Unit,
                              Created_by = r.Created_by,
                              Created_dt = r.Created_dt,
                              Updated_by = r.Updated_by,
                              Updated_dt = r.Updated_dt,
                              Calories = n.Calories



                          }).FirstOrDefault();
            if (result == null)
                throw new DataNotFoundException("Food_Item");
            return result;
        }

        public List<Food_ItemDto> FetchForName(string Name)
        {
            var result = from r in db.Food_Item
                         where r.Name.Contains(Name)
                         select new Food_ItemDto
                         {
                             Id = r.Id,
                             Name = r.Name,
                             Description = r.Description,
                             Standard_Quantity = r.Standard_Quantity,
                             Standard_Unit = r.Standard_Unit,
                             User_Friendly_Quantity = r.User_Friendly_Quantity,
                             User_Friendly_Unit = r.User_Friendly_Unit,
                             Active = r.Active,

                             Created_by = r.Created_by,
                             Created_dt = r.Created_dt,
                             Updated_by = r.Updated_by,
                             Updated_dt = r.Updated_dt


                         };
            return result.ToList();
        }



        public bool Exists(int Id)
        {
            var result = (from r in db.Food_Item
                          where r.Id == Id
                          select r.Id).Count() > 0;
            return result;
        }

        public void Insert(Food_ItemDto item)
        {
            var newItem = new Food_Item
            {
                Name = item.Name,
                Description = item.Description,
                Standard_Quantity = item.Standard_Quantity, 
                Standard_Unit = item.Standard_Unit,
                User_Friendly_Quantity = item.User_Friendly_Quantity,
                User_Friendly_Unit = item.User_Friendly_Unit,
                Active = item.Active,
                Created_by = item.Created_by,
                Created_dt = item.Created_dt,
                Updated_by = item.Updated_by,
                Updated_dt = item.Updated_dt,
            };

            db.Food_Item.Add(newItem);
            db.SaveChanges();
            item.Id = newItem.Id;
            //item.LastChanged = newItem.LastChanged;
        }

        public void Update(Food_ItemDto item)
        {
            var data = (from r in db.Food_Item
                        where r.Id == item.Id
                        select r).FirstOrDefault();
            if (data == null)
                throw new DataNotFoundException("Food_Item");
            // if (!data.LastChanged.Matches(item.LastChanged))
            // throw new ConcurrencyException("TableRights");
            //  data.Id=item.Id
            data.Name = item.Name;
            data.Description = item.Description;
            data.Standard_Quantity = item.Standard_Quantity;
            data.Standard_Unit = item.Standard_Unit;
            data.User_Friendly_Quantity = item.User_Friendly_Quantity;
            data.User_Friendly_Unit = item.User_Friendly_Unit;
            data.Active = item.Active;
            data.Created_by = item.Created_by;
            data.Created_dt = item.Created_dt;
            data.Updated_by = item.Updated_by;
            data.Updated_dt = item.Updated_dt;

            var count = db.SaveChanges();
        }

        public void Delete(int id)
        {
            var data = (from r in db.Food_Item
                        where r.Id == id
                        select r).FirstOrDefault();
            if (data != null)
            {
                db.Food_Item.Remove(data);
                db.SaveChanges();
            }
        }
    }

    
}