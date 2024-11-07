using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Rule.Dal
{
    public class RuleActions_CategoryDto
    {

        public int Id { get; set; }
        public string? Code { get; set; }
        public string? Description { get; set; }
        public int? Parent_Cat { get; set; }
        public string? Created_by { get; set; }
        public string? Type { get; set; }
        public DateTime? Created_dt { get; set; }
        public string? Updated_by { get; set; }
        public DateTime? Updated_dt { get; set; }
        public List<RuleActions_CategoryDto>? Childeran { get; set; }
        public bool IsExpanded { get; set; } = false;
        public bool Show_In_Menu { get; set; }

    }
}