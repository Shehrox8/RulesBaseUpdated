using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Rule.Dal
{
    public class Rule_AlertDto
    {

        public int Id { get; set; }
        public int Receiver_id { get; set; }
        public string? Receiver_Type { get; set; }
        public int Rule_id { get; set; }
        public string? Severity { get; set; }
        public int Active { get; set; }
        public int Action_About { get; set; }
        public string? UserName { get; set; }
        public int Deleted { get; set; }
        public bool Read_Receipt { get; set; }
        public string? Created_by { get; set; }
        public DateTime? Created_dt { get; set; }
        public string? Updated_by { get; set; }
        public DateTime? Updated_dt { get; set; }
        public bool? Done { get; set; }
        public List<Rule_Alert_ActionsDto> Rule_Alert_Actions { get; set; }
        public string Rule_Title { get; set; }
    }
}