using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection.Emit;
using Rule.Dal;
using Rule.DalEfCore.Configuration;

namespace Rule.DalEfCore
{
    public class Rule_ActionsNewDal : IRule_ActionsNewDal
    {
        /*  private static readonly List<Rule_ActionsNewData> Rule_ActionsNew = new List<Rule_ActionsNewData>
            {
              new Rule_ActionsNewData { Rule_ActionsNewname = "manager", Password = "manager", Roles = new string[] { "ProjectManager" }},
              new Rule_ActionsNewData { Rule_ActionsNewname = "admin", Password = "admin", Roles = new string[] { "Administrator" }}
            };
          */

        private readonly SecurityDBContext db;
       

        public Rule_ActionsNewDal(SecurityDBContext context)
        {
            db = context;
        }
        public List<Rule_ActionsNewDto> Fetch()
        {
            var result = from r in db.Rule_ActionsNew
                         select new Rule_ActionsNewDto
                         {
                             Rule_id = r.Rule_id,
                             Actions_id = r.Actions_id,
                             ActionTaker_id = r.ActionTaker_id,
                             Actions_Note = r.Actions_Note,
                             Sequence_no = r.Sequence_no,
                             Created_by = r.Created_by,
                             Created_dt = r.Created_dt,
                             Updated_by = r.Updated_by,
                             Updated_dt = r.Updated_dt,
                             Severity = r.Severity,
                             Severity_Id = r.Severity_Id,

                         };
            return result.ToList();
        }


        public Rule_ActionsNewDto Fetch(int Rule_id, int Actions_id, int ActionTaker_id)
        {
            var result = (from r in db.Rule_ActionsNew
                          where r.Rule_id == Rule_id && r.Actions_id == Actions_id && r.ActionTaker_id == ActionTaker_id
                          select new Rule_ActionsNewDto
                          {
                              Rule_id = r.Rule_id,
                              Actions_id = r.Actions_id,
                              ActionTaker_id = r.ActionTaker_id,
                              Actions_Note = r.Actions_Note,
                              Sequence_no = r.Sequence_no,
                              Created_by = r.Created_by,
                              Created_dt = r.Created_dt,
                              Updated_by = r.Updated_by,
                              Updated_dt = r.Updated_dt,
                              Severity = r.Severity,
                              Severity_Id = r.Severity_Id,

                          }).FirstOrDefault();
            if (result == null)
                throw new DataNotFoundException("Rule_ActionsNew");
            return result;
        }

        public List<Rule_ActionsNewDto> FetchForRule(int Rule_id)
        {
            var result = from r in db.Rule_ActionsNew
                         where r.Rule_id == Rule_id
                         select new Rule_ActionsNewDto
                         {
                             Rule_id = r.Rule_id,
                             Actions_id = r.Actions_id,
                             ActionTaker_id = r.ActionTaker_id,
                             Actions_Note = r.Actions_Note,
                             Sequence_no = r.Sequence_no,
                             Created_by = r.Created_by,
                             Created_dt = r.Created_dt,
                             Updated_by = r.Updated_by,
                             Updated_dt = r.Updated_dt,
                             Severity=r.Severity,
                             Severity_Id = r.Severity_Id,
                         };
            return result.ToList();
        }

