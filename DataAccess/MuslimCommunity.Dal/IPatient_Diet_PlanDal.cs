using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Rule.Dal
{
    public interface IPatient_Diet_PlanDal
    {
        List<Patient_Diet_PlanDto> Fetch();
        Patient_Diet_PlanDto Fetch(int id);
        Patient_Diet_PlanDto FetchForPatientEdit(int patient_id);
       List<Patient_Diet_PlanDto> FetchForPatientHistoricEdit(int patient_id);

        List<Patient_Diet_PlanDto> FetchForPatient(int Patient_id);
        List<Patient_Diet_PlanDto> FetchForProvider(int Provider_id);
        List<Patient_Diet_PlanDto> FetchForDietPlan(int Diet_Plan_id);
        List<Patient_Diet_PlanDto> FetchForPatientDietPlan(int Patient_id, int Diet_Plan_id);

         Task<int> InsertPatientDietPlanAsync(Patient_Diet_PlanDto dto);

        bool Exists(int id);

        void Insert(Patient_Diet_PlanDto item);
        void Update(Patient_Diet_PlanDto item);
        void Delete(int id);
    }
}