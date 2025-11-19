using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for CampClass
/// </summary>
public class CampClass
{
    public int ID { get; set; }
    public int LocID { get; set; }
    public string LocName { get; set; }
    public string CampShortName { get; set; }
    public string CampName { get; set; }
    public string Address { get; set; }
    public string Area { get; set; }
    public string City { get; set; }
    public string Pincode { get; set; }
    public DateTime SchDate { get; set; }
    public string StartTime { get; set; }
    public string EndTime { get; set; }
    public int Pats { get; set; }
    public int Emps { get; set; }
    public string SMS { get; set; }
    public string Desc { get; set; }
    public string Status { get; set; }
    public DateTime CurrDate { get; set; }
    public string CreatedBy { get; set; }

}