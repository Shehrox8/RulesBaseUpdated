
using Security.Library;

//using Community.Services;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Security.Dal;
using Csla;
using Security.Library;
using Security.Library;

namespace Security.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TableRightsController : Controller//Csla.Server.Hosts.HttpPortalController
    {
        //  private EndUserMasjidsEdit userEdit;

        /* public EndUserMasjidsController(EndUserMasjidsEdit _EndUserMasjidsEdit)
         {
             EndUserMasjidsEdit = _EndUserMasjidsEdit;
         }
         */
        //Define New Post for Favorite Masjids for end User reference : 
        //public List<CommunityEventDto> FetchForEndUserMasjids(int userIdFilter)

        private readonly TableRightsEdit.Factory _tablerightsEdit;
        private readonly TableRightsList.Factory _tablerightsList;

        private IDataPortal<TableRightsEdit> _dataPortalEdit;
        private IDataPortal<TableRightsList> _dataPortalList;

        public TableRightsController(IDataPortal<TableRightsEdit> dataPortalEdit, IDataPortal<TableRightsList> dataPortalList,
                                                 TableRightsEdit.Factory tablerightsEdit, TableRightsList.Factory tablerightsList)
        {
            _dataPortalEdit = dataPortalEdit;
            _dataPortalList = dataPortalList;
            _tablerightsEdit = tablerightsEdit;
            _tablerightsList = tablerightsList;
        }
        [HttpPost]
        public async Task<IActionResult> Save([FromBody] TableRightsDto item)
        {
            if (item == null)
            {
                return BadRequest();
            }
            else
            {
                var data = await _dataPortalEdit.CreateAsync();
                //var data = await Csla.DataPortal.CreateAsync<Security.Library.TableRightsEdit>();
                //data.EndUserMasjids_no = item.EndUserMasjids_no;
                // data.note_no = item.note_no;
                AssignValues(item, data);
                var obj = await data.SaveAsync();

                if (obj == null)
                {
                    return NotFound();
                }
                else
                {
                    //IHttpActionResult method1()
                    {
                        // var result = ApiHelpers.HttpGet("http://thing.com/test");
                        // return Ok(result);
                    }

                    return Ok(obj);
                }

            }
        }

        [HttpPut("{Rolename}/{Tablename}")]
        public async Task<IActionResult> ModifyOrInsert(string Rolename, string Tablename, [FromBody] TableRightsDto item)
        {
            if (item == null || Rolename == null && Tablename == null)
            {
                return BadRequest();
            }
            else
            {
                Security.Library.TableRightsEdit data;
                try
                {
                    data = await _dataPortalEdit.FetchAsync(Rolename, Tablename);
                    // data = await Csla.DataPortal.FetchAsync<Security.Library.TableRightsEdit>(Rolename, Tablename);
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
                    //var dataNew = await Csla.DataPortal.CreateAsync<Security.Library.TableRightsEdit>();
                    //data.EndUserMasjids_no = item.EndUserMasjids_no;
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
        /*  [HttpPost]
          public async Task<IActionResult> Save([FromBody] EndUserMasjidsDto item)
          {
              if (item == null)
              {
                  return BadRequest();
              }
              if (item.UserId > 0)
              {
                  var data = await Csla.DataPortal.FetchAsync<Security.Library.EndUserMasjidsEdit>(item.UserId);

                  //  data.Id = item.Id;
                  //  data.Photo = item.Photo;
                  data.UserId = item.UserId;
                  data.MasjidId = item.MasjidId;
                  data.JoinDate = item.JoinDate;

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

                  var data = await Csla.DataPortal.CreateAsync<Security.Library.EndUserMasjidsEdit>();
                  // data.Id = item.Id;
                  // data.Photo = item.Photo;
                  data.UserId = item.UserId;
                  data.MasjidId = item.MasjidId;
                  data.JoinDate = item.JoinDate;

                  var obj = await data.SaveAsync();

                  if (obj == null)
                  {
                      return NotFound();
                  }
                  else
                      return Ok(obj);
              }
          }*/
        private static void AssignValues(TableRightsDto item, TableRightsEdit data)
        {
            //data.Id = item.Id;
            data.RoleName = item.Role_Name;
            data.TableName = item.Table_name;
            data.CanView = item.CanView;
            data.CanAdd = item.CanAdd;
            data.CanEdit = item.CanEdit;
            data.CanDelete = item.CanDelete;


        }
        [HttpGet("{Rolename}")]
        public async Task<IActionResult> GetTableRights(string Rolename)
        {
            if (Rolename == null)
            {
                return BadRequest();
            }
            //  var obj=await Csla.DataPortal.FetchAsync<Security.Library.Admin.EndUserMasjidsEdit>(Id);
            var obj = await _dataPortalList.FetchAsync(null, Rolename);
            // var obj = await Csla.DataPortal.FetchAsync<Security.Library.TableRightsList>(Rolename);
            //  var obj = objlist.Where(r => r.UserId == Id).ToList();

            if (obj == null)
            {
                return NotFound();
            }
            return Ok(obj);
        }

        [HttpGet("{Rolename}/{Tablename}")]
        public async Task<IActionResult> GetTableRights(string Rolename, string Tablename)
        {
            if (Rolename == null || Tablename == null)
            {
                return BadRequest();
            }
            //  var obj=await Csla.DataPortal.FetchAsync<Security.Library.Admin.EndUserMasjidsEdit>(Id);
            var obj = await _dataPortalEdit.FetchAsync(Rolename, Tablename);
            //var obj = await Csla.DataPortal.FetchAsync<Security.Library.TableRightsEdit>(Rolename, Tablename);
            //  var obj = objlist.Where(r => r.UserId == Id).ToList();

            if (obj == null)
            {
                return NotFound();
            }
            return Ok(obj);
        }


        [HttpGet]//Useless
        public IActionResult GetTableRights()
        {
            TableRightsList _TableRights = _tablerightsList.GetTableRightsList();
            //TableRightsList _TableRights = TableRightsList.GetTableRightsList();

            return Ok(_TableRights);

        }


        /*  [HttpDelete("{id}")]
          public async Task<IActionResult> Delete(int id)
          {
              if (id == 0)
              {
                  return BadRequest();
              }

             // itemSelectedForDeletion = -1;


              POJO model = await Security.Library.Admin.EndUserMasjidsEdit.DeleteEndUserMasjidsAsync(id);

              if (model == null)
              {
                  return NotFound();
              }


              return Ok(id);
          }
        */
        [HttpDelete("{Rolename}")]
        public async Task<IActionResult> Delete(string Rolename)
        {
            if (Rolename == null)
            {
                return BadRequest();
            }

            // itemSelectedForDeletion = -1;
            var model = await _tablerightsEdit.DeleteTableRightsAsync(Rolename);
            //var model = await Security.Library.TableRightsEdit.DeleteTableRightsAsync(Rolename);
            if (model == null)
            {
                return NotFound();
            }


            return Ok(Rolename);
        }

    }
}