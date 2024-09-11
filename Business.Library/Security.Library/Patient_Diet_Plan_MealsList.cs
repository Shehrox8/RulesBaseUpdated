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
    public class Patient_Diet_Plan_MealsList : ReadOnlyListBase<Patient_Diet_Plan_MealsList, Patient_Diet_Plan_MealsInfo>
    {
        public void RemoveChild(int Id)
        {
            var iro = IsReadOnly;
            IsReadOnly = false;
            try
            {
                var item = this.Where(r => r.Id == Id).FirstOrDefault();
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
            private IDataPortal<Patient_Diet_Plan_MealsList> _dataPortal;

            public Factory(IDataPortal<Patient_Diet_Plan_MealsList> dataPortal)
            {
                _dataPortal = dataPortal;
            }

            public async Task<Patient_Diet_Plan_MealsList> GetPatient_Diet_Plan_MealsListAsync()
            {
                return await _dataPortal.FetchAsync();
            }

            public Patient_Diet_Plan_MealsList GetPatient_Diet_Plan_MealsList()
            {
                return _dataPortal.Fetch();
            }

            public Patient_Diet_Plan_MealsList GetPatient_Diet_Plan_MealsList(string Patient_Diet_Plan_MealsName, string RoleName, string Patient_Diet_Plan_MealsToken)
            {
                return _dataPortal.Fetch(Patient_Diet_Plan_MealsName, RoleName, Patient_Diet_Plan_MealsToken);
            }
        }

        [Fetch]
        private void Fetch([Inject] IPatient_Diet_Plan_MealsDal dal,
             [Inject] IChildDataPortal<Patient_Diet_Plan_MealsInfo> childDataPortal, [Inject] IDataPortal<Rule_ActionsList> childDataPortalRule_Actions)
        {
            Fetch(null, dal, childDataPortal, childDataPortalRule_Actions);
        }

        [Fetch]
        private void Fetch(string Name, [Inject] IPatient_Diet_Plan_MealsDal dal,
                   [Inject] IChildDataPortal<Patient_Diet_Plan_MealsInfo> childDataPortal, [Inject] IDataPortal<Rule_ActionsList> childDataPortalRule_Actions)
        {
            //ControlInfo obhControlInfo = ControlList.GetControlList("PRIVATE_KEY").First<ControlInfo>();//Added Latest

            using (LoadListMode)
            {
                List<Patient_Diet_Plan_MealsDto> list = null;
                //    if (Name == null)
                    list = dal.Fetch();



                foreach (var item in list)
                {

                    Add(childDataPortal.FetchChild(item));
                }
                //Add(DataPortal.FetchChild<EDocumentsInfo>(item, obhControlInfo.control_data));

            }
        }



        //[Fetch]
        //private void Fetch(int orgadmin_Id, int Patient_Diet_Plan_Mealsadmin_Id, [Inject] IPatient_Diet_Plan_MealsDal dal)
        //{
        //    using (LoadListMode)
        //    {
        //        List<Dal.Patient_Diet_Plan_MealsDto> list = null;
        //        if (orgadmin_Id >= 1)
        //            list = dal.FetchForOrgAdmin(orgadmin_Id);
        //        else if (Patient_Diet_Plan_Mealsadmin_Id >= 1)
        //            list = dal.FetchForPatient_Diet_Plan_MealsAdmin(Patient_Diet_Plan_Mealsadmin_Id);
        //        else
        //            list = dal.Fetch();

        //        foreach (var item in list)
        //            Add(DataPortal.FetchChild<Patient_Diet_Plan_MealsInfo>(item));
        //    }
        //}
    }
}