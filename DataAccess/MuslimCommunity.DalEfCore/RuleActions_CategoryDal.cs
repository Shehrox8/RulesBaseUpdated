using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection.Emit;
using Rule.Dal;
using Rule.DalEfCore.Configuration;

namespace Rule.DalEfCore
{
    public class RuleActions_CategoryDal : IRuleActions_CategoryDal
    {
        /*  private static readonly List<RuleActions_CategoryData> RuleActions_Category = new List<RuleActions_CategoryData>
            {
              new RuleActions_CategoryData { RuleActions_Categoryname = "manager", Password = "manager", Roles = new string[] { "ProjectManager" }},
              new RuleActions_CategoryData { RuleActions_Categoryname = "admin", Password = "admin", Roles = new string[] { "Administrator" }}
            };
          */

        private readonly SecurityDBContext db;
       

        public RuleActions_CategoryDal(SecurityDBContext context)
        {
            db = context;
        }
        public List<RuleActions_CategoryDto> Fetch()
        {
            var result = from r in db.RuleActions_Category
                         select new RuleActions_CategoryDto
                         {
                             Id = r.Id,
                             Code = r.Code,
                             Description = r.Description,
                             Parent_Cat = r.Parent_Cat,
                             Created_by = r.Created_by,
                             Created_dt = r.Created_dt,
                             Updated_by = r.Updated_by,
                             Updated_dt = r.Updated_dt,
                             Type = r.Type,
                             Show_In_Menu = r.Show_In_Menu,

                         };
            return result.ToList();
        }
        public List<RuleActions_CategoryDto> FetchAllForType(string Type)
        {
            var result = from r in db.RuleActions_Category
                         where r.Type == Type
                         select new RuleActions_CategoryDto
                         {
                             Id = r.Id,
                             Code = r.Code,
                             Description = r.Description,
                             Parent_Cat = r.Parent_Cat,
                             Created_by = r.Created_by,
                             Created_dt = r.Created_dt,
                             Updated_by = r.Updated_by,
                             Updated_dt = r.Updated_dt,
                             Type = r.Type,
                             Show_In_Menu = r.Show_In_Menu,

                         };
            return result.ToList();
        }
        public List<RuleActions_CategoryDto> FetchForMenu()
        {
            var result = from r in db.RuleActions_Category
                         where r.Show_In_Menu == true
                         select new RuleActions_CategoryDto
                         {
                             Id = r.Id,
                             Code = r.Code,
                             Description = r.Description,
                             Parent_Cat = r.Parent_Cat,
                             Created_by = r.Created_by,
                             Created_dt = r.Created_dt,
                             Updated_by = r.Updated_by,
                             Updated_dt = r.Updated_dt,
                             Type = r.Type,
                             Show_In_Menu = r.Show_In_Menu,

                         };
            return result.ToList();
        }
        public List<RuleActions_CategoryDto> FetchForType(string type)
        {
            var result = from r in db.RuleActions_Category
                         where r.Type == type && r.Show_In_Menu == true
                         select new RuleActions_CategoryDto
                         {
                             Id = r.Id,
                             Code = r.Code,
                             Description = r.Description,
                             Parent_Cat = r.Parent_Cat,
                             Created_by = r.Created_by,
                             Created_dt = r.Created_dt,
                             Updated_by = r.Updated_by,
                             Updated_dt = r.Updated_dt,
                             Type = r.Type,
                             Show_In_Menu = r.Show_In_Menu,

                         };
            return result.ToList();
        }
        public List<RuleActions_CategoryDto> BuildCategoryTree(List<RuleActions_CategoryDto> categories)
        {
            var lookup = db.RuleActions_Category.ToLookup(c => c.Parent_Cat);

            List<RuleActions_CategoryDto> BuildTree(int? parentId)
            {
                return lookup[parentId]
                    .Select(c => new RuleActions_CategoryDto
                    {
                        Id = c.Id,
                        Code = c.Code,
                        Description = c.Description,
                        Parent_Cat = c.Parent_Cat,
                        Created_by = c.Created_by,
                        Created_dt = c.Created_dt,
                        Updated_by = c.Updated_by,
                        Updated_dt = c.Updated_dt,
                        Type= c.Type,
                        Show_In_Menu = c.Show_In_Menu,
                        Childeran = BuildTree(c.Id)
                    }).ToList();
            }

            return BuildTree(null);  // Start with root categories (where Parent_Cat is null)
        }

