using System;
using System.Collections.Generic;
using System.Text;

namespace TopSpeed.Application.ApplicationConstants
{
    public class ApplicationConstants
    {

    }

    public static class CommanMessage
    {
        public static string RecordCreated = "Record Created Succesfully!";

        public static string RecordUpdated = "Record Updated Succesfully!";

        public static string RecordDeleted = "Record deleted Succesfully!";
    }

    public static class CustomRole
    {
        public const string MasterAdmin = "MASTERADMIN";
        public const string Admin = "ADMIN";
        public const string Customer = "CUSTOMER";

    }
}
