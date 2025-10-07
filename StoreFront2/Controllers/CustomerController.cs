using Microsoft.AspNetCore.Mvc;
using StoreFront2.Service;
using StoreFront2.Service.DTO.Request;
using StoreFront2.Service.DTO.Response;


// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace StoreFront2.API.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class CustomerController : ControllerBase
	{
		private readonly CustomerService _customerService;
		public CustomerController(CustomerService service)
		{
			_customerService = service;
		}
		// GET: api/<CustomerController>
		[HttpGet]
		public ActionResult<IEnumerable<CustomerResponse>> Get()
		{
			return _customerService.GetAll();
		}

		// GET api/<CustomerController>/5
		[HttpGet("{id}")]
		public ActionResult<CustomerResponse> Get(int id)
		{
			return _customerService.Get(id);
		}

		// POST api/<CustomerController>
		[HttpPost]
		[ProducesResponseType(StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status201Created)]

		public ActionResult<CustomerResponse> Post([FromBody] CustomerRequest value)
		{
			CustomerResponse response = _customerService.Create(value);
			return Ok(response);
		}

		// PUT api/<CustomerController>/5
		[HttpPut("{id}")]
		public ActionResult Put(int id, [FromBody] CustomerRequest value)
		{
			_customerService.Update(value, id);
			return Created();
		}

		// DELETE api/<CustomerController>/5
		[HttpDelete("{id}")]
		public ActionResult Delete(int id)
		{
			_customerService.Delete(id);
			return NoContent();
		}
	}
}
