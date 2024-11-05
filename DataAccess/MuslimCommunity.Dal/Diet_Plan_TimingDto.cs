using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Rule.Dal
{
    public class Diet_Plan_TimingDto
    {
        public int Id { get; set; }
        public int Diet_Plan_Id { get; set; }
        public int Timing_Id { get; set; }
        public string? Time { get; set; }
        public string? Created_by { get; set; }
        public DateTime? Created_dt { get; set; }
        public string? Updated_by { get; set; }
        public DateTime? Updated_dt { get; set; }

     
    }
}