using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;

namespace BudgetTracker.Models.ErrorModels
{
    public class ResponseErrorModel
    {
        private string _message = "";
        private string[] _errors = new string[0];
        private string _path = "";
        public string Title { get; set; }
        public int StatusCode { get; set; }
        public string Path { get { return _path; } set { _path = value; } }
        public string Message { get { return _message; } set { _message = value; } }
        public string[] Errors { get { return _errors; } set { _errors = value; } }
    }
}
