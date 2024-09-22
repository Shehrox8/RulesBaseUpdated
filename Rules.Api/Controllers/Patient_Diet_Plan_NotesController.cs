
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
    public class Patient_Diet_Plan_NotesController : Controller//Csla.Server.Hosts.HttpPortalController
    {
        //  private Rule_AlertEdit Rule_AlertEdit;

        /* public AccommodationAgreementController(Rule_AlertEdit _Rule_AlertEdit)
         {
             Rule_AlertEdit = _Rule_AlertEdit;
         }
         */
        //Patient_Diet_Plan_NotesList.Factory _Patient_Diet_Plan_NotesList;

        private IDataPortal<Patient_Diet_Plan_NotesEdit> _dataPortaEdit;

        Patient_Diet_Plan_NotesList.Factory _Patient_Diet_Plan_NotesList;

        private IDataPortal<Patient_Diet_Plan_NotesList> _dataPortalList;

        public Patient_Diet_Plan_NotesController( IDataPortal<Patient_Diet_Plan_NotesEdit> dataPortalEdit, IDataPortal<Patient_Diet_Plan_NotesList> dataPortalList, Patient_Diet_Plan_NotesList.Factory Patient_Diet_Plan_NotesList)
        {
            _dataPortaEdit = dataPortalEdit;
            _dataPortalList = dataPortalList;
            _Patient_Diet_Plan_NotesList = Patient_Diet_Plan_NotesList;
        }

        [HttpPost]
        public async Task<IActionResult> Save([FromBody] Patient_Diet_Plan_NotesDto item)
        {
            if (item == null)
            {
                return BadRequest();
            }
            else
            {
                var data = await _dataPortaEdit.CreateAsync();

                AssignValues(item, data);

                var obj = await data.SaveAsync();
                if (obj == null)
                {
                    return NotFound();
                }
                else
                    return Ok(obj);
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetPatient_Diet_Plan_Notes()
        {
            
            var obj = await _dataPortalList.FetchAsync();
            if (obj == null)
            {
                return NotFound();
            }
            return Ok(obj);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetPatient_Diet_Plan_Notes(int Id)
        {
            if (Id == 0)
            {
                return BadRequest();
            }
            var obj = await _dataPortaEdit.FetchAsync(Id);
            if (obj == null)
            {
                return NotFound();
            }
            return Ok(obj);
        }

        [HttpGet("GetByPatientDietPlanId/{patientdietplan_id}")]
        public async Task<IActionResult> GetByPatientDietPlanId(int patientdietplan_id)
        {
            if (patientdietplan_id == 0)
            {
                return BadRequest();
            }
            var obj = await _dataPortalList.FetchAsync(patientdietplan_id, null);
            if (obj == null)
            {
                return NotFound();
            }
            return Ok(obj);
        }

        [HttpGet("GetByPatientDietPlanIdByDate/{patientdietplan_id}/{date}")]
        public async Task<IActionResult> GetByPatientDietPlanIdByDate(int patientdietplan_id, DateTime? date)
        {
            if (patientdietplan_id == 0 && date != null)
            {
                return BadRequest();
            }
            var obj = await _dataPortalList.FetchAsync(patientdietplan_id, date);
            if (obj == null)
            {
                return NotFound();
            }
            return Ok(obj);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> ModifyOrInsert(int id, [FromBody] Patient_Diet_Plan_NotesDto item)
        {
            if (item == null || id <= 0)
            {
                return BadRequest();
            }
            else
            {
                Rule.Library.Patient_Diet_Plan_NotesEdit data;
                try
                {
                    data = await _dataPortaEdit.FetchAsync(id);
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
                    var dataNew = await _dataPortaEdit.CreateAsync();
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
        private static void AssignValues(Patient_Diet_Plan_NotesDto item, Patient_Diet_Plan_NotesEdit data)
        {
            data.Notes = item.Notes;
            data.Patient_Diet_Plan_Id = item.Patient_Diet_Plan_Id;
            data.Date = item.Date;
            data.Created_by = item.Created_by;
            data.Created_dt = item.Created_dt;
            data.Updated_by = item.Updated_by;
            data.Updated_dt = item.Updated_dt;
        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            if (id == 0)
            {
                return BadRequest();
            }
                await  _dataPortaEdit.DeleteAsync(id);

            return Ok(id);
        }
    }
}