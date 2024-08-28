
using MuslimCommunity.Library;

//using Community.Services;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MuslimCommunity.Dal.Acadamic;
using Csla;
using MuslimCommunity.Library.Security;
using MuslimCommunity.Library.Acadamic;

namespace MuslimCommunityAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class Score_Term_Course_CatController : Controller//Csla.Server.Hosts.HttpPortalController
    {
        private readonly Score_Term_Course_CatEdit.Factory _scoreTermCourseCatEdit;
        private readonly Score_Term_Course_CatList.Factory _scoreTermCourseCatList;

        private IDataPortal<Score_Term_Course_CatEdit> _dataPortalEdit;
        //private IDataPortal<Score_Term_Course_CatList> _dataPortalList;

        public Score_Term_Course_CatController(IDataPortal<Score_Term_Course_CatEdit> dataPortalEdit, /*IDataPortal<Score_Term_Course_CatList> dataPortalList*/
                                                 Score_Term_Course_CatEdit.Factory scoreTermCourseCatEdit, Score_Term_Course_CatList.Factory scoreTermCourseCatList )
        { 
            _dataPortalEdit = dataPortalEdit;
           // _dataPortalList = dataPortalList;
            _scoreTermCourseCatEdit = scoreTermCourseCatEdit;
            _scoreTermCourseCatList = scoreTermCourseCatList;
        }   
        

        [HttpPost]
        public async Task<IActionResult> Save([FromBody] Score_Term_Course_CatDto item)
        {
            if (item == null)
            {
                return BadRequest();
            }
            else
            {
                var data = await _dataPortalEdit.CreateAsync();
              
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

        [HttpPut("{id}")]
        public async Task<IActionResult> ModifyOrInsert(int id, [FromBody] Score_Term_Course_CatDto item)
        {
            if (item == null || id <= 0)
            {
                return BadRequest();
            }
            else
            {
                MuslimCommunity.Library.Acadamic.Score_Term_Course_CatEdit data;
                try
                {
                    data = await _dataPortalEdit.FetchAsync(id);
                 }
                catch (Exception ex)
                {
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
        private static void AssignValues(Score_Term_Course_CatDto item, Score_Term_Course_CatEdit data)
        {
            data.Term_Id = item.Term_Id;
            data.Course_Id = item.Course_Id;
            data.Section_Id = item.Section_Id;
            data.Category_Id = item.Category_Id;
            data.weightage = item.weightage;
            data.Remarks_Id = item.Remarks_Id;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetScoreTermCourseCat(int Id)
        {
            if (Id == 0)
            {
                return BadRequest();
            }
            var obj = await _dataPortalEdit.FetchAsync(Id);
             if (obj == null)
            {
                return NotFound();
            }
            return Ok(obj);
        }


        [HttpGet]
        public IActionResult GetScoreTermCourseCat()
        {
            Score_Term_Course_CatList _ScoreCategory = _scoreTermCourseCatList.GetScore_Term_Course_CatList();

            return Ok(_ScoreCategory);

        }

        [HttpDelete("{termid}")]
        public async Task<IActionResult> Delete(int id)
        {
            if (id == 0)
            {
                return BadRequest();
            }
            var model = await
                _scoreTermCourseCatEdit.DeleteScore_Term_Course_CatAsync(id);

            if (model == null)
            {
                return NotFound();
            }
            return Ok(id);
        }
    }
}