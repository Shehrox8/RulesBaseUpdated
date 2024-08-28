using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection.Emit;
using Rule.Dal;
using Rule.DalEfCore.Configuration;

namespace Rule.DalEfCore
{
    public class Rule_ActionsDal : IRule_ActionsDal
    {
        /*  private static readonly List<Rule_ActionsData> Rule_Actions = new List<Rule_ActionsData>
            {
              new Rule_ActionsData { Rule_Actionsname = "manager", Password = "manager", Roles = new string[] { "ProjectManager" }},
              new Rule_ActionsData { Rule_Actionsname = "admin", Password = "admin", Roles = new string[] { "Administrator" }}
            };
          */

        private readonly SecurityDBContext db;
       

        public Rule_ActionsDal(SecurityDBContext context)
        {
            db = context;
        }
        public List<Rule_ActionsDto> Fetch()
        {
            var result = from r in db.Rule_Actions
                         join s in db.Rules on r.Rule_id equals s.Id
                         select new Rule_ActionsDto
                         {
                             Id = r.Id,
                             Note = r.Note,
                             Rule_id = r.Rule_id,
                             Rule_Name = s.Title,
                             Action_Taker_id = r.ActionTaker_id,
                             Sequence_no = r.Sequence_no,
                             Created_by = r.Created_by,
                             Created_dt = r.Created_dt,
                             Updated_by = r.Updated_by,
                             Updated_dt = r.Updated_dt

                         };
            return result.ToList();
        }


        public Rule_ActionsDto Fetch(int id)
        {
            var result = (from r in db.Rule_Actions
                          join s in db.Rules on r.Rule_id equals s.Id
                          where r.Id == id
                          select new Rule_ActionsDto
                          {
                              Id = r.Id,
                              Note = r.Note,
                              Rule_id = r.Rule_id,
                              Rule_Name = s.Title,
                              Action_Taker_id = r.ActionTaker_id,
                              Sequence_no = r.Sequence_no,
                              Created_by = r.Created_by,
                              Created_dt = r.Created_dt,
                              Updated_by = r.Updated_by,
                              Updated_dt = r.Updated_dt



                          }).FirstOrDefault();
            if (result == null)
                throw new DataNotFoundException("Rule_Actions");
            return result;
        }

        public List<Rule_ActionsDto> FetchForRule(int Rule_id)
        {
            var result = from r in db.Rule_Actions
                         join s in db.Rules on r.Rule_id equals s.Id
                         where r.Rule_id == Rule_id
                         select new Rule_ActionsDto
                         {
                             Id = r.Id,
                             Note = r.Note,
                             Rule_id = r.Rule_id,
                             Rule_Name= s.Title,
                             Action_Taker_id = r.ActionTaker_id,
                             Sequence_no = r.Sequence_no,
                             Created_by = r.Created_by,
                             Created_dt = r.Created_dt,
                             Updated_by = r.Updated_by,
                             Updated_dt = r.Updated_dt


                         };
            return result.ToList();
        }

        public List<Rule_ActionsDto> FetchForCareTeam(int Action_Taker_id)
        {
            var result = from r in db.Rule_Actions
                         join s in db.Rules on r.Rule_id equals s.Id
                         where r.ActionTaker_id == Action_Taker_id
                         select new Rule_ActionsDto
                         {
                             Id = r.Id,
                             Note = r.Note,
                             Rule_id = r.Rule_id,
                             Rule_Name = s.Title,
                             Action_Taker_id = r.ActionTaker_id,
                             Sequence_no = r.Sequence_no,
                             Created_by = r.Created_by,
                             Created_dt = r.Created_dt,
                             Updated_by = r.Updated_by,
                             Updated_dt = r.Updated_dt


                         };
            return result.ToList();
        }
        public List<Rule_ActionsDto> FetchForCareTeam(int Rule_id, int Action_Taker_id)
        {
            var result = from r in db.Rule_Actions
                         join s in db.Rules on r.Rule_id equals s.Id
                         where r.Rule_id == Rule_id && r.ActionTaker_id == Action_Taker_id
                         select new Rule_ActionsDto
                         {
                             Id = r.Id,
                             Note = r.Note,
                             Rule_id = r.Rule_id,
                             Rule_Name= s.Title,
                             Action_Taker_id = r.ActionTaker_id,
                             Sequence_no = r.Sequence_no,
                             Created_by = r.Created_by,
                             Created_dt = r.Created_dt,
                             Updated_by = r.Updated_by,
                             Updated_dt = r.Updated_dt


                         };
            return result.ToList();
        }
        public bool Exists(int Id)
        {
            var result = (from r in db.Rule_Actions
                          where r.Id == Id
                          select r.Id).Count() > 0;
            return result;
        }

        public void Insert(Rule_ActionsDto item)
        {
            var newItem = new Rule_Actions
            {
                Note = item.Note,
                Rule_id = item.Rule_id,
                ActionTaker_id = item.Action_Taker_id,
                Sequence_no = item.Sequence_no,
                Created_by = item.Created_by,
                Created_dt = item.Created_dt,
                Updated_by = item.Updated_by,
                Updated_dt = item.Updated_dt,
            };

            db.Rule_Actions.Add(newItem);
            db.SaveChanges();
            item.Id = newItem.Id;
            //item.LastChanged = newItem.LastChanged;
        }

        public void Update(Rule_ActionsDto item)
        {
            var data = (from r in db.Rule_Actions
                        where r.Id == item.Id
                        select r).FirstOrDefault();
            if (data == null)
                throw new DataNotFoundException("Rule_Actions");
            // if (!data.LastChanged.Matches(item.LastChanged))
            // throw new ConcurrencyException("TableRights");
            //  data.Id=item.Id
            data.Note = item.Note;
            data.Rule_id = item.Rule_id;
            data.ActionTaker_id = item.Action_Taker_id;
            data.Sequence_no = item.Sequence_no;
            data.Created_by = item.Created_by;
            data.Created_dt = item.Created_dt;
            data.Updated_by = item.Updated_by;
            data.Updated_dt = item.Updated_dt;

            var count = db.SaveChanges();
        }

        public void Delete(int id)
        {
            var data = (from r in db.Rule_Actions
                        where r.Id == id
                        select r).FirstOrDefault();
            if (data != null)
            {
                db.Rule_Actions.Remove(data);
                db.SaveChanges();
            }
        }
    }

    
}