        public List<Rule_ActionsNewDto> FetchForActions(int Actions_id)
        {
            var result = from r in db.Rule_ActionsNew
                         where r.Actions_id == Actions_id
                         select new Rule_ActionsNewDto
                         {
                             Rule_id = r.Rule_id,
                             Actions_id = r.Actions_id,
                             ActionTaker_id = r.ActionTaker_id,
                             Actions_Note = r.Actions_Note,
                             Sequence_no = r.Sequence_no,
                             Created_by = r.Created_by,
                             Created_dt = r.Created_dt,
                             Updated_by = r.Updated_by,
                             Updated_dt = r.Updated_dt,
                             Severity = r.Severity,
                             Severity_Id = r.Severity_Id,
                         };
            return result.ToList();
        }
        public List<Rule_ActionsNewDto> FetchForActionTaker(int ActionTaker_id)
        {
            var result = from r in db.Rule_ActionsNew
                         where r.ActionTaker_id == ActionTaker_id
                         select new Rule_ActionsNewDto
                         {
                             Rule_id = r.Rule_id,
                             Actions_id = r.Actions_id,
                             ActionTaker_id = r.ActionTaker_id,
                             Actions_Note = r.Actions_Note,
                             Sequence_no = r.Sequence_no,
                             Created_by = r.Created_by,
                             Created_dt = r.Created_dt,
                             Updated_by = r.Updated_by,
                             Updated_dt = r.Updated_dt,
                             Severity = r.Severity,
                             Severity_Id = r.Severity_Id,
                         };
            return result.ToList();
        }
        public List<Rule_ActionsNewDto> FetchForRuleActionTaker(int Rule_id, int Actions_id, int ActionTaker_id)
        {
            var result = from r in db.Rule_ActionsNew
                         join s in db.Severity on r.Severity_Id equals s.Id
                         where r.Rule_id == Rule_id && r.Actions_id == Actions_id && r.ActionTaker_id == ActionTaker_id
                         select new Rule_ActionsNewDto
                         {
                             Rule_id = r.Rule_id,
                             Actions_id = r.Actions_id,
                             ActionTaker_id = r.ActionTaker_id,
                             Actions_Note = r.Actions_Note,
                             Sequence_no =r.Sequence_no,
                             Created_by = r.Created_by,
                             Created_dt = r.Created_dt,
                             Updated_by = r.Updated_by,
                             Updated_dt = r.Updated_dt,
                             Severity = r.Severity,
                             Severity_Id = r.Severity_Id,
                             Severity_Name = s.Name,
                         };
            return result.ToList();
        }
        public List<Rule_ActionsNewDto> FetchForRuleandActionTaker(int Rule_id, int ActionTaker_id)
        {
            var result = from r in db.Rule_ActionsNew
                         join s in db.Severity on r.Severity_Id equals s.Id
                         where r.Rule_id == Rule_id && r.ActionTaker_id == ActionTaker_id
                         select new Rule_ActionsNewDto
                         {
                             Rule_id = r.Rule_id,
                             Actions_id = r.Actions_id,
                             ActionTaker_id = r.ActionTaker_id,
                             Actions_Note = r.Actions_Note,
                             Sequence_no = r.Sequence_no,
                             Created_by = r.Created_by,
                             Created_dt = r.Created_dt,
                             Updated_by = r.Updated_by,
                             Updated_dt = r.Updated_dt,
                             Severity = r.Severity,
                             Severity_Id = r.Severity_Id,
                             Severity_Name= s.Name,


                         };
            return result.ToList();
        }
        public bool Exists(int Rule_id, int Actions_id, int ActionTaker_id)
        {
            var result = (from r in db.Rule_ActionsNew
                          where r.Rule_id == Rule_id && r.Actions_id == Actions_id && r.ActionTaker_id == ActionTaker_id
                          select r.Rule_id).Count() > 0;

            return result;
        }

        public void Insert(Rule_ActionsNewDto item)
        {
            var newItem = new Rule_ActionsNew
            {
                Rule_id = item.Rule_id,
                Actions_id = item.Actions_id,
                ActionTaker_id = item.ActionTaker_id,
                Actions_Note = item.Actions_Note,
                Sequence_no = item.Sequence_no,
                Created_by = item.Created_by,
                Created_dt = item.Created_dt,
                Updated_by = item.Updated_by,
                Updated_dt = item.Updated_dt,
                Severity = item.Severity,
                Severity_Id = item.Severity_Id,
            };

            db.Rule_ActionsNew.Add(newItem);
            db.SaveChanges();
            //item.LastChanged = newItem.LastChanged;
        }

        public void Update(Rule_ActionsNewDto item)
        {
            var data = (from r in db.Rule_ActionsNew
                        where r.Rule_id == item.Rule_id && r.Actions_id == item.Actions_id && r.ActionTaker_id == item.ActionTaker_id
                        select r).FirstOrDefault();
            if (data == null)
                throw new DataNotFoundException("Rule_ActionsNew");
            // if (!data.LastChanged.Matches(item.LastChanged))
            // throw new ConcurrencyException("TableRights");
            //  data.Id=item.Id
            data.Rule_id = item.Rule_id;
            data.Actions_id = item.Actions_id;
            data.ActionTaker_id = item.ActionTaker_id;
            data.Actions_Note = item.Actions_Note;
            data.Sequence_no = item.Sequence_no;
            data.Created_by = item.Created_by;
            data.Created_dt = item.Created_dt;
            data.Updated_by = item.Updated_by;
            data.Updated_dt = item.Updated_dt;
            data.Severity = item.Severity;
            data.Severity_Id = item.Severity_Id;

            var count = db.SaveChanges();
        }

        public void Delete(int Rule_id, int Actions_id, int ActionTaker_id)
        {
            var data = (from r in db.Rule_ActionsNew
                        where r.Rule_id == Rule_id && r.Actions_id == Actions_id && r.ActionTaker_id == ActionTaker_id
                        select r).FirstOrDefault();
            if (data != null)
            {
                db.Rule_ActionsNew.Remove(data);
                db.SaveChanges();
            }
        }
    }

    
}