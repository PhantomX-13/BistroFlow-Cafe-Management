using System.Windows.Forms;

namespace BistroFlow
{
    public abstract class User
    {
        public int UserId { get; set; }
        public string Name { get; set; }
        public abstract Form OpenDashboard();
    }

    public class Manager : User
    {
        public override Form OpenDashboard() { return new ManagerForm(); }
    }

    public class Employee : User
    {
        public override Form OpenDashboard() { return new EmployeeForm(UserId); }
    }
}