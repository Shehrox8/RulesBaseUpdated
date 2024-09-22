using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Rule.Dal
{
    public class Patient_Diet_PlanDto
    {

        public int Id { get; set; }
        public int Patient_id { get; set; }
        public int Provider_id { get; set; }
        public int Diet_Plan_id { get; set; }
        public DateTime? Start_Date { get; set; }
        public DateTime? End_Date { get; set; }
        public bool Deleted { get; set; }
        public bool Active { get; set; }
        public string? Created_by { get; set; }
        public DateTime? Created_dt { get; set; }
        public string? Updated_by { get; set; }
        public DateTime? Updated_dt { get; set; }
        public string? Diet_Name { get; set; }
        public string? Diet_Description { get; set; }
        //public List<Diet_Plan_MealsDto> Diet_Plan_Meals { get; set; }
        //public List<Patient_Diet_Plan_MealsDto> Patient_Diet_Plan_Meals { get; set; }

    }
}