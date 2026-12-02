using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Web.Services;


namespace new_project
{
    public class ClientInfo
    {
        public int ClientID { get; set; }
        public string ClientType { get; set; }
        public string ClientName { get; set; }
        public string ContactPerson { get; set; }
        public string ContactNumber { get; set; }
        public string ClientStatus { get; set; }
    }
    //Import excel to the database
    public class ImportResult
    {
        public bool Success { get; set; }
        public string Message { get; set; }
    }
    public partial class ClientManagement : System.Web.UI.Page
    {
        private static  SqlConnection GetDatabase()
        {
            string connectionString = ConfigurationManager.ConnectionStrings["newprojectConnection"].ConnectionString;
            return new SqlConnection(connectionString);
        }
        //insert the client
        [WebMethod]
        public static string SaveClient(string clientType, string clientName)
        {
            using (SqlConnection con = GetDatabase())
            {
                string query = @"INSERT INTO Clients
                (
                    ClientType, ClientName
                )
                VALUES
                (
                    @ClientType, @ClientName
                )";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.Add("@ClientType", SqlDbType.VarChar, 20).Value = clientType;
                    cmd.Parameters.Add("@ClientName", SqlDbType.VarChar, 150).Value = clientName;

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            return "Client saved successfully!";
        }
        //loading and for displaying the client table
        [WebMethod]
        public static List<ClientInfo> GetClients()
        {
            List<ClientInfo> clients = new List<ClientInfo>();

            using (SqlConnection con = GetDatabase())
            {
                string query = @"SELECT ClientID, ClientType, ClientName,
                                 ContactPerson, ContactNum, ClientStatus
                                 FROM Clients
                                 ORDER BY ClientID DESC";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    con.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            ClientInfo client = new ClientInfo();

                            client.ClientID = Convert.ToInt32(reader["ClientID"]);
                            client.ClientType = Convert.ToString(reader["ClientType"]);
                            client.ClientName = Convert.ToString(reader["ClientName"]);
                            client.ContactPerson = Convert.ToString(reader["ContactPerson"]);
                            client.ContactNumber = Convert.ToString(reader["ContactNum"]);
                            client.ClientStatus = Convert.ToString(reader["ClientStatus"]);

                            clients.Add(client);
                        }
                    }
                }
            }
            return clients;
        }

        [WebMethod]
        public static ImportResult ImportClients(List<ClientInfo> clients)
        {
            ImportResult result = new ImportResult();

            if (clients == null || clients.Count == 0)
            {
                result.Success = false;
                result.Message = "No client records to import.";
                return result;
            }

            using (SqlConnection con = GetDatabase())
            {
                con.Open();

                SqlTransaction transaction = con.BeginTransaction();

                try
                {
                    foreach (ClientInfo client in clients)
                    {
                        if (String.IsNullOrEmpty(client.ClientType.Trim()) ||
                            String.IsNullOrEmpty(client.ClientName.Trim()))
                        {
                            throw new Exception(
                                "Client Type and Client Name are required.");
                        }

                        string query = @"INSERT INTO Clients(ClientType, ClientName, ContactPerson, ContactNum)
                                                      VALUES(@ClientType, @ClientName, @ContactPerson, @ContactNum)";

                        using (SqlCommand cmd = new SqlCommand(query, con, transaction))
                        {
                            cmd.Parameters.AddWithValue("@ClientType", client.ClientType.Trim());

                            cmd.Parameters.AddWithValue("@ClientName", client.ClientName.Trim());

                            cmd.Parameters.AddWithValue("@ContactPerson",String.IsNullOrEmpty(client.ContactPerson)? (object)DBNull.Value: client.ContactPerson.Trim());

                            cmd.Parameters.AddWithValue("@ContactNum",String.IsNullOrEmpty(client.ContactNumber)? (object)DBNull.Value: client.ContactNumber.Trim());

                            cmd.ExecuteNonQuery();
                        }
                    }

                    transaction.Commit();

                    result.Success = true;
                    result.Message = clients.Count + " client records imported successfully.";
                }
                catch (Exception ex)
                {
                    transaction.Rollback();

                    result.Success = false;
                    result.Message = "Import failed: " + ex.Message;
                }
            }

            return result;
        }

        protected void Page_Load(object sender, EventArgs e)
        {

        }
    }
}
