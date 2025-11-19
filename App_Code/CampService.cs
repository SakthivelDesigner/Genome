using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.Script.Serialization;
using System.Web.Script.Services;

/// <summary>
/// Summary description for CampService
/// </summary>
[WebService(Namespace = "http://tempuri.org/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
// To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line.
[System.Web.Script.Services.ScriptService]
public class CampService : System.Web.Services.WebService
{

    //public CampService()
    //{

    //    Uncomment the following line if using designed components
    //    InitializeComponent();
    //}

    [WebMethod]
    public void GetCamps()
    {
        string cs = ConfigurationManager.ConnectionStrings["CAMPDBConnectionString"].ConnectionString;
        List<CampClass> cmps = new List<CampClass>();
        using (SqlConnection con = new SqlConnection(cs))
        {
            SqlCommand cmd = new SqlCommand("spGetCampList", con);
            cmd.CommandType = CommandType.StoredProcedure;
            con.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                CampClass nCamp = new CampClass();
                nCamp.ID = Convert.ToInt32(dr["ID"]);
                nCamp.LocID = Convert.ToInt32(dr["LocID"]);
                nCamp.LocName = Convert.ToString(dr["LocName"]);
                nCamp.CampShortName = Convert.ToString(dr["CampShortName"]);
                nCamp.CampName = Convert.ToString(dr["CampName"]);
                nCamp.Address = Convert.ToString(dr["Address"]);
                nCamp.Area = Convert.ToString(dr["Area"]);
                nCamp.City = Convert.ToString(dr["City"]);
                nCamp.Pincode = Convert.ToString(dr["Pincode"]);
                nCamp.SchDate = Convert.ToDateTime(dr["SchDate"]);
                nCamp.StartTime = Convert.ToString(dr["StartTime"]);
                nCamp.EndTime = Convert.ToString(dr["EndTime"]);
                nCamp.Pats = Convert.ToInt32(dr["NoOfPats"]);
                nCamp.Emps = Convert.ToInt32(dr["NoOfEmps"]);
                nCamp.SMS = Convert.ToString(dr["SMS"]);
                nCamp.Status = Convert.ToString(dr["Status"]);
                nCamp.CurrDate = Convert.ToDateTime(dr["CurrDate"]);
                nCamp.CreatedBy = Convert.ToString(dr["CreatedBy"]);
                cmps.Add(nCamp);
            }
        }
        JavaScriptSerializer js = new JavaScriptSerializer();
        Context.Response.Write(js.Serialize(cmps));
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
    public string[] GetClusters(string prefix)
    {
        List<string> clusters = new List<string>();
        using (SqlConnection conn = new SqlConnection())
        {
            conn.ConnectionString = ConfigurationManager.ConnectionStrings["CAMPDBConnectionString"].ConnectionString;
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.CommandText = "select distinct(CLUSTER) as CLUSTER from [CLUSTER_MASTER] where CLUSTER like '%' + @SearchText + '%'";
                cmd.Parameters.AddWithValue("@SearchText", prefix);
                cmd.Connection = conn;
                conn.Open();
                using (SqlDataReader sdr = cmd.ExecuteReader())
                {
                    while (sdr.Read())
                    {
                        clusters.Add(string.Format("{0}", sdr["CLUSTER"]));
                    }
                }
                conn.Close();
            }
            return clusters.ToArray();
        }
    }
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
    public string[] GetService(string prefix)
    {
        List<string> clusters = new List<string>();
        using (SqlConnection conn = new SqlConnection())
        {
            conn.ConnectionString = ConfigurationManager.ConnectionStrings["CAMPDBConnectionString"].ConnectionString;
            using (SqlCommand cmd = new SqlCommand("uspServiceListbyName"))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Search", prefix);
                cmd.Connection = conn;
                conn.Open();
                using (SqlDataReader sdr = cmd.ExecuteReader())
                {
                    while (sdr.Read())
                    {
                        clusters.Add(string.Format("{0}", sdr["Service"]));
                    }
                }
                conn.Close();
            }
            return clusters.ToArray();
        }
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
    public string[] Countries(string prefix)
    {
        List<string> clusters = new List<string>();
        using (SqlConnection conn = new SqlConnection())
        {
            conn.ConnectionString = "Data Source = 192.168.0.13; Initial Catalog = test1; User ID = sa; Password = Dmd$c@1991";
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.CommandText = "select CountryName from Countries where Countryname like  '%' + @SearchText + '%'";
                cmd.Parameters.AddWithValue("@SearchText", prefix);
                cmd.Connection = conn;
                conn.Open();
                using (SqlDataReader sdr = cmd.ExecuteReader())
                {
                    while (sdr.Read())
                    {
                        clusters.Add(string.Format("{0}", sdr["CountryName"]));
                    }
                }
                conn.Close();
            }
            return clusters.ToArray();
        }
    }

    public string sLocID(string locID)
    {
        String loc = "";
        string cnStr = ConfigurationManager.ConnectionStrings["CAMPDBConnectionString"].ConnectionString;
        SqlConnection conn = new SqlConnection(cnStr);
        SqlCommand cmdd = new SqlCommand("uspHrmsLocID");
        cmdd.CommandType = CommandType.StoredProcedure;
        cmdd.Parameters.AddWithValue("@Sno", locID);
        cmdd.Connection = conn;
        conn.Open();
        loc = Convert.ToString(cmdd.ExecuteScalar());

        conn.Close();
        return loc;
    }
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
    public string[] GetEmpList(string prefix,string loc)
    {
        List<string> emps = new List<string>();
        using (SqlConnection conn = new SqlConnection())
        {
            conn.ConnectionString = ConfigurationManager.ConnectionStrings["HRMSConnectionString"].ConnectionString;
            using (SqlCommand cmd = new SqlCommand("uspCampEmployeeList"))
            {
                //string loc = sLocID(locID);
                cmd.CommandType = CommandType.StoredProcedure; 
                cmd.Parameters.AddWithValue("@LocID", "");
                cmd.Parameters.AddWithValue("@Role", "");
                cmd.Connection = conn;
                conn.Open();
                using (SqlDataReader sdr = cmd.ExecuteReader())
                {
                    while (sdr.Read())
                    {
                        emps.Add(string.Format("{0}", sdr["Name"] + " - " + sdr["Desig"] + " - " + sdr["employee_id"]));
                    }
                }
                conn.Close();
            }
            return emps.ToArray();
        }
    }
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
    public string[] GetCenters(string prefix)
    {
        List<string> centers = new List<string>();
        using (SqlConnection conn = new SqlConnection())
        {
            conn.ConnectionString = ConfigurationManager.ConnectionStrings["CAMPDBConnectionString"].ConnectionString;
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.CommandText = "select distinct(Branch_Name) as Name from [Location_master] where Branch_Name like '%' + @SearchText + '%'";
                cmd.Parameters.AddWithValue("@SearchText", prefix);
                cmd.Connection = conn;
                conn.Open();
                using (SqlDataReader sdr = cmd.ExecuteReader())
                {
                    while (sdr.Read())
                    {
                        centers.Add(string.Format("{0}", sdr["Name"]));
                    }
                }
                conn.Close();
            }
            return centers.ToArray();
        }
    }
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
    public string[] GetAreas(string prefix)
    {
        List<string> centers = new List<string>();
        using (SqlConnection conn = new SqlConnection())
        {
            conn.ConnectionString = ConfigurationManager.ConnectionStrings["CAMPDBConnectionString"].ConnectionString;
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.CommandText = "select distinct(POST_OFFICE) as Name from [PINCODE_MASTER] where POST_OFFICE like '%' + @SearchText + '%'";
                cmd.Parameters.AddWithValue("@SearchText", prefix);
                cmd.Connection = conn;
                conn.Open();
                using (SqlDataReader sdr = cmd.ExecuteReader())
                {
                    while (sdr.Read())
                    {
                        centers.Add(string.Format("{0}", sdr["Name"]));
                    }
                }
                conn.Close();
            }
            return centers.ToArray();
        }
    }
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
    public string[] GetCampCenters(string prefix)
    {
        List<string> centers = new List<string>();
        using (SqlConnection conn = new SqlConnection())
        {
            conn.ConnectionString = ConfigurationManager.ConnectionStrings["CAMPDBConnectionString"].ConnectionString;
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.CommandText = "select distinct(LocName) as Name from [tblCampMaster] where LocName like '%' + @SearchText + '%'";
                cmd.Parameters.AddWithValue("@SearchText", prefix);
                cmd.Connection = conn;
                conn.Open();
                using (SqlDataReader sdr = cmd.ExecuteReader())
                {
                    while (sdr.Read())
                    {
                        centers.Add(string.Format("{0}", sdr["Name"]));
                    }
                }
                conn.Close();
            }
            return centers.ToArray();
        }
    }
}