        public RuleActions_CategoryDto Fetch(int id)
        {
            var result = (from r in db.RuleActions_Category
                          where r.Id == id
                          select new RuleActions_CategoryDto
                          {
                              Id = r.Id,
                              Code = r.Code,
                              Description= r.Description,
                              Parent_Cat = r.Parent_Cat,
                              Created_by = r.Created_by,
                              Created_dt = r.Created_dt,
                              Updated_by = r.Updated_by,
                              Updated_dt = r.Updated_dt,
                              Type = r.Type,
                              Show_In_Menu = r.Show_In_Menu,


                          }).FirstOrDefault();
            if (result == null)
                throw new DataNotFoundException("RuleActions_Category");
            return result;
        }

        public List<RuleActions_CategoryDto> FetchForRule(int Parent_Cat)
        {
            var result = from r in db.RuleActions_Category
                         where r.Parent_Cat == Parent_Cat
                         select new RuleActions_CategoryDto
                         {
                             Id = r.Id,
                             Code = r.Code,
                             Description = r.Description,
                             Parent_Cat = r.Parent_Cat,
                             Created_by = r.Created_by,
                             Created_dt = r.Created_dt,
                             Updated_by = r.Updated_by,
                             Updated_dt = r.Updated_dt,
                             Type = r.Type,
                             Show_In_Menu = r.Show_In_Menu,

                         };
            return result.ToList();
        }

        public List<RuleActions_CategoryDto> FetchForCareTeam(int Action_Taker_id)
        {
            var result = from r in db.RuleActions_Category
                         select new RuleActions_CategoryDto
                         {
                             Id = r.Id,
                             Code = r.Code,
                             Description = r.Description,
                             Parent_Cat = r.Parent_Cat,
                             Created_by = r.Created_by,
                             Created_dt = r.Created_dt,
                             Updated_by = r.Updated_by,
                             Updated_dt = r.Updated_dt,
                             Type = r.Type,
                             Show_In_Menu = r.Show_In_Menu,

                         };
            return result.ToList();
        }
        public List<RuleActions_CategoryDto> FetchForCareTeam(int Parent_Cat, int Action_Taker_id)
        {
            var result = from r in db.RuleActions_Category
                         select new RuleActions_CategoryDto
                         {
                             Id = r.Id,
                             Code = r.Code,
                             Description = r.Description,
                             Parent_Cat = r.Parent_Cat,
                             Created_by = r.Created_by,
                             Created_dt = r.Created_dt,
                             Updated_by = r.Updated_by,
                             Updated_dt = r.Updated_dt,
                             Type = r.Type,
                             Show_In_Menu = r.Show_In_Menu,

                         };
            return result.ToList();
        }
        public bool Exists(int Id)
        {
            var result = (from r in db.RuleActions_Category
                          where r.Id == Id
                          select r.Id).Count() > 0;
            return result;
        }

        public void Insert(RuleActions_CategoryDto item)
        {
            var newItem = new RuleActions_Category
            {
                Code = item.Code,
                Description = item.Description,
                Parent_Cat = item.Parent_Cat,
                Created_by = item.Created_by,
                Created_dt = item.Created_dt,
                Updated_by = item.Updated_by,
                Updated_dt = item.Updated_dt,
                Type = item.Type,
                Show_In_Menu = item.Show_In_Menu,
            };

            db.RuleActions_Category.Add(newItem);
            db.SaveChanges();
            item.Id = newItem.Id;
            //item.LastChanged = newItem.LastChanged;
        }

        public void Update(RuleActions_CategoryDto item)
        {
            var data = (from r in db.RuleActions_Category
                        where r.Id == item.Id
                        select r).FirstOrDefault();
            if (data == null)
                throw new DataNotFoundException("RuleActions_Category");
            // if (!data.LastChanged.Matches(item.LastChanged))
            // throw new ConcurrencyException("TableRights");
            //  data.Id=item.Id
            data.Code = item.Code;
            data.Description = item.Description;
            data.Parent_Cat = item.Parent_Cat;
            data.Created_by = item.Created_by;
            data.Created_dt = item.Created_dt;
            data.Updated_by = item.Updated_by;
            data.Updated_dt = item.Updated_dt;
            data.Type = item.Type;
            data.Show_In_Menu = item.Show_In_Menu;

            var count = db.SaveChanges();
        }

        public void Delete(int id)
        {
            var data = (from r in db.RuleActions_Category
                        where r.Id == id
                        select r).FirstOrDefault();
            if (data != null)
            {
                db.RuleActions_Category.Remove(data);
                db.SaveChanges();
            }
        }
    }

    
}