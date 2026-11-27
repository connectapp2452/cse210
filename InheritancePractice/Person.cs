namespace InheritancePractice
{
    public class UserSession
    {
        private string _firstName;
        private string _lastName;

        public string FirstName
        {
            get => _firstName;
            set => _firstName = string.IsNullOrWhiteSpace(value) ? "Unknown" : value.Trim();
        }

        public string LastName
        {
            get => _lastName;
            set => _lastName = string.IsNullOrWhiteSpace(value) ? "Unknown" : value.Trim();
        }

        public string FullName => $"{FirstName}, {LastName}";
    }
}