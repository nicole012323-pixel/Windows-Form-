using WindowformsAct.UILayer;

namespace WindowformsAct
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            using (LoginForm login = new LoginForm())
            {
                if (login.ShowDialog() != DialogResult.OK) return;
            }

            Application.Run(new MainForm());
        }
    }
}
