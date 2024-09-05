using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection.Emit;
using Rule.Dal;
using Rule.DalEfCore.Configuration;

namespace Rule.DalEfCore
{
    public class RuleActions_RepoDal : IRuleActions_RepoDal
    {
        /*  private static readonly List<RuleActions_RepoData> RuleActions_Repo = new List<RuleActions_RepoData>
            {
              new RuleActions_RepoData { RuleActions_Reponame = "manager", Password = "manager", Roles = new string[] { "ProjectManager" }},
              new RuleActions_RepoData { RuleActions_Reponame = "admin", Password = "admin", Roles = new string[] { "Administrator" }}
            };
          */

        private readonly SecurityDBContext db;
       

        public RuleActions_RepoDal(SecurityDBContext context)
        {
            db = context;
        }
        public List<RuleActions_RepoDto> Fetch()
        {
            var result = from r in db.RuleActions_Repo
                         where r.Active == 1
                         select new RuleActions_RepoDto
                         {
                             Id = r.Id,
                             Code = r.Code,
                             Description = r.Description,
                             Category_id = r.Category_id,
                             Active = r.Active,
                             Created_by = r.Created_by,
                             Created_dt = r.Created_dt,
                             Updated_by = r.Updated_by,
                             Updated_dt = r.Updated_dt

                         };
            return result.ToList();
        }


        public RuleActions_RepoDto Fetch(int id)
        {
            var result = (from r in db.RuleActions_Repo
                          where r.Id == id && r.Active == 1
                          select new RuleActions_RepoDto
                          {
                              Id = r.Id,
                              Code = r.Code,
                              Description= r.Description,
                              Category_id = r.Category_id,
                              Active = r.Active,
                              Created_by = r.Created_by,
                              Created_dt = r.Created_dt,
                              Updated_by = r.Updated_by,
                              Updated_dt = r.Updated_dt



                          }).FirstOrDefault();
            if (result == null)
                throw new DataNotFoundException("RuleActions_Repo");
            return result;
        }

        public List<RuleActions_RepoDto> FetchForRule(int Category_id)
        {
            var result = from r in db.RuleActions_Repo
                         where r.Category_id == Category_id && r.Active == 1
                         select new RuleActions_RepoDto
                         {
                             Id = r.Id,
                             Code = r.Code,
                             Description = r.Description,
                             Category_id = r.Category_id,
                             Active = r.Active,
                             Created_by = r.Created_by,
                             Created_dt = r.Created_dt,
                             Updated_by = r.Updated_by,
                             Updated_dt = r.Updated_dt


                         };
            return result.ToList();
        }

        public List<RuleActions_RepoDto> FetchForCareTeam(int Action_Taker_id)
        {
            var result = from r in db.RuleActions_Repo
                         where r.Active == 1
                         select new RuleActions_RepoDto
                         {
                             Id = r.Id,
                             Code = r.Code,
                             Description = r.Description,
                             Category_id = r.Category_id,
                             Active = r.Active,
                             Created_by = r.Created_by,
                             Created_dt = r.Created_dt,
                             Updated_by = r.Updated_by,
                             Updated_dt = r.Updated_dt


                         };
            return result.ToList();
        }
        public List<RuleActions_RepoDto> FetchForCareTeam(int Category_id, int Action_Taker_id)
        {
            var result = from r in db.RuleActions_Repo
                         where r.Active == 1
                         select new RuleActions_RepoDto
                         {
                             Id = r.Id,
                             Code = r.Code,
                             Description = r.Description,
                             Category_id = r.Category_id,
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
            var result = (from r in db.RuleActions_Repo
                          where r.Id == Id
                          select r.Id).Count() > 0;
            return result;
        }

        public void Insert(RuleActions_RepoDto item)
        {
            var newItem = new RuleActions_Repo
            {
                Code = item.Code,
                Description = item.Description,
                Category_id = item.Category_id,
                Active = item.Active,
                Created_by = item.Created_by,
                Created_dt = item.Created_dt,
                Updated_by = item.Updated_by,
                Updated_dt = item.Updated_dt,
            };

            db.RuleActions_Repo.Add(newItem);
            db.SaveChanges();
            item.Id = newItem.Id;
            //item.LastChanged = newItem.LastChanged;
        }

        public void Update(RuleActions_RepoDto item)
        {
            var data = (from r in db.RuleActions_Repo
                        where r.Id == item.Id
                        select r).FirstOrDefault();
            if (data == null)
                throw new DataNotFoundException("RuleActions_Repo");
            // if (!data.LastChanged.Matches(item.LastChanged))
            // throw new ConcurrencyException("TableRights");
            //  data.Id=item.Id
            data.Code = item.Code;
            data.Description = item.Description;
            data.Category_id = item.Category_id;
            data.Active = item.Active;
            data.Created_by = item.Created_by;
            data.Created_dt = item.Created_dt;
            data.Updated_by = item.Updated_by;
            data.Updated_dt = item.Updated_dt;

            var count = db.SaveChanges();
        }

        public void Delete(int id)
        {
            var data = (from r in db.RuleActions_Repo
                        where r.Id == id
                        select r).FirstOrDefault();
            if (data != null)
            {
                db.RuleActions_Repo.Remove(data);
                db.SaveChanges();
            }
        }
    }

    
}