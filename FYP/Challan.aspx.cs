using System;
using System.Collections.Generic;
using System.EnterpriseServices;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Reporting.WebForms;
using System.Data;
using Newtonsoft.Json;
using System.Threading.Tasks;
using FYP.Models;


namespace FYP
{
    public partial class Challan1 : System.Web.UI.Page
    {


        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string challanNumber = Request.QueryString["challanNumber"];
                LoadReport(challanNumber);
            }
        }
        private void LoadReport(string ChallanNumber)
        {
            var dataset = FetchReceiptData(ChallanNumber);

            ReportViewer1.LocalReport.DataSources.Clear();

            ReportViewer1.LocalReport.ReportPath = Server.MapPath("ChallanReport.rdlc");

            ReportDataSource rdsReceipt = new ReportDataSource("Challands", dataset.Tables["dtChallan"]);
            ReportViewer1.LocalReport.DataSources.Add(rdsReceipt);

            ReportViewer1.LocalReport.Refresh();
        }

        private DataSet FetchReceiptData(string ChallanNumber)
        {
            StudentDB std = new StudentDB();
            DataTable dt = new DataTable();
            dt = std.FetchChallanDetailsByNumberAsync(ChallanNumber);

            DataSet dataSet = new DataSet();

            DataTable dtNew = dataSet.Tables.Add("dtChallan");
            dtNew.Columns.Add("ChallanNumber");
            dtNew.Columns.Add("Std_ID");
            dtNew.Columns.Add("TotalAmount");
            dtNew.Columns.Add("SocietyFee");
            dtNew.Columns.Add("MedicalFee");
            dtNew.Columns.Add("DateGenerated");
            dtNew.Columns.Add("StudentName");
            dtNew.Columns.Add("DegreeProgram");

            var challanRow=dtNew.NewRow();
            challanRow["ChallanNumber"] = dt.Rows[0]["ChallanNumber"].ToString();
            challanRow["Std_ID"] = dt.Rows[0]["Std_ID"].ToString();
            challanRow["TotalAmount"] = dt.Rows[0]["TotalAmount"].ToString();
            challanRow["SocietyFee"] = dt.Rows[0]["SocietyFee"].ToString();
            challanRow["MedicalFee"] = dt.Rows[0]["MedicalFee"].ToString();
            challanRow["DateGenerated"] = dt.Rows[0]["DateGenerated"].ToString();
            challanRow["StudentName"] = dt.Rows[0]["Std_Name"].ToString();
            challanRow["DegreeProgram"] = dt.Rows[0]["Degree"].ToString();
            dtNew.Rows.Add(challanRow);


            dataSet.Tables.Add(dt);


            return dataSet;

        }
    }
}
