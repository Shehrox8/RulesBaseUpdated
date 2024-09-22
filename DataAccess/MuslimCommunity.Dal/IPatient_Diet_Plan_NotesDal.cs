using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Rule.Dal
{
    public interface IPatient_Diet_Plan_NotesDal
    {
        List<Patient_Diet_Plan_NotesDto> Fetch();
        Patient_Diet_Plan_NotesDto Fetch(int id);

        List<Patient_Diet_Plan_NotesDto> FetchForPatientDietPlanId(int patient_diet_plan_id);

        bool Exists(int id);

        void Insert(Patient_Diet_Plan_NotesDto item);
        void Update(Patient_Diet_Plan_NotesDto item);
        void Delete(int id);
    }
}