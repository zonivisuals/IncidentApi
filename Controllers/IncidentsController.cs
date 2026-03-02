using IncidentAPI_Devops.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace IncidentAPI_Devops.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class IncidentsController : ControllerBase
	{
		private static readonly List<Incident> _incidents = new();
		private static int _nextId = 1;
		private static readonly string[] AllowedSeverities =
			{ "LOW", "MEDIUM", "HIGH", "CRITICAL" };
		private static readonly string[] AllowedStatuses =
			{ "OPEN", "IN_PROGRESS", "RESOLVED" };

		[HttpPost("create-incident")]
		public IActionResult CreateIncident([FromBody] Incident incident)
		{
			if (!AllowedSeverities.Contains(incident.Severity))
				return BadRequest("Invalid severity.");

			incident.Id = _nextId++;
			incident.CreatedAt = DateTime.UtcNow;
			incident.Status = "OPEN";

			_incidents.Add(incident);
			return Ok(incident);
		}

		[HttpGet("get-all")]
		public IActionResult GetAllIncidents()
		{
			return Ok(_incidents);
		}

		[HttpGet("getbyid/{id}")]
		public IActionResult GetIncidentById(int id)
		{
			var incident = _incidents.FirstOrDefault(i => i.Id == id);
			if (incident == null)
				return NotFound();
			return Ok(incident);
		}

		[HttpPut("update-status/{id}")]
		public IActionResult UpdateIncidentStatus(int id, [FromBody] string status)
		{
			var incident = _incidents.FirstOrDefault(i => i.Id == id);
			if (incident == null)
				return NotFound();

			if (!AllowedStatuses.Contains(status))
				return BadRequest("Invalid status.");

			incident.Status = status;
			return Ok(incident);
		}

		[HttpDelete("delete-incident/{id}")]
		public IActionResult DeleteIncident(int id)
		{
			var incident = _incidents.FirstOrDefault(i => i.Id == id);
			if (incident == null)
				return NotFound();

			if (incident.Severity == "CRITICAL" && incident.Status == "OPEN")
				return BadRequest("A CRITICAL incident that is still OPEN cannot be deleted.");

			_incidents.Remove(incident);
			return NoContent();
		}

		[HttpGet("filter-by-status")]
		public IActionResult FilterByStatus([FromQuery] string status)
		{
			var results = _incidents.Where(i => i.Status.Contains(status)).ToList();
			return Ok(results);
		}

		[HttpGet("filter-by-severity")]
		public IActionResult FilterBySeverity([FromQuery] string severity)
		{
			var results = _incidents.Where(i => i.Severity.Contains(severity)).ToList();
			return Ok(results);
		}
	}
}