using StoreFront2.DTO.Response;
using System.ComponentModel.DataAnnotations;

namespace StoreFront2.DTO.Request
{
	public class CustomerRequest
	{
		public CustomerRequest(string name, DateTime dateOfBirth, string email)
		{
			Name = name;
			DateOfBirth = dateOfBirth;
			Email = email;
		}

		[MaxLength(100)]
		public string Name { get; }
		public DateTime DateOfBirth { get; }
		[EmailAddress]
		public string Email { get; }

		internal CustomerResponse Map()
		{
			return new CustomerResponse(Name, 1, Email);
		}
	}
}
