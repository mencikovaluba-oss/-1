using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Терминал_сотрудника_общего_отдела
{
    class CbDepartmentFilter
    {
        public static int SelectedIndex { get; internal set; }
        public static object SelectedItem { get; internal set; }
        internal static void Items(string v)
        {
            System.Diagnostics.Debug.WriteLine("Метод Items() вызван");
        }

        internal static void Items()
        {
            System.Diagnostics.Debug.WriteLine("Метод Items() вызван");
        }
    }
}
