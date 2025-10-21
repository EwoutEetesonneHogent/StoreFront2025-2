namespace StoreFront2.Service.Model
{
	public record Customer
	{
		public Customer(string name, DateTime dateOfBirth, string email)
		{
			Name = name;
			DateOfBirth = dateOfBirth;
			Email = email;
		}
		private string _name;
		public string Name
		{
			get => _name; 
			set
			{
				ArgumentNullException.ThrowIfNullOrWhiteSpace(value);
				_name = value;
			}
		}
		public DateTime DateOfBirth { get; }
		public string Email { get; }
	}
}
