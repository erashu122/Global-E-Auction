using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

using Microsoft.VisualBasic;
using System.IO;
using System.Text.RegularExpressions;
using System.Activities;
using System.Globalization;
using NLog;

public partial class UploadSubEvent : System.Web.UI.Page
{
    private static readonly Logger logger = LogManager.GetCurrentClassLogger();

    private static readonly string[] allowedExtensions = { ".csv", ".xlsx" };

    private const int maxFileSize = 4 * 1024 * 1024; // 4 MB

    protected void Page_PreInit(object sender, EventArgs e)
    {
        ViewStateUserKey = Session.SessionID;
        string type = Session["AA_Type"] != null ? Session["AA_Type"].ToString().ToLower() : "";
        if (string.IsNullOrEmpty(type))
        {
            var rg = clsLogin.GetList.FirstOrDefault(x => x.UserId.ToString() == AppDetails.GetActiveUser());
            type = rg.UserType;
        }
        if (type.ToLower() == "client")
            MasterPageFile = AppDetails.getMasterPage(type);
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
                txtDateEnd.Value = SystemDetails.IndiaNow.Date.ToString("dd-MMM-yyyy");
                txtDatestart.Value = SystemDetails.IndiaNow.Date.ToString("dd-MMM-yyyy");
                txtTimeEnd.Value = SystemDetails.IndiaNow.TimeOfDay.ToString();
                txtTimeStart.Value = SystemDetails.IndiaNow.TimeOfDay.ToString();
                ddlEvent.DataSource = clsEvent.GetList.OrderByDescending(c => c.ID).ToList();
                ddlEvent.DataTextField = "EventName";
                ddlEvent.DataValueField = "ID";
                ddlEvent.DataBind();
                ddlEvent.Items.Insert(0, (new ListItem("Select", "0")));

                if (Session["EventId"] != null)
                {
                    ddlEvent.SelectedIndex = ddlEvent.Items.IndexOf(ddlEvent.Items.FindByValue(Session["EventId"].ToString()));
                    Session["EventId"] = null;
                    ddlEvent_SelectedIndexChanged(sender, e);
                }
                lblid.Text = "0";
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while loading the page. Please try again later.");
        }
    }
    protected void gvDetails_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            lblid.Text = gvDetails.Rows[Convert.ToInt32(e.CommandArgument)].Cells[1].Text;
            clsSubEvent seven = clsSubEvent.GetList.Find(c => c.ID == Convert.ToInt64(lblid.Text));

            if (e.CommandName == "Edit")
            {
                txtDateEnd.Value = seven.EndDate.Value.ToString("dd-MMM-yyyy");
                txtTimeEnd.Value = seven.EndTime.ToString();
                txtDatestart.Value = seven.StartDate.Value.ToString("dd-MMM-yyyy");
                txtTimeStart.Value = seven.StartTime.ToString();
                ddlEvent.SelectedIndex = ddlEvent.Items.IndexOf(ddlEvent.Items.FindByValue(seven.EventID.ToString()));
                img.ImageUrl = seven.ImagePath;
                txtIncrement.Value = seven.Increment.ToString();
                txtSubRule.Value = seven.Rule;
                txtlocation.Value = seven.Location;
                txtSerial.Value = seven.SerialNo.ToString();
                txtDescription.Value = seven.Specifications;
                txtStartVal.Value = seven.StartValue.ToString();
                txtSubEvent.Value = seven.SubLotName;
                txtSubType.Value = seven.SubEventType;
                btnSubmit.Text = "Modify";
            }
            else if (e.CommandName == "Page")
            { }
            else
            {
                seven.UserSystem = SystemDetails.GetUser_IP();
                seven.ActiveUser = AppDetails.GetActiveUser();
                seven.delete_Data();
                ClientScripts.Alert("Data Deleted Successfully");
                ddlEvent_SelectedIndexChanged(sender, (new EventArgs()));
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding grid. Please try again later.");
        }
    }
    protected void gvDetails_RowEditing(object sender, GridViewEditEventArgs e)
    {

    }
    protected void gvDetails_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {

    }
    protected void ddlEvent_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            clsEvent even = clsEvent.GetList.Find(c => c.ID == Convert.ToInt64(ddlEvent.SelectedItem.Value));
            if (even != null && even.End.CompareTo(DateTime.Now) < 0)
            {
                ddlEvent.SelectedIndex = 0;
                ScriptManager.RegisterStartupScript(this, this.GetType(), "popup", "alert('You can not upload subevent in  Expired event');", true);

            }
            else if (even != null && even.Start.CompareTo(DateTime.Now) < 0)
            {
                ddlEvent.SelectedIndex = 0;
                ScriptManager.RegisterStartupScript(this, this.GetType(), "popup", "alert('You can not upload subevent in Live event');", true);


            }
            else
            {
                lblLotNo.Text = even.LotCount.ToString();
                lblEndTime.Text = even.End.ToString();
                lblEventType.Text = even.EventType;
                List<clsSubEvent> sevens = clsSubEvent.GetList.FindAll(c => c.EventID == Convert.ToInt64(ddlEvent.SelectedItem.Value)).OrderBy(c => c.SerialNo).ToList();
                if (sevens.Count() == 0)
                {
                    txtSerial.Value = "1";
                    txtSubType.Value = even.EventType;
                }
                else
                {
                    txtSerial.Value = (sevens[sevens.Count() - 1].SerialNo + 1).ToString();
                    txtSubType.Value = sevens[sevens.Count() - 1].SubEventType;
                }

                fill_Grid();
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding grid. Please try again later.");
        }
    }
    private void fill_Grid()
    {
        try
        {
            List<clsSubEvent> sevens = clsSubEvent.GetList.FindAll(c => c.EventID == Convert.ToInt64(ddlEvent.SelectedItem.Value)).OrderBy(c => c.SerialNo).ToList();
            gvDetails.DataSource = sevens;
            gvDetails.DataBind();
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding grid. Please try again later.");
        }
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        try
        {
            clsEvent even = clsEvent.GetList.Find(c => c.ID == Convert.ToInt64(ddlEvent.SelectedItem.Value));

            string originalFileName = Path.GetFileName(flUpload.PostedFile.FileName);
            string extension = Path.GetExtension(originalFileName).ToLower();
            int fileSize = flUpload.PostedFile.ContentLength;

            if (!allowedExtensions.Contains(extension))
            {
                ClientScripts.Alert("Only CSV and XLSX files are supported.");
                return;
            }

            if (fileSize > maxFileSize)
            {
                ClientScripts.Alert("Only 4 MB or smaller files are supported.");
                return;
            }

            // Generate unique filename
            string safeFileName = Guid.NewGuid().ToString() + extension;
            string serverPath = Server.MapPath("~/upload/" + safeFileName);

            // Save the file
            flUpload.PostedFile.SaveAs(serverPath);

            // Optional: Validate file content
            if (!Headermatch(serverPath))
            {
                // Optionally delete invalid file
                if (System.IO.File.Exists(serverPath))
                {
                    System.IO.File.Delete(serverPath);
                }

                ClientScripts.Alert("Invalid file content.");
                return;
            }
            StreamReader csvParser = new StreamReader(serverPath);
            clsSubEvent sevent;
            csvParser.ReadLine();
            int i = 0;
            string format = "dd/MM/yyyy h:mm:sstt"; // Define the exact format
            CultureInfo provider = CultureInfo.InvariantCulture;
            Regex regex = new Regex(@"^[a-zA-Z0-9\s,.\-/()]+$");
            string pattern1 = @"^-?\d+(\.\d+)?$";
            Regex regex1 = new Regex(pattern1);
            bool data = false;
            try
            {
                while (!csvParser.EndOfStream)
                {
                    if (i > Convert.ToInt32(lblLotNo.Text))
                    {
                        ClientScripts.Alert("Number of Lots are exceeding limits. Please Increase the Lot Count in Event.");
                        break;
                    }


                    string line = csvParser.ReadLine();
                    string[] values = line.Split(',');
                    sevent = new clsSubEvent();
                    //    if (clsSubEvent.GetList.FindAll(x => x.SubLotName == values[0] && x.EventID == Convert.ToInt64(ddlEvent.SelectedItem.Value)).Count < 1)
                    //{

                   

                    SanitizeInput.SanitizeText_HtmlInputText(txtSubType);
                        Page.Validate();
                        if (!Page.IsValid) { return; }

                        if (regex.IsMatch(values[0]) &&
                                 IsValid(values[1], regex) &&
                                 IsValid(values[11], regex) &&
                                 IsValid(values[12], regex) &&
                                 regex1.IsMatch(values[5]) &&
                                 regex1.IsMatch(values[6]))

                    {
                        data = true;
                        sevent.SubLotName = (values[0] != null && values[0].Length > 200) ? values[0].Substring(0, 200) : values[0];
                        sevent.Location = (values[1] != null && values[1].Length > 100) ? values[1].Substring(0, 100) : values[1];
                        sevent.ActiveUser = AppDetails.GetActiveUser();
                        sevent.Rule = (values[3] != null && values[3].Length > 100) ? values[3].Substring(0, 100) : values[3];
                        sevent.SerialNo = Convert.ToInt32(values[4]);
                        sevent.StartValue = Convert.ToDouble((values[5].Length > 20) ? values[5].Substring(0, 20) : values[5]);
                        sevent.Increment = Convert.ToDouble((values[6].Length > 20) ? values[6].Substring(0, 20) : values[6]);
                        sevent.Quantity = (values[7].Length > 30) ? values[7].Substring(0, 30) : values[7];
                        sevent.Unit = (values[8] != null && values[8].Length > 100) ? values[8].Substring(0, 100) : values[8];
                        sevent.StartDate = DateTime.ParseExact(values[9], format, provider).Date;
                        sevent.StartTime = DateTime.ParseExact(values[9], format, provider).TimeOfDay;
                        sevent.EndDate = DateTime.ParseExact(values[10], format, provider).Date;
                        sevent.EndTime = DateTime.ParseExact(values[10], format, provider).TimeOfDay;
                        sevent.Specifications = (values[11] != null && values[11].Length > 500) ? values[11].Substring(0, 500) : values[11];
                        sevent.Details = (values[12] != null && values[12].Length > 250) ? values[12].Substring(0, 250) : values[12];
                        sevent.EventID = Convert.ToInt64(ddlEvent.SelectedItem.Value);
                        sevent.ImagePath = "";
                        sevent.SubEventType = txtSubType.Value;
                        sevent.UserSystem = SystemDetails.GetUser_IP();
                        sevent.ID = Convert.ToInt64(lblid.Text);
                        if ((even.Start>DateTime.ParseExact(values[9], format, provider)) || (even.End<DateTime.ParseExact(values[10], format, provider)))
                        {
                            ClientScripts.Alert("Time for subEvent cannot be exceed from the Event Time Ranges.");
                            return;
                        }
                        sevent.insert_Data();
                    }
                    else
                    {
                        break;
                    }
                    //}
                    //else
                    //{
                    //    duplicate = true;
                    //    break;
                    //}
                    i++;
                }

                Button1_Click(sender, e);
                ddlEvent_SelectedIndexChanged(sender, e);
                //if (duplicate)
                //{
                //    ClientScripts.Alert("Duplicate data are not able to upload.");

                //}
                //else
                if (!data)
                {
                    ClientScripts.Alert("Data format are incorrect please fill valid format data.");

                }
            }
            catch
            {
                ClientScripts.Alert("Data format are incorrect please fill valid format data.");
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while uploading doc. Please try again later.");
        }
    }


    protected void Button1_Click(object sender, EventArgs e)
    {
        try
        {
            img.ImageUrl = "";
            txtIncrement.Value = "";
            txtSubRule.Value = "";
            txtSerial.Value = "";
            txtDescription.Value = "";
            txtStartVal.Value = "";
            txtSubEvent.Value = "";
            txtSubType.Value = "";
            txtDatestart.Value = txtDateEnd.Value;
            txtTimeStart.Value = txtTimeEnd.Value;
            txtTimeEnd.Value = SystemDetails.IndiaNow.TimeOfDay.ToString();
            txtDateEnd.Value = SystemDetails.IndiaNow.Date.ToString("dd-MMM-yyyy");
            btnSubmit.Text = "Submit";
            lblid.Text = "0";
            fill_Grid();
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while reset data. Please try again later.");
        }
    }
    public static bool IsValid(string value, Regex regex)
    {
        // Return true if value is null, or it matches the regex pattern
        return value == "" || regex.IsMatch(value);
    }
    protected void gvDetails_PageIndexChanged(object sender, EventArgs e)
    {
        try
        {
            fill_Grid();
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding grid. Please try again later.");
        }
    }
    protected void gvDetails_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            gvDetails.PageIndex = e.NewPageIndex;
            fill_Grid();
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding grid. Please try again later.");
        }
    }
    protected static bool Headermatch(string filePath)
    {
        bool isMatch = true;
        var expectedHeaders = new List<string>
        {
            "SubEventName","Location","SubEvent Type","Rule","Serial No","StartVal","MinIncrement","Quantity","Unit","Start On","End On", "Specification","Details"
 // Replace with your expected headers
        };
        try
        {
            using (StreamReader reader = new StreamReader(filePath))
            {
                // Read the first line (header row)
                string headerLine = reader.ReadLine();
                if (headerLine == null)
                {
                    Console.WriteLine("The file is empty.");
                    isMatch = false;
                }

                // Split the header line by comma (CSV format)
                var headers = new List<string>(headerLine.Split(','));

                // Trim any spaces around headers
                for (int i = 0; i < headers.Count; i++)
                {
                    headers[i] = headers[i].Trim();
                }


                if (headers.Count != expectedHeaders.Count)
                {
                    isMatch = false;
                }
                else
                {
                    for (int i = 0; i < expectedHeaders.Count; i++)
                    {
                        if (!string.Equals(headers[i], expectedHeaders[i], StringComparison.OrdinalIgnoreCase))
                        {
                            isMatch = false;
                            break;
                        }
                    }
                }

                // Output the result

            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
        }
        return isMatch;
    }
}