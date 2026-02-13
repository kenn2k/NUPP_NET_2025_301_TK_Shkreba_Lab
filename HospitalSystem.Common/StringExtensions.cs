namespace HospitalSystem.Common
{
    public static class StringExtensions
    {
       
        public static string ToHeader(this string str)
        {
            return $"--- {str.ToUpper()} ---";
        }
    }
}