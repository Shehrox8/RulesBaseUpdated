using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Rule.Dal
{
    public class RuleActions_RepoDto
    {

        public int Id { get; set; }
        public string? Code { get; set; }
        public string? Description { get; set; }
        public int Category_id { get; set; }
        public int Active { get; set; }
        public string? Created_by { get; set; }
        public DateTime? Created_dt { get; set; }
        public string? Updated_by { get; set; }
        public DateTime? Updated_dt { get; set; }
    }
}