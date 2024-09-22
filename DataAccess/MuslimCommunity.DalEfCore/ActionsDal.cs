using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection.Emit;
using Google.Rpc;
using Rule.Dal;
using Rule.DalEfCore.Configuration;

namespace Rule.DalEfCore
{
    public class ActionsDal : IActionsDal
    {
        /*  private static readonly List<ActionsData> Actions = new List<ActionsData>
            {
              new ActionsData { Actionsname = "manager", Password = "manager", Roles = new string[] { "ProjectManager" }},
              new ActionsData { Actionsname = "admin", Password = "admin", Roles = new string[] { "Administrator" }}
            };
          */

        private readonly SecurityDBContext db;
       

        public ActionsDal(SecurityDBContext context)
        {
            db = context;
        }
        public List<ActionsDto> Fetch()
        {
            var result = from r in db.Actions
                         join c in db.RuleActions_Category on r.Category_id equals c.Id
                         where r.Active == 1
                         select new ActionsDto
                         {
                             Id = r.Id,
                             Note = r.Note,
                             Code = r.Code,
                             Description = r.Description,
                             Action_For = r.Action_For,
                             Active = r.Active,
                             Category_id = r.Category_id,
                             CategoryCode = c.Code,
                             Created_by = r.Created_by,
                             Created_dt = r.Created_dt,
                             Updated_by = r.Updated_by,
                             Updated_dt = r.Updated_dt,

                         };
            return result.ToList();
        }


        public ActionsDto Fetch(int id)
        {
            var result = (from r in db.Actions
                          join c in db.RuleActions_Category on r.Category_id equals c.Id
                          where r.Id == id && r.Active == 1
                          select new ActionsDto
                          {
                              Id = r.Id,
                              Note = r.Note,
                              Code = r.Code,
                              Description = r.Description,
                              Action_For = r.Action_For,
                              Active = r.Active,
                              Category_id = r.Category_id,
                              CategoryCode = c.Code,
                              Created_by = r.Created_by,
                              Created_dt = r.Created_dt,
                              Updated_by = r.Updated_by,
                              Updated_dt = r.Updated_dt,



                          }).FirstOrDefault();
            if (result == null)
                throw new DataNotFoundException("Actions");
            return result;
        }

        public List<ActionsDto> FetchForCategory(int Category_id)
        {
            var result = from r in db.Actions
                         join c in db.RuleActions_Category on r.Category_id equals c.Id
                         where r.Category_id == Category_id && r.Active == 1
                         select new ActionsDto
                         {
                             Id = r.Id,
                             Note = r.Note,
                             Code = r.Code,
                             Description = r.Description,
                             Action_For = r.Action_For,
                             Active = r.Active,
                             Category_id = r.Category_id,
                             CategoryCode = c.Code,
                             Created_by = r.Created_by,
                             Created_dt = r.Created_dt,
                             Updated_by = r.Updated_by,
                             Updated_dt = r.Updated_dt,


                         };
            return result.ToList();
        }
        public List<ActionsDto> FetchForActionTaker(string Action_Taker_name)
        {
            var result = from r in db.Actions
                         where r.Action_For == Action_Taker_name && r.Active == 1
                         select new ActionsDto
                         {
                             Id = r.Id,
                             Note = r.Note,
                             Code = r.Code,
                             Description = r.Description,
                             Action_For = r.Action_For,
                             Active = r.Active,
                             Category_id = r.Category_id,
                             Created_by = r.Created_by,
                             Created_dt = r.Created_dt,
                             Updated_by = r.Updated_by,
                             Updated_dt = r.Updated_dt,


                         };
            return result.ToList();
        }
        public List<ActionsDto> FetchForActionTakerAndCategory(string Action_Taker_name,int categoryId)
        {
            var result = from r in db.Actions
                         where r.Action_For == Action_Taker_name && r.Category_id == categoryId && r.Active == 1
                         select new ActionsDto
                         {
                             Id = r.Id,
                             Note = r.Note,
                             Code = r.Code,
                             Description = r.Description,
                             Action_For = r.Action_For,
                             Active = r.Active,
                             Category_id = r.Category_id,
                             Created_by = r.Created_by,
                             Created_dt = r.Created_dt,
                             Updated_by = r.Updated_by,
                             Updated_dt = r.Updated_dt,


                         };
            return result.ToList();
        }
        public List<ActionsDto> FetchForCareTeam(int Action_Taker_id)
        {
            var result = from r in db.Actions
                         join c in db.RuleActions_Category on r.Category_id equals c.Id
                         where r.Active == 1
                         select new ActionsDto
                         {
                             Id = r.Id,
                             Note = r.Note,
                             Code = r.Code,
                             Description = r.Description,
                             Action_For = r.Action_For,
                             Active = r.Active,
                             Category_id = r.Category_id,
                             CategoryCode = c.Code,
                             Created_by = r.Created_by,
                             Created_dt = r.Created_dt,
                             Updated_by = r.Updated_by,
                             Updated_dt = r.Updated_dt,


                         };
            return result.ToList();
        }
        public List<ActionsDto> FetchForCareTeam(int Category_id, int Action_Taker_id)
        {
            var result = from r in db.Actions
                         join c in db.RuleActions_Category on r.Category_id equals c.Id
                         where r.Active == 1
                         select new ActionsDto
                         {
                             Id = r.Id,
                             Note = r.Note,
                             Code = r.Code,
                             Description = r.Description,
                             Action_For = r.Action_For,
                             Active = r.Active,
                             Category_id = r.Category_id,
                             CategoryCode = c.Code,
                             Created_by = r.Created_by,
                             Created_dt = r.Created_dt,
                             Updated_by = r.Updated_by,
                             Updated_dt = r.Updated_dt,


                         };
            return result.ToList();
        }
        public bool Exists(int Id)
        {
            var result = (from r in db.Actions
                          where r.Id == Id
                          select r.Id).Count() > 0;
            return result;
        }

        public void Insert(ActionsDto item)
        {
            var newItem = new Actions
            {
                Note = item.Note,
                Code = item.Code,
                Description = item.Description,
                Action_For = item.Action_For,
                Active = item.Active,
                Category_id = item.Category_id,
                Created_by = item.Created_by,
                Created_dt = item.Created_dt,
                Updated_by = item.Updated_by,
                Updated_dt = item.Updated_dt,
            };

            db.Actions.Add(newItem);
            db.SaveChanges();
            item.Id = newItem.Id;
            //item.LastChanged = newItem.LastChanged;
        }

        public void Update(ActionsDto item)
        {
            var data = (from r in db.Actions
                        where r.Id == item.Id
                        select r).FirstOrDefault();
            if (data == null)
                throw new DataNotFoundException("Actions");
            // if (!data.LastChanged.Matches(item.LastChanged))
            // throw new ConcurrencyException("TableRights");
            //  data.Id=item.Id
            data.Note = item.Note;
            data.Code = item.Code;
            data.Description = item.Description;
            data.Action_For = item.Action_For;
            data.Active = item.Active;
            data.Category_id = item.Category_id;
            data.Created_by = item.Created_by;
            data.Created_dt = item.Created_dt;
            data.Updated_by = item.Updated_by;
            data.Updated_dt = item.Updated_dt;
            var count = db.SaveChanges();
        }

        public void Delete(int id)
        {
            var data = (from r in db.Actions
                        where r.Id == id
                        select r).FirstOrDefault();
            if (data != null)
            {
                db.Actions.Remove(data);
                db.SaveChanges();
            }
        }
    }

    
}