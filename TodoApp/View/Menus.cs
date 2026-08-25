using System.Text;

namespace TodoApp.View
{
    public class Menus
    {
        public static string GetMenu(string[] menuLines, string menuHeader, string menuFooter)
        {
            int serialNumber = 0;
            var menu = new StringBuilder();

            menu.AppendLine(menuHeader);
            menu.AppendLine();

            foreach (var menuOption in menuLines)
            {
                menu.AppendLine($"{++serialNumber}. {menuOption}");
            }

            menu.AppendLine();
            menu.Append(menuFooter);

            return menu.ToString();
        }
    }
}
