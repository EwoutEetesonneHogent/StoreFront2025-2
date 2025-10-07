using StoreFront2.Service.DTO.Request;
using StoreFront2.Service.DTO.Response;

namespace StoreFront2.Service
{
	public class CustomerService
	{
		public ICustomerRepository _customerRepository;

		public CustomerService(ICustomerRepository customerRepository)
		{
			_customerRepository = customerRepository;
		}

		public List<CustomerResponse> GetAll() => _customerRepository.GetAll();
		public CustomerResponse Get(int id) => _customerRepository.Get(id);
		
		public void Delete(int id) => _customerRepository.Delete(id);
		public CustomerResponse Create(CustomerRequest customer) => _customerRepository.Create(customer);
		public void Update(CustomerRequest customer, int id) => _customerRepository.Update(customer, id);
	}
}
