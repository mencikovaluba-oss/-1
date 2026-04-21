using System;
using static Терминал_сотрудника_общего_отдела.MainWindow;

namespace Терминал_сотрудника_общего_отдела
{
    internal class RequestReviewWindow
    {
        private VisitRequest request;
        private Employee currentEmployee;
        private RequestItem.VisitRequest request1;

        public RequestReviewWindow(VisitRequest request, Employee currentEmployee)
        {
            this.request = request;
            this.currentEmployee = currentEmployee;
        }

        public RequestReviewWindow(RequestItem.VisitRequest request1, Employee currentEmployee)
        {
            this.request1 = request1;
            this.currentEmployee = currentEmployee;
        }

        public MainWindow Owner { get; internal set; }

        internal void ShowDialog()
        {
            throw new NotImplementedException();
        }
    }
}