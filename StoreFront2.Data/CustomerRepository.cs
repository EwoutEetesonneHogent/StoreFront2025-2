using StoreFront2.Service;
using StoreFront2.Service.DTO.Request;
using StoreFront2.Service.DTO.Response;

namespace StoreFront2.Data
{
	public class CustomerRepository : ICustomerRepository
	{
		private readonly Dictionary<int, CustomerResponse> _customers = [];

		public List<CustomerResponse> GetAll()
		{
			return _customers.Values.ToList();
		}

		public CustomerResponse Get(int id)
		{
			return _customers[id];
		}

		public void Delete(int id)
		{
			_customers.Remove(id);
		}

		public CustomerResponse Create(CustomerRequest request)
		{
			CustomerResponse customerToStore = new(request);

			int id = _customers.Keys.Any() ? _customers.Keys.Max() + 1 : 1;
			customerToStore.Id = id;

			_customers.Add(id, customerToStore);

			return _customers[id];
		}

		public void Update(CustomerRequest customer, int id)
		{
			CustomerResponse customerToStore = customer.Map();
			customerToStore.Id = id;

			_customers[id] = customerToStore;
		}
	}
}
