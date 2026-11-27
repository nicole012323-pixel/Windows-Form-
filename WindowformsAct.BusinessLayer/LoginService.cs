namespace WindowformsAct.BusinessLayer
{
    public class LoginService
    {
        // Returns an error message, or "" when the login is accepted
        public string Validate(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                return "Please enter your username and password.";
            }

            return "";
        }
    }
}
