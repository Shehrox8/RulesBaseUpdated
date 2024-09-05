using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection.Emit;
using Rule.Dal;
using Rule.DalEfCore.Configuration;

namespace Rule.DalEfCore
{
    public class Rule_Alert_ActionsDal : IRule_Alert_ActionsDal
    {
        /*  private static readonly List<Rule_Alert_ActionsData> Rule_Alert_Actions = new List<Rule_Alert_ActionsData>
            {
              new Rule_Alert_ActionsData { Rule_Alert_Actionsname = "manager", Password = "manager", Roles = new string[] { "ProjectManager" }},
              new Rule_Alert_ActionsData { Rule_Alert_Actionsname = "admin", Password = "admin", Roles = new string[] { "Administrator" }}
            };
          */

        private readonly SecurityDBContext db;
       

        public Rule_Alert_ActionsDal(SecurityDBContext context)
        {
            db = context;
        }
        public List<Rule_Alert_ActionsDto> Fetch()
        {
            var result = from r in db.Rule_Alert_Actions
                         select new Rule_Alert_ActionsDto
                         {
                             Id = r.Id,
                             RuleAlert_id = r.RuleAlert_id,
                             Action_id = r.Action_id,
                             Text = r.Text,
                             Sequence_no = r.Sequence_no,
                             Severity = r.Severity,
                             Created_by = r.Created_by,
                             Created_dt = r.Created_dt,
                             Updated_by = r.Updated_by,
                             Updated_dt = r.Updated_dt,
                             IsDone = r.IsDone,

                         };
            return result.ToList();
        }


        public Rule_Alert_ActionsDto Fetch(int id)
        {
            var result = (from r in db.Rule_Alert_Actions
                          select new Rule_Alert_ActionsDto
                          {
                              Id = r.Id,
                              RuleAlert_id = r.RuleAlert_id,
                              Action_id = r.Action_id,
                              Text = r.Text,
                              Sequence_no = r.Sequence_no,
                              Severity = r.Severity,
                              Created_by = r.Created_by,
                              Created_dt = r.Created_dt,
                              Updated_by = r.Updated_by,
                              Updated_dt = r.Updated_dt,
                              IsDone = r.IsDone,


                          }).FirstOrDefault();
            if (result == null)
                throw new DataNotFoundException("Rule_Alert_Actions");
            return result;
        }

        public List<Rule_Alert_ActionsDto> FetchForRuleAlert(int RuleAlert_id)
        {
            var result = from r in db.Rule_Alert_Actions
                         where r.RuleAlert_id == RuleAlert_id
                         orderby r.IsDone, r.Sequence_no
                         select new Rule_Alert_ActionsDto
                         {
                             Id = r.Id,
                             RuleAlert_id = r.RuleAlert_id,
                             Action_id = r.Action_id,
                             Text = r.Text,
                             Sequence_no = r.Sequence_no,
                             Severity = r.Severity,
                             Created_by = r.Created_by,
                             Created_dt = r.Created_dt,
                             Updated_by = r.Updated_by,
                             Updated_dt = r.Updated_dt,
                             IsDone = r.IsDone,


                         };
            return result.ToList();
        }

        public List<Rule_Alert_ActionsDto> FetchForAction(int Action_id)
        {
            var result = from r in db.Rule_Alert_Actions
                         where r.Action_id == Action_id
                         select new Rule_Alert_ActionsDto
                         {
                             Id = r.Id,
                             RuleAlert_id = r.RuleAlert_id,
                             Action_id = r.Action_id,
                             Text = r.Text,
                             Sequence_no = r.Sequence_no,
                             Severity = r.Severity,
                             Created_by = r.Created_by,
                             Created_dt = r.Created_dt,
                             Updated_by = r.Updated_by,
                             Updated_dt = r.Updated_dt,
                             IsDone = r.IsDone,


                         };
            return result.ToList();
        }
        public List<Rule_Alert_ActionsDto> FetchForRuleAlertAction(int Rule_id, int Action_id)
        {
            var result = from r in db.Rule_Alert_Actions
                         select new Rule_Alert_ActionsDto
                         {
                             Id = r.Id,
                             RuleAlert_id = r.RuleAlert_id,
                             Action_id = r.Action_id,
                             Text = r.Text,
                             Sequence_no = r.Sequence_no,
                             Severity = r.Severity,
                             Created_by = r.Created_by,
                             Created_dt = r.Created_dt,
                             Updated_by = r.Updated_by,
                             Updated_dt = r.Updated_dt,
                             IsDone = r.IsDone,


                         };
            return result.ToList();
        }
        public bool Exists(int RuleAlert_id, int Action_id)
        {
            var result = (from r in db.Rule_Alert_Actions
                          where r.RuleAlert_id == RuleAlert_id && r.Action_id == Action_id
                          select r.RuleAlert_id).Count() > 0;
            return result;
        }

        public void Insert(Rule_Alert_ActionsDto item)
        {
            var newItem = new Rule_Alert_Actions
            {
                RuleAlert_id = item.RuleAlert_id,
                Action_id = item.Action_id,
                Text = item.Text,
                Sequence_no = item.Sequence_no,
                Severity = item.Severity,
                Created_by = item.Created_by,
                Created_dt = item.Created_dt,
                Updated_by = item.Updated_by,
                Updated_dt = item.Updated_dt,
                IsDone = item.IsDone,
            };

            db.Rule_Alert_Actions.Add(newItem);
            db.SaveChanges();
            item.Id = newItem.Id;
            item.RuleAlert_id = newItem.RuleAlert_id;
            item.Action_id = newItem.Action_id;
            //item.LastChanged = newItem.LastChanged;
        }

        public void Update(Rule_Alert_ActionsDto item)
        {
            var data = (from r in db.Rule_Alert_Actions
                        where r.Id == item.Id
                        select r).FirstOrDefault();
            if (data == null)
                throw new DataNotFoundException("Rule_Alert_Actions");
            // if (!data.LastChanged.Matches(item.LastChanged))
            // throw new ConcurrencyException("TableRights");
            data.Id = item.Id;
            data.RuleAlert_id = item.RuleAlert_id;
            data.Action_id = item.Action_id;
            data.Text = item.Text;
            data.Sequence_no = item.Sequence_no;
            data.Severity = item.Severity;
            data.Created_by = item.Created_by;
            data.Created_dt = item.Created_dt;
            data.Updated_by = item.Updated_by;
            data.Updated_dt = item.Updated_dt;
            data.IsDone = item.IsDone;

            var count = db.SaveChanges();
        }

        public void Delete(int Id)
        {
            var data = (from r in db.Rule_Alert_Actions
                        where r.Id == Id
                        select r).FirstOrDefault();
            if (data != null)
            {
                db.Rule_Alert_Actions.Remove(data);
                db.SaveChanges();
            }
        }
    }

    
}