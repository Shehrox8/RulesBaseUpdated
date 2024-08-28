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
                        
                         select new Food_ItemDto
                         {
                             Id = r.Id,
                             Name = r.Name,
                             Description = r.Description,
                             Standard_Weight = r.Standard_Weight,
                             Standard_Unit = r.Standard_Unit,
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
                              Standard_Weight = r.Standard_Weight,
                              Standard_Unit = r.Standard_Unit,
                              Created_by = r.Created_by,
                              Created_dt = r.Created_dt,
                              Updated_by = r.Updated_by,
                              Updated_dt = r.Updated_dt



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
                             Standard_Weight = r.Standard_Weight,
                             Standard_Unit = r.Standard_Unit,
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
                Standard_Weight = item.Standard_Weight, 
                Standard_Unit = item.Standard_Unit,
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
            data.Standard_Weight = item.Standard_Weight;
            data.Standard_Unit = item.Standard_Unit;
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

    public class Food_ItemData
    {
        public int Id { get; set; }
        public string Food_Itemname { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string? FullName { get; set; }
        public string? PublicEmail { get; set; }
        public string? Bio { get; set; }
        public string? LinkdInProfileURL { get; set; }
        public string? TwitterFood_ItemName { get; set; }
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
        public string? Food_ItemToken { get; set; }
        public string? ImageLink { get; set; }
        public string[]? Roles { get; set; }
    }
}