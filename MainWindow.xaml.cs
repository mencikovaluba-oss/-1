using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Терминал_сотрудника_общего_отдела
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private Employee _currentEmployee;
        private Employee emp;
        private readonly List<VisitRequest> allRequests;

        public MainWindow()
        {
            InitializeComponent();
            Employee employee = null;
            _currentEmployee = employee;
            txtEmployeeInfo.Text = $"Сотрудник: {_currentEmployee}";
            allRequests = new List<VisitRequest>();


            LoadDepartments();
            RefreshRequestsList();
        }

        

        private void CreateTestData()
        {
            var requests = new List<VisitRequest>();

            var r1 = new VisitRequest();
            r1.Id = 1;
            r1.RequestDate = DateTime.Now.AddDays(-2);
            r1.Type = RequestType.Групповое;
            r1.Department = "IT-отдел";
            r1.Status = RequestStatus.Новая;
            r1.Organization = "ООО ТехноСервис";
            r1.Purpose = "Обслуживание серверов";
            r1.ContactPerson = "Иванов Иван";
            r1.ContactPhone = "+7(999)123-45-67";
            r1.SetAttachedFiles(new List<string> { "file1.pdf", "file2.pdf" });
            var v1 = new Visitor();
            v1.Id = 1;
            v1.LastName = "Иванов";
            v1.FirstName = "Иван";
            v1.MiddleName = "Иванович";
            v1.PassportSeries = "4510";
            v1.PassportNumber = "123456";
            r1.SetVisitors(v1);

            var v2 = new Visitor();
            v2.Id = 2;
            v2.LastName = "Петров";
            v2.FirstName = "Петр";
            v2.MiddleName = "Петрович";
            v2.PassportSeries = "4510";
            v2.PassportNumber = "234567";
            r1.SetVisitors(v2);
            r1.GetAttachedFiles();
            r1.GetAttachedFiles();
            requests.Add(r1);

            var r2 = new VisitRequest();
            r2.Id = 2;
            r2.RequestDate = DateTime.Now.AddDays(-1);
            r2.Type = RequestType.Личное;
            r2.Department = "Бухгалтерия";
            r2.Status = RequestStatus.Новая;
            r2.Organization = "ИП Сидоров";
            r2.Purpose = "Сверка отчетности";
            r2.ContactPerson = "Сидорова Анна";
            r2.ContactPhone = "+7(999)345-67-89";
            r2.SetVisitors(new List<Visitor>());
            r2.SetAttachedFiles(new List<string> { "file1.pdf" });
            requests.Add(r2);

            var v3 = new Visitor();
            v3.Id = 3;
            v3.LastName = "Сидорова";
            v3.FirstName = "Анна";
            v3.MiddleName = "Ивановна";
            v3.PassportSeries = "4511";
            v3.PassportNumber = "345678";
            r2.SetVisitors(v3);
            List<Visitor> visitors1 = new List<Visitor>();
            requests.Add(r2);
            Database.SaveRequests(requests);

            var allVisitors = new List<Visitor>();
            allVisitors.Add(v1);
            allVisitors.Add(v2);
            allVisitors.Add(v3);
            Database.SaveVisitors(allVisitors);
        }


        private void LoadDepartments()
        {
            CbDepartmentFilter.Items();
            CbDepartmentFilter.Items("Все");
            List<string> uniqueDepartments = new List<string>();

            foreach (var request in allRequests)
            {
                string dept = request.Department;
                if (!string.IsNullOrEmpty(dept) && !uniqueDepartments.Contains(dept))
                {
                    uniqueDepartments.Add(dept);
                }
            }

            foreach (string dept in uniqueDepartments)
            {
                CbDepartmentFilter.Items(dept);
            }

            CbDepartmentFilter.SelectedIndex = 0;
        }

        private void RefreshRequestsList()
        {
            var result = new List<RequestItem>();

            string typeFilter = "Все";
            if (cbTypeFilter.SelectedItem is ComboBoxItem typeItem)
            {
                typeFilter = typeItem.Content.ToString();
            }

            string statusFilter = "Все";
            if (cbStatusFilter.SelectedItem is ComboBoxItem statusItem)
            {
                statusFilter = statusItem.Content.ToString();
            }

            string deptFilter = "Все";
            if (CbDepartmentFilter.SelectedItem != null)
            {
                deptFilter = CbDepartmentFilter.SelectedItem.ToString();
            }

            for (int i = 0; i < allRequests.Count; i++)
            {
                var r = allRequests[i];

                if (typeFilter != "Все" && typeFilter != r.Type.ToString())
                    continue;

                if (deptFilter != "Все" && deptFilter != r.Department)
                    continue;

                if (statusFilter != "Все" && statusFilter != r.Status.ToString())
                    continue;

                var item = new RequestItem();
                item.Id = r.Id;
                item.RequestDate = r.RequestDate.ToString("dd.MM.yyyy");
                item.Type = r.Type.ToString();
                item.Department = r.Department;
                item.Organization = r.Organization;
                item.VisitorsCount = r.GetVisitors().ToString();
                item.Status = r.Status.ToString();
                item.StatusColor = GetStatusColor(r.Status);


                result.Add(item);
            }

           
        }

        private string GetStatusColor(object status)
        {
            throw new NotImplementedException();
        }

        private string GetStatusColor(RequestStatus status)
        {
            if (status == RequestStatus.Новая) return "Orange";
            if (status == RequestStatus.НаРассмотрении) return "Blue";
            if (status == RequestStatus.Одобрена) return "Green";
            if (status == RequestStatus.Отклонена) return "Red";
            return "Black";
        }

        private void ApplyFilter_Click(object sender, RoutedEventArgs e)
        {
            RefreshRequestsList();
        }

        private void Request_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgRequests.SelectedItem is RequestItem selected && selected.GetRequest() != null)
            {
                var reviewWindow = new RequestReviewWindow(selected.GetRequest(), _currentEmployee);
                reviewWindow.Owner = this;
                reviewWindow.ShowDialog();

                RefreshRequestsList();
            }
        }

        private class Database
        {


            internal static void SaveRequests(List<VisitRequest> requests)
            {
                System.Diagnostics.Debug.WriteLine("Метод Items() вызван");
            }

            internal static void SaveVisitors(List<Visitor> allVisitors)
            {
                System.Diagnostics.Debug.WriteLine("Метод Items() вызван");
            }
        }

        private class VisitRequest
        {
            internal object Type;

            public int Id { get; internal set; }
            public DateTime RequestDate { get; internal set; }
            public string Department { get; internal set; }
            public object Status { get; internal set; }
            public string Organization { get; internal set; }
            public string Purpose { get; internal set; }
            public string ContactPerson { get; internal set; }
            public string ContactPhone { get; internal set; }

            internal object GetAttachedFiles()
            {
                throw new NotImplementedException();
            }

            internal object GetVisitors()
            {
                throw new NotImplementedException();
            }

            internal void SetAttachedFiles(List<string> list)
            {
                System.Diagnostics.Debug.WriteLine("Метод Items() вызван");
            }

            internal object SetAttachedFiles()
            {
                throw new NotImplementedException();
            }

            internal void SetVisitors(Visitor v1)
            {
                System.Diagnostics.Debug.WriteLine("Метод Items() вызван");
            }

            internal void SetVisitors(List<Visitor> visitors)
            {
                System.Diagnostics.Debug.WriteLine("Метод Items() вызван");
            }
        }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            if (txtCode.Password == "EMP001")
            {
                Employee emp = new Employee { FullName = "Иванов Иван", Department = "Общий отдел" };

                MainWindow main = new Window1(emp);
                main.Show();
                this.Close();
            }
            else
            {
                MessageBox.Show("Неверный код");
            }
            LoginWindow loginWindow = new LoginWindow();
            loginWindow.Show();
            this.Close();
            var selectedItem = dgRequests.SelectedItem as RequestItem;
            if (selectedItem != null)
            {
                EditWindow editWindow = new Window1(selectedItem.Request);
                if (editWindow.ShowDialog() == true)
                {

                    LoadRequests();
                    RefreshRequestsList();
                }
            }
        }

        private void LoadRequests()
        {
            throw new NotImplementedException();
        }

        public class RequestItem
        {
            public int Id { get; set; }
            public string RequestDate { get; set; }
            public string Type { get; set; }
            public string Department { get; set; }
            public string Organization { get; set; }
            public string VisitorsCount { get; set; }
            public string Status { get; set; }
            public string StatusColor { get; set; }
            public object Request { get; internal set; }

            private VisitRequest request;



            internal class VisitRequest
            {
            }

            internal Терминал_сотрудника_общего_отдела.VisitRequest GetRequest()
            {
                throw new NotImplementedException();
            }


            private void Close()
            {
                throw new NotImplementedException();
            }

        }

        public static implicit operator MainWindow(Window1 v)
        {
            throw new NotImplementedException();
        }
    }
}
    

    

