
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

        public PatientDietPlanController(IPatient_Diet_PlanDal patientdietplanDal)
        {
            _patientdietplanDal = patientdietplanDal;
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
    }
}