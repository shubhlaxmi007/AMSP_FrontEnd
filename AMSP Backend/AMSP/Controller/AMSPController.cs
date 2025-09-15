using AMSP.AMSP.Model;
using AMSP.AMSP.Services;
using Microsoft.AspNetCore.Mvc;

namespace AMSP.AMSP.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class AMSPController : ControllerBase
    {
        private readonly IAMSPService aMSPService;
        public AMSPController(IAMSPService aMSPService)
        {
            this.aMSPService = aMSPService;
        }

        [HttpPost("AddAppointment")]
        public async Task<ActionResult<string>> AddAppointment(Appointment Record)
        {
            try
            {
                if (Record == null)
                    return BadRequest();

                var createdAppointment = await aMSPService.Add(Record);
                return Ok(createdAppointment);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    "Error creating new record");
            }
        }

        [HttpPut("UpdateAppointment")]
        public async Task<ActionResult<string>> UpdateApoitement(Appointment Record)
        {
            try
            {
                if (Record == null)
                    return BadRequest();
                var updatePerson = await aMSPService.Update(Record);
                return Ok(updatePerson);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    "Error Updateing new person record");
            }
        }

        [HttpGet("GetAppointment")]
        public async Task<Appointment> GetById(int id)
        {
            return await aMSPService.GetById(id);
        }

        [HttpDelete("GetAppointment")]
        public async Task<string> Delete(int id)
        {
            return await aMSPService.Delete(id);
        }

    [HttpDelete("GetAllApoitement")]
    public async Task<IEnumerable<Appointment>> GetAll()
    {
      return await aMSPService.GetAll();
    }
  }
}
