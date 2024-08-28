using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Rule.Dal
{
    public class OperatorsDto
    {

        public int Id { get; set; }
        public string? Field_Data_Type { get; set; }
        public string? Operator_User_Friendly_Name { get; set; }
        public string? Operator { get; set; }
        public string? Format { get; set; }
        public string? Like_Operator { get; set; }
        public string? Enclosure { get; set; }
        public string? Created_by { get; set; }
        public DateTime? Created_dt { get; set; }
        public string? Updated_by { get; set; }
        public DateTime? Updated_dt { get; set; }
    }
}