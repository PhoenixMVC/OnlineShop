using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace Phoenix.Common.Utilities
{
    public static class TempDataExtensions
    {
        public static void SetMessage(this ITempDataDictionary tempData, string message, string style = "alert alert-info")
        {
            tempData["Message"] = message;
            tempData["Style"] = style;
        }

        public static void SetSuccess(this ITempDataDictionary tempData, string message)
        {
            tempData.SetMessage(message, "alert alert-success");
        }

        public static void SetError(this ITempDataDictionary tempData, string message)
        {
            tempData.SetMessage(message, "alert alert-danger");
        }

        public static void SetWarning(this ITempDataDictionary tempData, string message)
        {
            tempData.SetMessage(message, "alert alert-warning");
        }
    }
}
