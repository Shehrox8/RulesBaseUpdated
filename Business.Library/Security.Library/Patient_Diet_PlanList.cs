using System;
using System.Linq;
using Csla;
using System.Collections.Generic;
using System.Threading.Tasks;
using Csla.Server;
using Rule.Dal;

namespace Rule.Library
{
    [Serializable()]
    public class Patient_Diet_PlanList : ReadOnlyListBase<Patient_Diet_PlanList, Patient_Diet_PlanInfo>
    {
        public void RemoveChild(int id)
        {
            var iro = IsReadOnly;
            IsReadOnly = false;
            try
            {
                var item = this.Where(r => r.Id == id ).FirstOrDefault();
                if (item != null)
                {
                    var index = IndexOf(item);
                    Remove(item);
                }
            }
            finally
            {
                IsReadOnly = iro;
            }
        }
    
        public class Factory
        {
            private IDataPortal<Patient_Diet_PlanList> _dataPortal;

            public Factory(IDataPortal<Patient_Diet_PlanList> dataPortal)
            {
                _dataPortal = dataPortal;
            }

            public async Task<Patient_Diet_PlanList> GetPatient_Diet_PlanListAsync()
            {
                return await _dataPortal.FetchAsync();
            }

            public Patient_Diet_PlanList GetPatient_Diet_PlanList()
            {
                return _dataPortal.Fetch();
            }

        
        }

        [Fetch]
        private void Fetch([Inject] IPatient_Diet_PlanDal dal,
             [Inject] IChildDataPortal<Patient_Diet_PlanInfo> childDataPortal, 
             [Inject] IDataPortal<Patient_Diet_Plan_MealsList> childDataPortalMealsList)
        {
            Fetch(0, 0, 0, dal, childDataPortal, childDataPortalMealsList);
        }

        [Fetch]
        private void Fetch(int Patient_id,  int Provider_id, int Diet_Plan_id, [Inject] IPatient_Diet_PlanDal dal,
            [Inject] IChildDataPortal<Patient_Diet_PlanInfo> childDataPortal,
            [Inject] IDataPortal<Patient_Diet_Plan_MealsList> childDataPortalMealsList)
        {

            using (LoadListMode)
            {
                List<Patient_Diet_PlanDto> list = null;
                //    if (Name == null)
                if (Patient_id != 0 &&  Provider_id == 0 && Diet_Plan_id == 0) 
                    list = dal.FetchForPatient(Patient_id);
                else if (Patient_id == 0 && Provider_id != 0 && Diet_Plan_id == 0)
                    list = dal.FetchForProvider(Provider_id);
                else if (Patient_id == 0 && Provider_id == 0 && Diet_Plan_id != 0)
                    list = dal.FetchForDietPlan(Diet_Plan_id);
                else if (Patient_id != 0 && Diet_Plan_id != 0)
                    list = dal.FetchForPatientDietPlan(Patient_id, Diet_Plan_id);
              

                else
                    list = dal.Fetch();

                foreach (var item in list)
                {
                    //Patient_Diet_Plan_MealsList.Factory o = new Patient_Diet_Plan_MealsList.Factory(childDataPortalMealsList);
                    //List<Patient_Diet_Plan_MealsDto> list2 = o.GetPatient_Diet_Plan_MealsListForPatient(item.Id);
                    //item.Patient_Diet_Plan_Meals = list2;
                    Add(childDataPortal.FetchChild(item));
                }
                   
            }
        }

        [Fetch]
        private void Fetch(int Patient_id, bool history, [Inject] IPatient_Diet_PlanDal dal,
           [Inject] IChildDataPortal<Patient_Diet_PlanInfo> childDataPortal,
           [Inject] IDataPortal<Patient_Diet_Plan_MealsList> childDataPortalMealsList)
        {

            using (LoadListMode)
            {
                List<Patient_Diet_PlanDto> list = null;
                //    if (Name == null)
              
                 if (Patient_id != 0 && history)
                    list = dal.FetchForPatientHistoricEdit(Patient_id);

                else
                    list = dal.Fetch();

                foreach (var item in list)
                {
                    Patient_Diet_Plan_MealsList.Factory o = new Patient_Diet_Plan_MealsList.Factory(childDataPortalMealsList);
                    List<Patient_Diet_Plan_MealsDto> list2 = o.GetPatient_Diet_Plan_MealsListForPatient(item.Id);
                    item.Patient_Diet_Plan_Meals = list2;
                    Add(childDataPortal.FetchChild(item));
                }

            }
        }
    }
}