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
        protected void Page_Load(object sender, EventArgs e)
        {

        }
    }
}
