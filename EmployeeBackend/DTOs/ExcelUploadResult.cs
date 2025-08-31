using System.Collections.Generic;

namespace EmployeeBackend.DTOs
{
    public class ExcelUploadResult<T>
    {
        public List<T> SuccessfulImports { get; set; } = new List<T>();
        public List<string> FailedImports { get; set; } = new List<string>(); // Store error messages or row data
    }
}
