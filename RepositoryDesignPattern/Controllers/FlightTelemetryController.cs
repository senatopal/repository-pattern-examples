using Microsoft.AspNetCore.Mvc;
using RepositoryDesignPattern.Models;
using RepositoryDesignPattern.Repositories;

namespace RepositoryDesignPattern.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FlightTelemetryController : ControllerBase
    {
        private readonly IFlightTelemetryRepository _repository;

        public FlightTelemetryController(IFlightTelemetryRepository repository)
        {
            _repository = repository;
        }

    
        [HttpGet]
        public IActionResult GetAll()
        {
            var flights = _repository.GetAllFlights();
            return Ok(flights); 
        }

      
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var flight = _repository.GetFlightById(id);

            if (flight == null)
            {
                return NotFound($" There is no {id} in flights"); 
            }

            return Ok(flight);
        }
        [HttpGet("/")]
        public IActionResult RadarPing()
        {
            return Ok("The system is availabe");
        }

        [HttpPost]
        public IActionResult CreateFlight([FromBody] FlightTelemetry newFlight)
        {
            _repository.AddFlight(newFlight); 
            _repository.Save();              

            return Ok("Added new flight to the database succesfully");
        }
    }
}