using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection.Emit;
using Rule.Dal;
using Rule.Dal;
using Rule.DalEfCore.Configuration;

namespace Rule.DalEfCore
{
    public class Patient_Diet_Plan_NotesDal : IPatient_Diet_Plan_NotesDal
    {
        /*  private static readonly List<Patient_Diet_Plan_NotesData> Patient_Diet_Plan_Notes = new List<Patient_Diet_Plan_NotesData>
            {
              new Patient_Diet_Plan_NotesData { Patient_Diet_Plan_NotesPatient_Diet_Plan_Id = "manager", Password = "manager", Roles = new string[] { "ProjectManager" }},
              new Patient_Diet_Plan_NotesData { Patient_Diet_Plan_NotesPatient_Diet_Plan_Id = "admin", Password = "admin", Roles = new string[] { "Administrator" }}
            };
          */

        private readonly SecurityDBContext db;
       

        public Patient_Diet_Plan_NotesDal(SecurityDBContext context)
        {
            db = context;
        }
        public List<Patient_Diet_Plan_NotesDto> Fetch()
        {
            var result = from r in db.Patient_Diet_Plan_Notes
                        
                         select new Patient_Diet_Plan_NotesDto
                         {
                             Id = r.Id,
                             Patient_Diet_Plan_Id = r.Patient_Diet_Plan_Id,
                             Date = r.Date,
                             Notes = r.Notes,
                             Created_by = r.Created_by,
                             Created_dt = r.Created_dt,
                             Updated_by = r.Updated_by,
                             Updated_dt = r.Updated_dt

                         };
            
            return result.ToList();
        }


        public Patient_Diet_Plan_NotesDto Fetch(int id)
        {
            var result = (from r in db.Patient_Diet_Plan_Notes
                          where r.Id == id
                          select new Patient_Diet_Plan_NotesDto
                          {
                              Id = r.Id,
                              Patient_Diet_Plan_Id = r.Patient_Diet_Plan_Id,
                              Date = r.Date,
                              Notes = r.Notes,
                              Created_by = r.Created_by,
                              Created_dt = r.Created_dt,
                              Updated_by = r.Updated_by,
                              Updated_dt = r.Updated_dt



                          }).FirstOrDefault();
            if (result == null)
                throw new DataNotFoundException("Patient_Diet_Plan_Notes");
            return result;
        }

        public List<Patient_Diet_Plan_NotesDto> FetchForPatientDietPlanId(int Patient_Diet_Plan_Id)
        {
            var result = from r in db.Patient_Diet_Plan_Notes
                         where r.Patient_Diet_Plan_Id == Patient_Diet_Plan_Id
                         select new Patient_Diet_Plan_NotesDto
                         {
                             Id = r.Id,
                             Patient_Diet_Plan_Id = r.Patient_Diet_Plan_Id,
                             Date = r.Date,
                             Notes = r.Notes,
                             Created_by = r.Created_by,
                             Created_dt = r.Created_dt,
                             Updated_by = r.Updated_by,
                             Updated_dt = r.Updated_dt


                         };
            return result.ToList();
        }

        public List<Patient_Diet_Plan_NotesDto> FetchForPatientDietPlanIdByDate(int Patient_Diet_Plan_Id, DateTime? date)
        {
            var result = from r in db.Patient_Diet_Plan_Notes
                         where r.Patient_Diet_Plan_Id == Patient_Diet_Plan_Id && r.Date == date
                         select new Patient_Diet_Plan_NotesDto
                         {
                             Id = r.Id,
                             Patient_Diet_Plan_Id = r.Patient_Diet_Plan_Id,
                             Date = r.Date,
                             Notes = r.Notes,
                             Created_by = r.Created_by,
                             Created_dt = r.Created_dt,
                             Updated_by = r.Updated_by,
                             Updated_dt = r.Updated_dt


                         };
            return result.ToList();
        }



        public bool Exists(int Id)
        {
            var result = (from r in db.Patient_Diet_Plan_Notes
                          where r.Id == Id
                          select r.Id).Count() > 0;
            return result;
        }

        public void Insert(Patient_Diet_Plan_NotesDto item)
        {
            var newItem = new Patient_Diet_Plan_Notes
            {
                Patient_Diet_Plan_Id = item.Patient_Diet_Plan_Id,
                Date = item.Date,
                Notes = item.Notes,
                Created_by = item.Created_by,
                Created_dt = item.Created_dt,
                Updated_by = item.Updated_by,
                Updated_dt = item.Updated_dt,
            };

            db.Patient_Diet_Plan_Notes.Add(newItem);
            db.SaveChanges();
            item.Id = newItem.Id;
            //item.LastChanged = newItem.LastChanged;
        }

        public void Update(Patient_Diet_Plan_NotesDto item)
        {
            var data = (from r in db.Patient_Diet_Plan_Notes
                        where r.Id == item.Id
                        select r).FirstOrDefault();
            if (data == null)
                throw new DataNotFoundException("Patient_Diet_Plan_Notes");
            // if (!data.LastChanged.Matches(item.LastChanged))
            // throw new ConcurrencyException("TableRights");
            //  data.Id=item.Id
            data.Patient_Diet_Plan_Id = item.Patient_Diet_Plan_Id;
            data.Date = item.Date;
            data.Notes = item.Notes;
            data.Created_by = item.Created_by;
            data.Created_dt = item.Created_dt;
            data.Updated_by = item.Updated_by;
            data.Updated_dt = item.Updated_dt;

            var count = db.SaveChanges();
        }

        public void Delete(int id)
        {
            var data = (from r in db.Patient_Diet_Plan_Notes
                        where r.Id == id
                        select r).FirstOrDefault();
            if (data != null)
            {
                db.Patient_Diet_Plan_Notes.Remove(data);
                db.SaveChanges();
            }
        }
    }
}