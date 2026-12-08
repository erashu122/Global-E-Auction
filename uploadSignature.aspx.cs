using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NLog;


public partial class uploadSignature : System.Web.UI.Page
{
    private static readonly Logger logger = LogManager.GetCurrentClassLogger();
    protected void Page_PreInit(object sender, EventArgs e)
    {
        ViewStateUserKey = Session.SessionID;
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
                fill_Grid();
            }
        }
        catch(Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while loading the page. Please try again later.");
        }
    }
    protected void gvDetails_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            if (e.CommandName != "Page")
            {
                lblid.Text = gvDetails.Rows[Convert.ToInt32(e.CommandArgument)].Cells[1].Text;

                clsSignature seven = clsSignature.GetList.Find(c => c.ID == Convert.ToInt64(lblid.Text));

                if (e.CommandName == "Select")
                {
                    txtPersonName.Value = seven.PersonName;
                    imgSignature.ImageUrl = seven.Signature;
                    chkDefault.Checked = seven.Default.Value;
                    btnSubmit.Text = "Modify";
                }
                else
                {
                    seven.delete_Data();
                    ClientScripts.Alert("Data Deleted Successfully");
                    fill_Grid();
                }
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
    private void fill_Grid()
    {
        try
        {
            List<clsSignature> sevens = clsSignature.GetList;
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
            string path = "";
            if (flSignature.HasFile)
            {
                path = "upload/";
                path += Guid.NewGuid().GetHashCode().ToString().Replace("-", "");
                string ext = System.IO.Path.GetExtension(flSignature.FileName);
                if (ext.ToLower() == ".zip" || ext.ToLower() == ".rar")
                {
                    ClientScripts.Alert("Zip or Rar Files are supported.");
                    return;
                }
                path += ext;
                flSignature.SaveAs(Server.MapPath(path));
            }
            else
            {
                ClientScripts.Alert("Please Upload Signature File First.");
                return;
            }
            SanitizeInput.SanitizeText_HtmlInputText(txtPersonName);
            Page.Validate();
            if (!Page.IsValid) { return; }
            clsSignature sig = new clsSignature();
            sig.PersonName = txtPersonName.Value;
            sig.Signature = path;
            sig.Default = chkDefault.Checked;
            if (sig.Default.Value)
            {
                clsSignature.GetList.ForEach(c => { c.Default = false; c.update_Data(); });
            }
            if (!sig.Exists())
            {
                if (btnSubmit.Text == "Submit")
                    sig.insert_Data();
                else
                    sig.update_Data();
            }

            ClientScripts.Alert("Data Saved Successfully");
            txtPersonName.Value = "";
            chkDefault.Checked = false;
            btnSubmit.Text = "Submit";
            fill_Grid();
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding grid. Please try again later.");
        }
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
    protected void Button1_Click(object sender, EventArgs e)
    {

    }
}