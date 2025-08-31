using System.Collections.Generic;

namespace EmployeeFrontend.DTOs
{
    public class ExcelUploadResultDto<T>
    {
        public List<T> SuccessfulImports { get; set; } = new List<T>();
        public List<string> FailedImports { get; set; } = new List<string>();
    }
}
