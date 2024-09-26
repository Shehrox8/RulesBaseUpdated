using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Rule.Dal
{
    public class Rule_ActionsNewDto
    {

        public int Rule_id { get; set; }
        public int Actions_id { get; set; }
        public int ActionTaker_id { get; set; }
        public string? Actions_Note { get; set; }
        public int Sequence_no { get; set; }
        public string? Created_by { get; set; }
        public DateTime? Created_dt { get; set; }
        public string? Updated_by { get; set; }
        public DateTime? Updated_dt { get; set; }
        public string? Severity { get; set; }
        public int? Severity_Id { get; set; }
           public string? Severity_Name { get; set; }
    }
}