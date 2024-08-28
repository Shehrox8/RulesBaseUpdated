using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Rule.Dal
{
    public class Rule_ActionsDto
    {

        public int Id { get; set; }
        public string? Note { get; set; }

        public string? Rule_Name { get; set; }
        public int Rule_id { get; set; }
        public int Action_Taker_id { get; set; }
        public int Sequence_no { get; set; }
        public string? Created_by { get; set; }
        public DateTime? Created_dt { get; set; }
        public string? Updated_by { get; set; }
        public DateTime? Updated_dt { get; set; }
    }
}