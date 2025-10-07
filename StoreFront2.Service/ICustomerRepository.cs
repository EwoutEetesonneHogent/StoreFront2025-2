using StoreFront2.Service.DTO.Request;
using StoreFront2.Service.DTO.Response;

namespace StoreFront2.Service
{
	public interface ICustomerRepository
	{
		List<CustomerResponse> GetAll();
		CustomerResponse Get(int id);
		void Delete(int id);
		CustomerResponse Create(CustomerRequest customer);
		void Update(CustomerRequest customer, int id);
	}
}
