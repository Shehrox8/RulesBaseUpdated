//using System;
//using System.Linq;
//using Csla;
//using System.Collections.Generic;
//using System.Threading.Tasks;
//using Csla.Server;
//using Rule.Dal;

//namespace Rule.Library
//{
//    [Serializable()]
//    public class Nutrition_FactsList : ReadOnlyListBase<Nutrition_FactsList, Nutrition_FactsInfo>
//    {
//        public void RemoveChild(int Id)
//        {
//            var iro = IsReadOnly;
//            IsReadOnly = false;
//            try
//            {
//                var item = this.Where(r => r.Id == Id).FirstOrDefault();
//                if (item != null)
//                {
//                    var index = IndexOf(item);
//                    Remove(item);
//                }
//            }
//            finally
//            {
//                IsReadOnly = iro;
//            }
//        }

//        public class Factory
//        {
//            private IDataPortal<Nutrition_FactsList> _dataPortal;

//            public Factory(IDataPortal<Nutrition_FactsList> dataPortal)
//            {
//                _dataPortal = dataPortal;
//            }

//            public async Task<Nutrition_FactsList> GetNutrition_FactsListAsync()
//            {
//                return await _dataPortal.FetchAsync();
//            }

//            public async Task<Nutrition_FactsList> GetNutrition_FactsListAsync(int food_Id)
//            {
//                return await _dataPortal.FetchAsync(food_Id);
//            }

//            public Nutrition_FactsList GetNutrition_FactsList()
//            {
//                return _dataPortal.Fetch();
//            }

//            //public Nutrition_FactsList GetNutrition_FactsList(string Nutrition_FactsName, string RoleName, string Nutrition_FactsToken)
//            //{
//            //    return _dataPortal.Fetch(Nutrition_FactsName, RoleName, Nutrition_FactsToken);
//            //}
//        }

//        [Fetch]
//        private void Fetch([Inject] INutrition_FactsDal dal,
//             [Inject] IChildDataPortal<Nutrition_FactsInfo> childDataPortal)
//        {
//            Fetch(dal, childDataPortal);
//        }

//        [Fetch]
//        private void Fetch(int Food_id, [Inject] INutrition_FactsDal dal,    
//               [Inject] IChildDataPortal<Nutrition_FactsInfo> childDataPortal)
//        {
//            //ControlInfo obhControlInfo = ControlList.GetControlList("PRIVATE_KEY").First<ControlInfo>();//Added Latest

//            using (LoadListMode)
//            {
//                List<Nutrition_FactsDto> list = null;
//                //    if (Name == null)
//                if (Food_id == 0)
//                    list = dal.Fetch();
//                else

//                    list = dal.FetchForFood(Food_id);


//                foreach (var item in list)
//                {

//                    Add(childDataPortal.FetchChild(item));
//                }
//                //Add(DataPortal.FetchChild<EDocumentsInfo>(item, obhControlInfo.control_data));

//            }
//        }



//        //[Fetch]
//        //private void Fetch(int orgadmin_Id, int Nutrition_Factsadmin_Id, [Inject] INutrition_FactsDal dal)
//        //{
//        //    using (LoadListMode)
//        //    {
//        //        List<Dal.Nutrition_FactsDto> list = null;
//        //        if (orgadmin_Id >= 1)
//        //            list = dal.FetchForOrgAdmin(orgadmin_Id);
//        //        else if (Nutrition_Factsadmin_Id >= 1)
//        //            list = dal.FetchForNutrition_FactsAdmin(Nutrition_Factsadmin_Id);
//        //        else
//        //            list = dal.Fetch();

//        //        foreach (var item in list)
//        //            Add(DataPortal.FetchChild<Nutrition_FactsInfo>(item));
//        //    }
//        //}
//    }
//}