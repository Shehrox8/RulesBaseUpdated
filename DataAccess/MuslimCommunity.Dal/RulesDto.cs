using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Rule.Dal
{
    public class RulesDto
    {

        public int Id { get; set; }
        //public List<Rule_ActionsDto>? Notes { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        //public string? Module_name { get; set; }
        //public string? Operator { get; set; }
        //public string? Compare_value_type { get; set; }
        //public string? Compare_value { get; set; }
        //public string? Target_user_type { get; set; }
        //public string? Field_name { get; set; }
        public string? Where_Clause { get; set; }
        public string? Select_Clause { get; set; }
        public string? From_Clause { get; set; }
        public string? Join_Clause { get; set; }
        public string? Severity { get; set; }
        public int? Severity_Id { get; set; }
        public int Sms { get; set; }
        public int Email { get; set; }
        public int Active { get; set; }
        public string? Created_by { get; set; }
        public DateTime? Created_dt { get; set; }
        public string? Updated_by { get; set; }
        public DateTime? Updated_dt { get; set; }


    }
}