using System;
using System.Linq;
using System.Threading.Tasks;
using Rule.Library;
using Csla;
using Csla.Core;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Rule.Dal;

namespace Rule.Library
{
    [Serializable()]
    public class Patient_Diet_PlanMeals : BusinessListBase<Patient_Diet_PlanMeals, Patient_Diet_Plan_MealsEdit>
    {
        private readonly Patient_Diet_Plan_MealsEditCreator.Factory _Patient_Diet_Plan_MealsEditFactory;

        public Patient_Diet_Plan_MealsEdit Assign(int Diet_plan_Id)
        {
            var image = _Patient_Diet_Plan_MealsEditFactory.GetPatient_Diet_Plan_MealsEditCreator(Diet_plan_Id).Result;
            Add(image);
            return image;
        }

        public async Task<Patient_Diet_Plan_MealsEdit> AssignAsync(int Diet_plan_Id)
        {
            var imageCreator = await _Patient_Diet_Plan_MealsEditFactory.GetPatient_Diet_Plan_MealsEditCreatorAsync(Diet_plan_Id);
            var eventEdit = imageCreator.Result;
            Add(eventEdit);
            return eventEdit;
        }

        public void Remove(int Diet_plan_Id)
        {
            var item = (from r in this
                        where r.Patient_Diet_Plan_id == Diet_plan_Id
                        select r).FirstOrDefault();
            if (item != null)
                Remove(item);
        }

        public bool Contains(int Diet_plan_Id)
        {
            var item = (from r in this
                        where r.Patient_Diet_Plan_id == Diet_plan_Id
                        select r).Count();
            return item > 0;
        }

        public int[] MobileUsers()
        {
            int[] temp = new int[Count];
            /*var result = (from r in this
                        where r.User_Id == userId
                        select r).ToList();*/
            int i = 0;
            foreach (Patient_Diet_Plan_MealsEdit item in this)
            {

                temp[i++] = item.Patient_Diet_Plan_id;

            }
            return temp;
        }

        public bool ContainsDeleted(int Diet_plan_Id)
        {
            var item = (from r in DeletedList
                        where r.Patient_Diet_Plan_id == Diet_plan_Id
                        select r).Count();
            return item > 0;
        }

        [FetchChild]
        private void Fetch(int Diet_plan_Id, [Inject] IPatient_Diet_Plan_MealsDal dal, [Inject] IChildDataPortal<Patient_Diet_Plan_MealsEdit> childDataPortal)
        {
            var data = dal.FetchForDietPlan(Diet_plan_Id);
            using (LoadListMode)
            {
                foreach (var item in data)
                    Add(childDataPortal.FetchChild(item));
                //Add(DataPortal.FetchChild<MasjidAdminEdit>(item));
            }
        }

        //[Fetch]
        //private void Fetch(int Diet_plan_Id, string Notes, [Inject] IEventImagesDal dal, [Inject] IChildDataPortal<Patient_Diet_Plan_MealsEdit> childDataPortal)
        //{
        //    var data = dal.(Diet_plan_Id, Notes);
        //    using (LoadListMode)
        //    {
        //        foreach (var item in data)
        //            Add(childDataPortal.FetchChild(item));
        //        //Add(DataPortal.FetchChild<MasjidAdminEdit>(item));
        //    }
        //}
    }
}