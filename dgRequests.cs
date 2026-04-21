using System.Collections.Generic;
using static Терминал_сотрудника_общего_отдела.MainWindow;

namespace Терминал_сотрудника_общего_отдела
{
    internal class dgRequests
    {
        public static List<RequestItem> ItemsSource { get; internal set; }
        public static RequestItem SelectedItem { get; internal set; }
    }
}