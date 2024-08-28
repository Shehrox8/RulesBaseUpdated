
using Security.Library;

//using Community.Services;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Security.Dal.Admin;
using Csla;
using Security.Library;

using Security.Library.Admin;

namespace Security.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CodeBookController : Controller//Csla.Server.Hosts.HttpPortalController
    {
        //  private CodeBookEdit CodeBookEdit;

        /* public CodeBookController(CodeBookEdit _CodeBookEdit)
         {
             CodeBookEdit = _CodeBookEdit;
         }
         */

        private readonly CodeBookEdit.Factory _codebookEdit;
        private readonly CodeBookList.Factory _codebookList;

        private IDataPortal<CodeBookEdit> _dataPortalEdit;
        private IDataPortal<CodeBookList> _dataPortalList;

        public CodeBookController(IDataPortal<CodeBookEdit> dataPortalEdit, IDataPortal<CodeBookList> dataPortalList,
                                                 CodeBookEdit.Factory codebookEdit, CodeBookList.Factory codebookList)
        {
            _dataPortalEdit = dataPortalEdit;
            _dataPortalList = dataPortalList;
            _codebookEdit = codebookEdit;
            _codebookList = codebookList;
        }

        [HttpPost]
        public async Task<IActionResult> Save([FromBody] CodeBookDto item)
        {
            if (item == null)
            {
                return BadRequest();
            }
            else
            {
                var data = await _dataPortalEdit.FetchAsync();
                //var data = await Csla.DataPortal.FetchAsync<Security.Library.CodeBookEdit>();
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
        public async Task<IActionResult> ModifyOrInsert(int id, [FromBody] CodeBookDto item)
        {

            if (item == null || id <= 0)
            {
                return BadRequest();
            }
            else
            {
                CodeBookEdit data;
                try
                {
                    data = await _dataPortalEdit.FetchAsync(id);
                    // data = await Csla.DataPortal.FetchAsync<Security.Library.CodeBookEdit>(id);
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
                    //var dataNew = await Csla.DataPortal.CreateAsync<Security.Library.CodeBookEdit>();
                    //data.CodeBook_no = item.CodeBook_no;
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

        [HttpGet("{id}")]

        public async Task<IActionResult> GetCodeBook(int Id)
        {
            if (Id == 0)
            {
                return BadRequest();
            }
            var obj = await _dataPortalEdit.FetchAsync(Id);
            //var obj = await Csla.DataPortal.FetchAsync<Security.Library.CodeBookEdit>(Id);
            if (obj == null)
            {
                return NotFound();
            }
            return Ok(obj);
        }

        private void AssignValues(CodeBookDto item, CodeBookEdit data)
        {
            data.Code_Name = item.Code_Name;
            data.Code_Value = item.Code_Value;
            data.Display_Value = item.Display_Value;
            //ata.Id = item.Id;
            data.Table_Name = item.Table_Name;
        }

        [HttpGet("{Table_Name}/{Code_Name}")]

        public async Task <IActionResult> GetCodeBook(string Table_Name, string Code_Name)
        {
            CodeBookList _CodeBooks = await _codebookList.GetCodeBookListAsync(Table_Name, Code_Name);
            //CodeBookList _CodeBooks = CodeBookList.GetCodeBookList(Table_Name, Code_Name);

            return Ok(_CodeBooks);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            if (id == 0)
            {
                return BadRequest();
            }

            // itemSelectedForDeletion = -1;


            var model = await _codebookEdit.DeleteCodeBookAsync(id);
            //var model = await Security.Library.CodeBookEdit.DeleteCodeBookAsync(id);

            if (model == null)
            {
                return NotFound();
            }


            return Ok(id);
        }

    }
}