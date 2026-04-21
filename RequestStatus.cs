namespace Терминал_сотрудника_общего_отдела
{
    internal class RequestStatus
    {
        internal static object Одобрена;
        internal static object Отклонена;

        public static object Новая { get; internal set; }
        public static object НаРассмотрении { get; internal set; }
    }
}