using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Script.Serialization;
using Excel;

namespace new_project
{
    /// <summary>
    /// Summary description for $codebehindclassname$
    /// </summary>
    public class ClientExcelPreview : IHttpHandler
    {
        public void ProcessRequest(HttpContext context)
        {
            context.Response.ContentType = "application/json";

            Dictionary<string, object> result =
                new Dictionary<string, object>();

            IExcelDataReader reader = null;

            try
            {
                HttpPostedFile file =
                    context.Request.Files["excelFile"];

                if (file == null || file.ContentLength == 0)
                {
                    result["success"] = false;
                    result["message"] = "No Excel file received.";
                }
                else
                {
                    reader = ExcelReaderFactory.CreateOpenXmlReader(
                        file.InputStream
                    );

                    if (!reader.Read())
                    {
                        result["success"] = false;
                        result["message"] = "The worksheet is empty.";
                    }
                    else
                    {
                        int clientTypeIndex = -1;
                        int clientNameIndex = -1;
                        int contactPersonIndex = -1;
                        int contactNumberIndex = -1;

                        // Read column headings
                        for (int i = 0; i < reader.FieldCount; i++)
                        {
                            string heading =
                                Convert.ToString(reader.GetValue(i)).Trim();

                            if (heading.Equals("Client Type",
                                StringComparison.OrdinalIgnoreCase))
                                clientTypeIndex = i;

                            else if (heading.Equals("Client Name",
                                StringComparison.OrdinalIgnoreCase))
                                clientNameIndex = i;

                            else if (heading.Equals("Contact Person",
                                StringComparison.OrdinalIgnoreCase))
                                contactPersonIndex = i;

                            else if (heading.Equals("Contact Number",
                                StringComparison.OrdinalIgnoreCase))
                                contactNumberIndex = i;
                        }

                        if (clientTypeIndex == -1 ||
                            clientNameIndex == -1 ||
                            contactPersonIndex == -1 ||
                            contactNumberIndex == -1)
                        {
                            result["success"] = false;
                            result["message"] =
                                "Invalid Excel headings. Please use: " +
                                "Client Type, Client Name, " +
                                "Contact Person, Contact Number.";
                        }
                        else
                        {
                            List<Dictionary<string, string>> clients =
                                new List<Dictionary<string, string>>();

                            // Read client records
                            while (reader.Read())
                            {
                                string clientType = Convert.ToString(
                                    reader.GetValue(clientTypeIndex));

                                string clientName = Convert.ToString(
                                    reader.GetValue(clientNameIndex));

                                string contactPerson = Convert.ToString(
                                    reader.GetValue(contactPersonIndex));

                                string contactNumber = Convert.ToString(
                                    reader.GetValue(contactNumberIndex));

                                // Skip completely empty rows
                                if (String.IsNullOrEmpty(clientType.Trim()) &&
                                    String.IsNullOrEmpty(clientName.Trim()) &&
                                    String.IsNullOrEmpty(contactPerson.Trim()) &&
                                    String.IsNullOrEmpty(contactNumber.Trim()))
                                {
                                    continue;
                                }

                                Dictionary<string, string> client =
                                    new Dictionary<string, string>();

                                client["ClientType"] = clientType;
                                client["ClientName"] = clientName;
                                client["ContactPerson"] = contactPerson;
                                client["ContactNumber"] = contactNumber;

                                clients.Add(client);
                            }

                            result["success"] = true;
                            result["message"] = "Excel file read successfully.";
                            result["clients"] = clients;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                result["success"] = false;
                result["message"] = ex.Message;
            }
            finally
            {
                if (reader != null)
                {
                    reader.Close();
                }
            }

            JavaScriptSerializer serializer =
                new JavaScriptSerializer();

            context.Response.Write(serializer.Serialize(result));
        }

        public bool IsReusable
        {
            get { return false; }
        }
    }
}
