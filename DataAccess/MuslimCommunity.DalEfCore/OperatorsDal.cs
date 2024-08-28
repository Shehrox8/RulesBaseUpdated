using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection.Emit;
using Rule.Dal;
using Rule.DalEfCore.Configuration;

namespace Rule.DalEfCore
{
    public class OperatorsDal : IOperatorsDal
    {
        /*  private static readonly List<OperatorsData> Operators = new List<OperatorsData>
            {
              new OperatorsData { OperatorsOperator_User_Friendly_Name = "manager", Password = "manager", Roles = new string[] { "ProjectManager" }},
              new OperatorsData { OperatorsOperator_User_Friendly_Name = "admin", Password = "admin", Roles = new string[] { "Administrator" }}
            };
          */

        private readonly SecurityDBContext db;
       

        public OperatorsDal(SecurityDBContext context)
        {
            db = context;
        }
        public List<OperatorsDto> Fetch()
        {
            var result = from r in db.Operators
                        
                         select new OperatorsDto
                         {
                             Id = r.Id,
                             Field_Data_Type = r.Field_Data_Type,
                             Operator_User_Friendly_Name = r.Operator_User_Friendly_Name,
                             Operator = r.Operator,
                             Format = r.Format,
                             Like_Operator = r.Like_Operator,
                             Enclosure = r.Enclosure,
                             Created_by = r.Created_by,
                             Created_dt = r.Created_dt,
                             Updated_by = r.Updated_by,
                             Updated_dt = r.Updated_dt

                         };
            
            return result.ToList();
        }

        public List<OperatorsDto> FetchForDataType(string dataType)
        {
            var result = from r in db.Operators
                         where r.Field_Data_Type.Contains(dataType)
                         select new OperatorsDto
                         {
                             Id = r.Id,
                             Field_Data_Type = r.Field_Data_Type,
                             Operator_User_Friendly_Name = r.Operator_User_Friendly_Name,
                             Operator = r.Operator,
                             Format = r.Format,
                             Like_Operator = r.Like_Operator,
                             Enclosure = r.Enclosure,
                             Created_by = r.Created_by,
                             Created_dt = r.Created_dt,
                             Updated_by = r.Updated_by,
                             Updated_dt = r.Updated_dt

                         };

            return result.ToList();
        }


        public OperatorsDto Fetch(int id)
        {
            var result = (from r in db.Operators
                          where r.Id == id
                          select new OperatorsDto
                          {
                              Id = r.Id,
                              Field_Data_Type = r.Field_Data_Type,
                              Operator_User_Friendly_Name = r.Operator_User_Friendly_Name,
                              Operator = r.Operator,
                              Format = r.Format,
                              Like_Operator = r.Like_Operator,
                              Enclosure = r.Enclosure,
                              Created_by = r.Created_by,
                              Created_dt = r.Created_dt,
                              Updated_by = r.Updated_by,
                              Updated_dt = r.Updated_dt



                          }).FirstOrDefault();
            if (result == null)
                throw new DataNotFoundException("Operators");
            return result;
        }

        public List<OperatorsDto> FetchForName(string Operator_User_Friendly_Name)
        {
            var result = from r in db.Operators
                         where r.Operator_User_Friendly_Name.Contains(Operator_User_Friendly_Name)
                         select new OperatorsDto
                         {
                             Id = r.Id,
                             Field_Data_Type = r.Field_Data_Type,
                             Operator_User_Friendly_Name = r.Operator_User_Friendly_Name,
                             Operator = r.Operator,
                             Format = r.Format,
                             Like_Operator = r.Like_Operator,
                             Enclosure = r.Enclosure,
                             Created_by = r.Created_by,
                             Created_dt = r.Created_dt,
                             Updated_by = r.Updated_by,
                             Updated_dt = r.Updated_dt


                         };
            return result.ToList();
        }



        public bool Exists(int Id)
        {
            var result = (from r in db.Operators
                          where r.Id == Id
                          select r.Id).Count() > 0;
            return result;
        }

        public void Insert(OperatorsDto item)
        {
            var newItem = new Operators
            {
                Field_Data_Type = item.Field_Data_Type,
                Operator_User_Friendly_Name = item.Operator_User_Friendly_Name, 
                Operator = item.Operator,
                Format = item.Format,
                Like_Operator = item.Like_Operator,
                Enclosure = item.Enclosure,
                Created_by = item.Created_by,
                Created_dt = item.Created_dt,
                Updated_by = item.Updated_by,
                Updated_dt = item.Updated_dt,
            };

            db.Operators.Add(newItem);
            db.SaveChanges();
            item.Id = newItem.Id;
            //item.LastChanged = newItem.LastChanged;
        }

        public void Update(OperatorsDto item)
        {
            var data = (from r in db.Operators
                        where r.Id == item.Id
                        select r).FirstOrDefault();
            if (data == null)
                throw new DataNotFoundException("Operators");
            // if (!data.LastChanged.Matches(item.LastChanged))
            // throw new ConcurrencyException("TableRights");
            //  data.Id=item.Id
            data.Field_Data_Type = item.Field_Data_Type;
            data.Operator_User_Friendly_Name = item.Operator_User_Friendly_Name;
            data.Operator = item.Operator;
            data.Format = item.Format;
            data.Like_Operator = item.Like_Operator;
            data.Enclosure = item.Enclosure;
            data.Created_by = item.Created_by;
            data.Created_dt = item.Created_dt;
            data.Updated_by = item.Updated_by;
            data.Updated_dt = item.Updated_dt;

            var count = db.SaveChanges();
        }

        public void Delete(int id)
        {
            var data = (from r in db.Operators
                        where r.Id == id
                        select r).FirstOrDefault();
            if (data != null)
            {
                db.Operators.Remove(data);
                db.SaveChanges();
            }
        }
    }

    public class OperatorsData
    {
        public int Id { get; set; }
        public string OperatorsOperator_User_Friendly_Name { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string? FullOperator_User_Friendly_Name { get; set; }
        public string? PublicEmail { get; set; }
        public string? Bio { get; set; }
        public string? LinkdInProfileURL { get; set; }
        public string? TwitterOperatorsOperator_User_Friendly_Name { get; set; }
        public string? Company { get; set; }
        public string? Location { get; set; }

        public string? Entered_By { get; set; }
        public string? Modified_By { get; set; }
        public int? Default_Role_Id { get; set; }
        public string Invitation_Code { get; set; }
        //public int? org_id { get; set; }
        //public int? masjid_id { get; set; }
        public string? First_Operator_User_Friendly_Name { get; set; }
        public string? Middle_Operator_User_Friendly_Name { get; set; }
        public string? Last_Operator_User_Friendly_Name { get; set; }
        public string? Phone { get; set; }
        public string? Street_No { get; set; }
        public string? StreetOperator_User_Friendly_Name { get; set; }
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
        public string? OperatorsToken { get; set; }
        public string? ImageLink { get; set; }
        public string[]? Roles { get; set; }
    }
}