using StoreFront2.Service.DTO.Request;

namespace StoreFront2.Service.DTO.Response
{
	public class CustomerResponse
	{
		public CustomerResponse(CustomerRequest request) : this(request.Name, (int)(DateTime.Now - request.DateOfBirth).TotalDays / 365, request.Email) { }

		public CustomerResponse(string name, int age, string email)
		{
			Name = name;
			Age = age;
			Email = email;
		}

		public int Id { get; set; }
		public string Name { get; }
		public int Age { get; }
		public string Email { get; }
	}
}
