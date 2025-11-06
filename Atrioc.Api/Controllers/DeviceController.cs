using Atrioc.Api.Dtos;
using Atrioc.Api.Requests;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NetTopologySuite.Geometries;

namespace Atrioc.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DeviceController : ControllerBase
    {
        // GET: api/device
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<DeviceSummaryDto>), StatusCodes.Status200OK)]
        public IActionResult GetAllDevices()
        {
            List<DeviceSummaryDto> placeholder = [];
            return Ok(placeholder);
        }

        // GET: api/device/{id}
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(DeviceDetailDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult GetDevice(int id)
        {
            var placeholder = new DeviceDetailDto() { 
                Id = id,
                Latitude = 0,
                Longitude = 0
            };
            return Ok(placeholder);
        }

        // PUT: api/device/bind/{id}
        [HttpPut("bind/{id}")]
        [Authorize]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public IActionResult BindDevice(int id, [FromBody] BindDeviceRequest request)
        {
            return NoContent();
        }

        // PUT: api/device/location/{id}
        [HttpPut("location/{id}")]
        [Authorize]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult UpdateDeviceLocation(int id, [FromBody] UpdateDeviceLocationRequest request)
        {
            return NoContent();
        }

        // POST: api/device/{id}/state
        [HttpPost("{id}/state")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult ReportDeviceState(int id, [FromBody] ReportDeviceStateRequest request)
        {
            // Placeholder
            var placeholderId = 123;
            var placeholderResponse = new ReportDeviceStateResponseDto()
            {
                RecordId = placeholderId
            };

            return CreatedAtAction(nameof(GetAllDeviceRecords), new { id }, placeholderResponse); 
        }

        // GET api/device/{id}/record
        [HttpGet("{id}/record")]
        [ProducesResponseType(typeof(IEnumerable<RecordDetailDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult GetAllDeviceRecords(int id)
        {
            List<RecordDetailDto> placeholder = [];
            return Ok(placeholder);
        }

        // GET api/device/nearest
        [HttpGet("nearest")]
        [ProducesResponseType(typeof(IEnumerable<DeviceSummaryDto>), StatusCodes.Status200OK)]
        public IActionResult GetAllNearestDevices([FromQuery] GetNearestDevicesRequest request)
        {
            var location = new Point(request.Longitude, request.Latitude) { SRID = 4326 };
            var placeholder = new List<DeviceSummaryDto>();
            return Ok(placeholder);
        }

    }
}
