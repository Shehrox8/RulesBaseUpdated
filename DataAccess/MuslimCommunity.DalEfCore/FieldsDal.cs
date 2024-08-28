using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection.Emit;
using Rule.Dal;
using Rule.DalEfCore.Configuration;

namespace Rule.DalEfCore
{
    public class FieldsDal : IFieldsDal
    {
        /*  private static readonly List<FieldsData> Fields = new List<FieldsData>
            {
              new FieldsData { FieldsField_Name = "manager", Password = "manager", Roles = new string[] { "ProjectManager" }},
              new FieldsData { FieldsField_Name = "admin", Password = "admin", Roles = new string[] { "Administrator" }}
            };
          */

        private readonly SecurityDBContext db;
       

        public FieldsDal(SecurityDBContext context)
        {
            db = context;
        }
        public List<FieldsDto> Fetch()
        {
            var result = from r in db.Fields
                        
                         select new FieldsDto
                         {
                             Id = r.Id,
                             Table_Name = r.Table_Name,
                             Field_Name = r.Field_Name,
                             Field_Data_Type = r.Field_Data_Type,
                             Field_Length = r.Field_Length,
                             Field_User_Friendly_Name = r.Field_User_Friendly_Name,
                             Created_by = r.Created_by,
                             Created_dt = r.Created_dt,
                             Updated_by = r.Updated_by,
                             Updated_dt = r.Updated_dt,
                             Database_Name = r.Database_Name,
                             Schema_Name = r.Schema_Name,

                         };
            
            return result.ToList();
        }


        public FieldsDto Fetch(int id)
        {
            var result = (from r in db.Fields
                          where r.Id == id
                          select new FieldsDto
                          {
                              Id = r.Id,
                              Table_Name = r.Table_Name,
                              Field_Name = r.Field_Name,
                              Field_Data_Type = r.Field_Data_Type,
                              Field_Length = r.Field_Length,
                              Field_User_Friendly_Name = r.Field_User_Friendly_Name,
                              Created_by = r.Created_by,
                              Created_dt = r.Created_dt,
                              Updated_by = r.Updated_by,
                              Updated_dt = r.Updated_dt,
                              Database_Name = r.Database_Name,
                              Schema_Name = r.Schema_Name,



                          }).FirstOrDefault();
            if (result == null)
                throw new DataNotFoundException("Fields");
            return result;
        }

        public List<FieldsDto> FetchForTableName(string tableName)
        {
            var result = from r in db.Fields
                         where r.Table_Name.Contains(tableName)
                         select new FieldsDto
                         {
                             Id = r.Id,
                             Table_Name = r.Table_Name,
                             Field_Name = r.Field_Name,
                             Field_Data_Type = r.Field_Data_Type,
                             Field_Length = r.Field_Length,
                             Field_User_Friendly_Name = r.Field_User_Friendly_Name,
                             Created_by = r.Created_by,
                             Created_dt = r.Created_dt,
                             Updated_by = r.Updated_by,
                             Updated_dt = r.Updated_dt,
                             Database_Name = r.Database_Name,
                             Schema_Name = r.Schema_Name,


                         };
            return result.ToList();
        }



        public bool Exists(int Id)
        {
            var result = (from r in db.Fields
                          where r.Id == Id
                          select r.Id).Count() > 0;
            return result;
        }

        public void Insert(FieldsDto item)
        {
            var newItem = new Fields
            {
                Table_Name = item.Table_Name,
                Field_Name = item.Field_Name,
                Field_Data_Type = item.Field_Data_Type,
                Field_Length = item.Field_Length,
                Field_User_Friendly_Name = item.Field_User_Friendly_Name, 
                Created_by = item.Created_by,
                Created_dt = item.Created_dt,
                Updated_by = item.Updated_by,
                Updated_dt = item.Updated_dt,
                Database_Name = item.Database_Name,
                Schema_Name = item.Schema_Name,
            };

            db.Fields.Add(newItem);
            db.SaveChanges();
            item.Id = newItem.Id;
            //item.LastChanged = newItem.LastChanged;
        }

        public void Update(FieldsDto item)
        {
            var data = (from r in db.Fields
                        where r.Id == item.Id
                        select r).FirstOrDefault();
            if (data == null)
                throw new DataNotFoundException("Fields");
            // if (!data.LastChanged.Matches(item.LastChanged))
            // throw new ConcurrencyException("TableRights");
            //  data.Id=item.Id
            data.Table_Name = item.Table_Name;
            data.Field_Name = item.Field_Name;
            data.Field_Data_Type = item.Field_Data_Type;
            data.Field_Length = item.Field_Length;
            data.Field_User_Friendly_Name = item.Field_User_Friendly_Name;
            data.Created_by = item.Created_by;
            data.Created_dt = item.Created_dt;
            data.Updated_by = item.Updated_by;
            data.Updated_dt = item.Updated_dt;
            data.Database_Name = item.Database_Name;
            data.Schema_Name = item.Schema_Name;
            var count = db.SaveChanges();
        }

        public void Delete(int id)
        {
            var data = (from r in db.Fields
                        where r.Id == id
                        select r).FirstOrDefault();
            if (data != null)
            {
                db.Fields.Remove(data);
                db.SaveChanges();
            }
        }
    }

    public class FieldsData
    {
        public int Id { get; set; }
        public string FieldsField_Name { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string? FullField_Name { get; set; }
        public string? PublicEmail { get; set; }
        public string? Bio { get; set; }
        public string? LinkdInProfileURL { get; set; }
        public string? TwitterFieldsField_Name { get; set; }
        public string? Company { get; set; }
        public string? Location { get; set; }

        public string? Entered_By { get; set; }
        public string? Modified_By { get; set; }
        public int? Default_Role_Id { get; set; }
        public string Invitation_Code { get; set; }
        //public int? org_id { get; set; }
        //public int? masjid_id { get; set; }
        public string? First_Field_Name { get; set; }
        public string? Middle_Field_Name { get; set; }
        public string? Last_Field_Name { get; set; }
        public string? Phone { get; set; }
        public string? Street_No { get; set; }
        public string? StreetField_Name { get; set; }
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
        public string? FieldsToken { get; set; }
        public string? ImageLink { get; set; }
        public string[]? Roles { get; set; }
    }
}