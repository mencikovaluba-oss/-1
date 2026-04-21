namespace Терминал_сотрудника_общего_отдела
{
    internal class RequestType
    {
        public static object Групповое { get; internal set; }
        public static object Личное { get; internal set; }
        public static RequestType Деловое { get; internal set; }
        public static RequestType Экскурсия { get; internal set; }
    }
}