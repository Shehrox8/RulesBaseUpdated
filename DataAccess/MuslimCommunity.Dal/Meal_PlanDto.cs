using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Rule.Dal
{
    public class Meal_PlanDto
    {

        public int Id { get; set; }
        public int Item_id { get; set; }
        public int Time_id { get; set; }
        public int Day_id { get; set; }
        public int Diet_Plan_id { get; set; }
        public int Quantity { get; set; }
        public int Unit { get; set; }
        public string? Created_by { get; set; }
        public DateTime? Created_dt { get; set; }
        public string? Updated_by { get; set; }
        public DateTime? Updated_dt { get; set; }

     
    }
}