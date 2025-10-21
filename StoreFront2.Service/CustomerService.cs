using StoreFront2.API.Contracts.Request;
using StoreFront2.API.Contracts.Response;
using StoreFront2.Data;


namespace StoreFront2.Service
{
	public class CustomerService
	{
		private readonly PostgresContext _context;
		public CustomerService(PostgresContext context)
		{
			_context = context;
		}

		public List<CustomerResponse> GetAll()
		{
			return _context.Customers.Select(c => new CustomerResponse(c.Firstname, CalculateAgeFromBirthDate(c.Dateofbirth), c.Email)).ToList();
		}

		public CustomerResponse Get(int id)
		{
			Data.Entities.Customer customer = _context.Customers.First(c => c.Id == id);
			return new CustomerResponse(customer.Firstname, CalculateAgeFromBirthDate(customer.Dateofbirth), customer.Email);
		}

		public void Delete(int id)
		{
			Data.Entities.Customer? customerToDelete = _context.Customers.FirstOrDefault(c => c.Id == id);
			if (customerToDelete is not null)
			{
				_context.Customers.Remove(customerToDelete);
				_context.SaveChanges();
			}
		}

		public CustomerResponse Create(CustomerRequest request)
		{
			_context.Customers.Add(new Data.Entities.Customer() { Firstname = request.Name, Email = request.Email, Dateofbirth = request.DateOfBirth });
			_context.SaveChanges();
			return new(request);
		}

		public void Update(CustomerRequest customer, int id)
		{
			Data.Entities.Customer? customerToUpdate = _context.Customers.FirstOrDefault(c => c.Id == id);
			if (customerToUpdate != null)
			{
				customerToUpdate.Email = customer.Email;
				customerToUpdate.Dateofbirth = customer.DateOfBirth;
				customerToUpdate.Firstname = customer.Name;
				_context.SaveChanges();
			}
		}

		private static int CalculateAgeFromBirthDate(DateTime birthdate)
		{
			return (DateTime.Now - birthdate).Days / 365;
		}
	}
}
