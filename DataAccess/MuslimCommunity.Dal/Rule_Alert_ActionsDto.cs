using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Rule.Dal
{
    public class Rule_Alert_ActionsDto
    {
        public int Id { get; set; }
        public int RuleAlert_id { get; set; }
        public int Action_id { get; set; }
        public string? Text { get; set; }
        public int Sequence_no { get; set; }
        public string? Severity { get; set; }
        public string? Created_by { get; set; }
        public DateTime? Created_dt { get; set; }
        public string? Updated_by { get; set; }
        public DateTime? Updated_dt { get; set; }
        public bool? IsDone { get; set; }
    }
}