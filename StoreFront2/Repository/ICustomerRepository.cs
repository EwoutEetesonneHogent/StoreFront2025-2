using StoreFront2.DTO.Request;
using StoreFront2.DTO.Response;

namespace StoreFront2.Repository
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
