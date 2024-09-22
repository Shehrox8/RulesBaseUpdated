using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Rule.Dal
{
    public class Patient_Diet_Plan_NotesDto
    {

        public int Id { get; set; }
        public int Patient_Diet_Plan_Id { get; set; }
        public DateTime? Date { get; set; }
        public string? Notes { get; set; }
       
        public string? Created_by { get; set; }
        public DateTime? Created_dt { get; set; }
        public string? Updated_by { get; set; }
        public DateTime? Updated_dt { get; set; }
    }
}