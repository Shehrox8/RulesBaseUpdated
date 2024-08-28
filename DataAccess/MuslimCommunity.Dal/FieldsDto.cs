using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Rule.Dal
{
    public class FieldsDto
    {

        public int Id { get; set; }
        public string? Database_Name { get; set; }
        public string? Schema_Name { get; set; }
        public string? Table_Name { get; set; }
        public string? Field_Name { get; set; }
        public string? Field_Data_Type { get; set; }
        public int Field_Length { get; set; }
        public string? Field_User_Friendly_Name { get; set; }
        public string? Created_by { get; set; }
        public DateTime? Created_dt { get; set; }
        public string? Updated_by { get; set; }
        public DateTime? Updated_dt { get; set; }
    }
}