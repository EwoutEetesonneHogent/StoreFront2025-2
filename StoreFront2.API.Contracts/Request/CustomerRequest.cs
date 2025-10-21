using StoreFront2.API.Contracts.Response;
using System.ComponentModel.DataAnnotations;

namespace StoreFront2.API.Contracts.Request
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

		public CustomerResponse Map()
		{
			return new CustomerResponse(Name, 1, Email);
		}
	}
}
