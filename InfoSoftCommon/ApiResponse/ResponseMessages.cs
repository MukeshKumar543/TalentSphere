using System.Net;

namespace InfoSoftCommon.ApiResponses
{
    public static class ResponseMessages
    {
        public const string SuccessMessage = "Success";
        public const string FailedMessage = "Failed";
        public const string Exception = "Some went wrong.Try after some time.";
        public const string RecordNotFond = "Record not found ";


        //        Excel Message 

        public const string InvalidExcelMessage = "Please upload a valid Excel file.";
        public const string InvalidFileFormatMessage = "Invalid file format. Please upload an Excel file.";
        public const string WorksheetNotFoundMessage = "The uploaded Excel file does not contain any worksheets.";
        public const string HeaderMismatchMessage = "The uploaded file does not match the expected format. Please upload a valid attendance file.";
        public const string NoRecordsFoundMessage = "No valid attendance records found in the uploaded file.";
        public const string RecordErrorMessage = "There are errors in the records. Please resolve them and try again.";
        public const string UploadSuccessMessage = "Attendance records have been uploaded successfully.";

    }
}
