
using Rule.Library;

//using Rule.Services;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Rule.Dal;
using Csla;

namespace RuleAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PatientDietPlanController : ControllerBase
    {
        private readonly IPatient_Diet_PlanDal _patientdietplanDal;
        private IDataPortal<Patient_Diet_PlanList> _dataPortalList;
        private IDataPortal<Patient_Diet_PlanEdit> _dataPortalEdit;


        public PatientDietPlanController(IPatient_Diet_PlanDal patientdietplanDal, IDataPortal<Patient_Diet_PlanList> dataPortalList, 
            IDataPortal<Patient_Diet_PlanEdit> dataPortalEdit)
        {
            _patientdietplanDal = patientdietplanDal;
            _dataPortalList = dataPortalList;
            _dataPortalEdit = dataPortalEdit;
        }

        [HttpPost("Insert")]
        public async Task<IActionResult> InsertPatientDietPlan([FromBody] Patient_Diet_PlanDto dto)
        {
            if (dto == null)
            {
                return BadRequest("Invalid input data.");
            }

            try
            {
                var result = await _patientdietplanDal.InsertPatientDietPlanAsync(dto);

                if (result == 1)
                {
                    return Ok("Diet plan inserted successfully.");
                }

                return StatusCode(500, "Failed to insert diet plan.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> ModifyOrInsert(int id, [FromBody] Patient_Diet_PlanDto item)
        {
            if (item == null || id <= 0)
            {
                return BadRequest();
            }
            else
            {
                Rule.Library.Patient_Diet_PlanEdit data;
                try
                {
                    data = await _dataPortalEdit.FetchAsync(id);
                }
                catch (Exception ex)
                {
                    // Console.WriteLine(ex.Message);
                    data = null;
                }
                if (data != null)
                {
                    AssignValues(item, data);
                    var obj = await data.SaveAsync();

                    if (obj == null)
                    {
                        return NotFound();
                    }
                    else
                        return Ok(obj);
                }
                else
                {
                    var dataNew = await _dataPortalEdit.CreateAsync();
                    AssignValues(item, dataNew);
                    var obj = await dataNew.SaveAsync();

                    if (obj == null)
                    {
                        return NotFound();
                    }
                    else
                        return Ok(obj);
                }
            }
        }

        private static void AssignValues(Patient_Diet_PlanDto item, Patient_Diet_PlanEdit data)
        {
            data.Patient_id = item.Patient_id;
            data.Provider_id = item.Provider_id;
            data.Diet_Plan_id = item.Diet_Plan_id;
            data.Start_Date = item.Start_Date;
            data.End_Date = item.End_Date;
            data.Updated_by = item.Updated_by;
            data.Updated_dt = item.Updated_dt;
            data.Active = item.Active;
            data.Deleted = item.Deleted;
        }

        [HttpGet("{Id}")]
        public async Task<IActionResult> GetDietPlan(int Id)
        {
            if (Id == 0)
            {
                return BadRequest();
            }
            var obj = await _dataPortalEdit.FetchAsync(Id, 0, false);
            if (obj == null)
            {
                return NotFound();
            }
            return Ok(obj);
        }

        [HttpGet("[action]/{patientid}")]
        public async Task<IActionResult> GetCurrentDietPlanForPatient(int patientId)
        {
            if (patientId == 0)
            {
                return BadRequest();
            }
            var obj = await _dataPortalEdit.FetchAsync(0,patientId, true);
            if (obj == null)
            {
                return NotFound();
            }
            return Ok(obj);
        }

        [HttpGet("[action]/{patientid}")]
        public async Task<IActionResult> GetHistoricDietPlanForPatient(int patientId)
        {
            if (patientId == 0)
            {
                return BadRequest();
            }
            var obj = await _dataPortalList.FetchAsync(patientId, true);
            if (obj == null)
            {
                return NotFound();
            }
             return Ok(obj);
        }
    }
}