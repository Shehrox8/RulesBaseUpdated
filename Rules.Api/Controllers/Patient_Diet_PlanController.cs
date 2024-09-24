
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