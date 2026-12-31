using QRCoder;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;

public partial class eadmin_GerateQuareCode : System.Web.UI.Page
{
    const int DefaultPageSize = 10;

    private int idup
    {
        get { return ViewState["updId"] == null ? 0 : (int)ViewState["updId"]; }
        set { ViewState["updId"] = value; }
    }

    private string FileNameUp
    {
        get { return ViewState["updFile"] == null ? "" : ViewState["updFile"].ToString(); }
        set { ViewState["updFile"] = value; }
    }

    private string widthup
    {
        get { return ViewState["updW"] == null ? "" : ViewState["updW"].ToString(); }
        set { ViewState["updW"] = value; }
    }

    private string heightup
    {
        get { return ViewState["updH"] == null ? "" : ViewState["updH"].ToString(); }
        set { ViewState["updH"] = value; }
    }

    private int CurrentPage
    {
        get { return ViewState["CurrentPage"] == null ? 1 : (int)ViewState["CurrentPage"]; }
        set { ViewState["CurrentPage"] = value; }
    }

    private int PageSize
    {
        get { return ViewState["PageSize"] == null ? DefaultPageSize : (int)ViewState["PageSize"]; }
        set { ViewState["PageSize"] = value; }
    }

    private string SearchText
    {
        get { return ViewState["SearchText"] == null ? "" : ViewState["SearchText"].ToString(); }
        set { ViewState["SearchText"] = value; }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            CurrentPage = 1;
            PageSize = DefaultPageSize;
            ddlPageSize.SelectedValue = PageSize.ToString();
            panelMessage.Visible = false;
            panel1.Visible = false;
        }
        BindData();
    }

    private void BindData()
    {
        SliderData sdata = new SliderData();
        string whereClause = "";
        List<MySqlParameter> searchParams = new List<MySqlParameter>();
        if (!string.IsNullOrEmpty(SearchText))
        {
            whereClause = " WHERE imagename LIKE @search";
            searchParams.Add(new MySqlParameter("@search", "%" + SearchText + "%"));
        }

        string countSql = "select count(*) as cnt from slider" + whereClause;
        string dataSql = "select * from slider" + whereClause + " order by id desc limit @limit offset @offset";

        List<MySqlParameter> countParams = new List<MySqlParameter>(searchParams);
        searchParams.Add(new MySqlParameter("@limit", PageSize));
        searchParams.Add(new MySqlParameter("@offset", (CurrentPage - 1) * PageSize));

        int totalCount = 0;
        using (DataSet dsCount = sdata.getSlider(countSql, countParams))
        {
            if (dsCount.Tables[0].Rows.Count > 0)
                totalCount = int.Parse(dsCount.Tables[0].Rows[0]["cnt"].ToString());
        }

        int totalPages = totalCount == 0 ? 1 : (int)Math.Ceiling((double)totalCount / PageSize);
        if (CurrentPage > totalPages) CurrentPage = totalPages;
        if (CurrentPage < 1) CurrentPage = 1;

        DataSet ds = sdata.getSlider(dataSql, searchParams);
        rpSilder.DataSource = ds;
        rpSilder.DataBind();

        int start = totalCount == 0 ? 0 : (CurrentPage - 1) * PageSize + 1;
        int end = totalCount == 0 ? 0 : Math.Min(CurrentPage * PageSize, totalCount);
        lblInfo.Text = "Showing " + start + " to " + end + " of " + totalCount.ToString("N0") + " entries";

        rptPages.DataSource = PaginationHelper.BuildPages(CurrentPage, totalPages);
        rptPages.DataBind();

        btnPrev.Enabled = CurrentPage > 1;
        btnNext.Enabled = CurrentPage < totalPages;
    }

    protected void btnUpload_Click(object sender, EventArgs e)
    {
        try
        {
            string certNo = SanitizeFileName(txtAboutOffer.Text.Trim());
            if (string.IsNullOrEmpty(certNo))
            {
                ShowError("Please enter a valid Certificate No.");
                return;
            }

            string imageName = certNo + ".png";
            SliderData sdata = new SliderData();

            if (sdata.RowExists(imageName))
            {
                DataSet existing = sdata.GetSliderByImageName(imageName);
                if (existing.Tables[0].Rows.Count > 0)
                    imageName = existing.Tables[0].Rows[0]["imagename"].ToString();
            }
            else
            {
                sdata.ImageName = imageName;
                sdata.SaveQR();
            }

            GenrateQuareCode(imageName);
            Response.Redirect("GerateQuareCode.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
        }
        catch (Exception ex)
        {
            ShowError("Error: " + ex.Message);
        }
    }

    public void GenrateQuareCode(string crNo)
    {
        string verificationPath = ResolveUrl("~/imagetake.aspx");
        if (!string.Equals(Path.GetFileName(verificationPath), "imagetake.aspx", StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Certificate verification page path is invalid.");

        string host = Request.Url.Host.ToLowerInvariant();
        if (host.IndexOf(':') >= 0 && !host.StartsWith("[", StringComparison.Ordinal))
            host = "[" + host + "]";
        string port = Request.Url.IsDefaultPort ? "" : ":" + Request.Url.Port.ToString();
        string urlss = Request.Url.Scheme.ToLowerInvariant() + "://" + host + port
            + verificationPath.ToLowerInvariant()
            + "?slider=" + Uri.EscapeDataString(crNo);

        Uri qrTarget;
        if (!Uri.TryCreate(urlss, UriKind.Absolute, out qrTarget)
            || qrTarget.Port != Request.Url.Port
            || !string.Equals(qrTarget.Host, Request.Url.Host, StringComparison.OrdinalIgnoreCase)
            || !string.Equals(qrTarget.AbsolutePath, verificationPath, StringComparison.OrdinalIgnoreCase)
            || !string.IsNullOrEmpty(qrTarget.Fragment))
            throw new InvalidOperationException("Generated QR URL failed validation.");

        QRCodeGenerator qrGenerator = new QRCodeGenerator();
        QRCodeGenerator.QRCode qrCode = qrGenerator.CreateQrCode(urlss, QRCodeGenerator.ECCLevel.Q);
        string safeFileName = Path.GetFileName(crNo ?? "");
        if (string.IsNullOrWhiteSpace(safeFileName)
            || !string.Equals(safeFileName, crNo, StringComparison.Ordinal)
            || !string.Equals(Path.GetExtension(safeFileName), ".png", StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Invalid certificate filename for QR generation.");

        string qrDirectory = Server.MapPath("~/eadmin/qrimg/");
        string qrFilePath = Path.Combine(qrDirectory, safeFileName);
        byte[] qrPngBytes;
        using (Bitmap bitMap = qrCode.GetGraphic(20))
        {
            using (MemoryStream ms = new MemoryStream())
            {
                bitMap.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                qrPngBytes = ms.ToArray();
            }
        }

        try
        {
            File.WriteAllBytes(qrFilePath, qrPngBytes);
        }
        catch (UnauthorizedAccessException ex)
        {
            throw new InvalidOperationException("The web server account needs Modify permission on eadmin/qrimg to regenerate QR images.", ex);
        }
        catch (IOException ex)
        {
            throw new InvalidOperationException("The QR image could not be replaced. Check that eadmin/qrimg is writable and the target PNG is not locked.", ex);
        }
    }

    protected string GetQRImageUrl(string imageName)
    {
        string safeName = Path.GetFileName(imageName ?? "");
        string filePath = Server.MapPath("~/eadmin/qrimg/" + safeName);
        string version = File.Exists(filePath) ? File.GetLastWriteTimeUtc(filePath).Ticks.ToString() : DateTime.UtcNow.Ticks.ToString();
        return ResolveUrl("~/eadmin/qrimg/" + Uri.EscapeDataString(safeName)) + "?v=" + version;
    }



    private void reset()
    {
        txtAboutOffer.Text = "";
        chkIsVisible.Checked = false;
    }
    protected void rpProduct_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        if (e.CommandName == "RegenerateQR")
        {
            string imageName = Convert.ToString(e.CommandArgument);
            if (!string.IsNullOrWhiteSpace(imageName) && imageName == Path.GetFileName(imageName))
            {
                try
                {
                    GenrateQuareCode(imageName);
                    BindData();
                    ShowMessage("QR code regenerated for " + imageName);
                }
                catch (Exception ex)
                {
                    ShowError("QR regeneration failed: " + ex.Message);
                }
            }
            else
            {
                ShowError("Invalid certificate filename.");
            }
            return;
        }

        updatePanel.Visible = true;
        viewPanel.Visible = false;
        SliderData sdata = new SliderData(int.Parse(e.CommandArgument.ToString()));
        sliderImage.ImageUrl = "~/eadmin/slider/" + sdata.ImageName;
        chkVisibleUp.Checked = sdata.IsVisible;
        txtLinkUp.Text = sdata.Link;
        FileNameUp = sdata.ImageName;
        idup = sdata.Id;


    }
    protected void rpProduct_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {

    }

    protected void btnRegenerateSelected_Click(object sender, EventArgs e)
    {
        int selectedCount = 0;
        int regeneratedCount = 0;
        List<string> failures = new List<string>();

        foreach (RepeaterItem item in rpSilder.Items)
        {
            CheckBox checkbox = item.FindControl("sliderid") as CheckBox;
            int id;
            bool isChecked = checkbox != null && (checkbox.Checked || !string.IsNullOrEmpty(Request.Form[checkbox.UniqueID]));
            if (!isChecked || !int.TryParse(checkbox.Text, out id))
                continue;

            selectedCount++;
            try
            {
                SliderData slider = new SliderData(id);
                string imageName = slider.ImageName;
                if (string.IsNullOrWhiteSpace(imageName)
                    || imageName != Path.GetFileName(imageName)
                    || !string.Equals(Path.GetExtension(imageName), ".png", StringComparison.OrdinalIgnoreCase))
                {
                    failures.Add("ID " + id + ": invalid certificate filename");
                    continue;
                }

                GenrateQuareCode(imageName);
                regeneratedCount++;
            }
            catch
            {
                failures.Add("ID " + id + ": generation failed");
            }
        }

        BindData();
        if (selectedCount == 0)
        {
            ShowError("Select at least one certificate on this page.");
            return;
        }

        string result = regeneratedCount + " of " + selectedCount + " selected QR code(s) regenerated.";
        if (failures.Count > 0)
            result += " Failed: " + string.Join(", ", failures.ToArray());
        ShowMessage(result);
    }

    protected void btnUpdate_Click(object sender, EventArgs e)
    {
        try
        {
            string FileName, width, height;
            if (sliderUploadUp.HasFile)
            {
                string baseName = System.IO.Path.GetFileNameWithoutExtension(sliderUploadUp.FileName);
                FileName = SanitizeFileName(baseName) + ".png";

                sliderUploadUp.SaveAs(HttpContext.Current.Server.MapPath("~/eadmin/slider/" + FileName));
                System.Drawing.Image im = System.Drawing.Image.FromStream(sliderUploadUp.PostedFile.InputStream);
                width = im.PhysicalDimension.Width.ToString();
                height = im.PhysicalDimension.Height.ToString();
            }
            else
            {
                FileName = FileNameUp;
                width = widthup;
                height = heightup;
            }

            SliderData sdata = new SliderData();
            if (idup > 0)
            {
                SliderData existing = new SliderData(idup);
                sdata.Offer = existing.Offer;
                sdata.AboutOffer = existing.AboutOffer;
                sdata.Section = existing.Section;
            }
            sdata.ImageName = FileName;
            sdata.Link = string.IsNullOrEmpty(txtLinkUp.Text.Trim()) ? FileName : txtLinkUp.Text.Trim();
            sdata.ImageWidth = width;
            sdata.ImageHeight = height;
            sdata.IsVisible = chkVisibleUp.Checked;
            if (idup > 0) sdata.Update(idup);

            resetup();
            updatePanel.Visible = false;
            viewPanel.Visible = true;
            BindData();
            panelMessage.Visible = true;

        }
        catch (Exception ex)
        {
            ShowError("Update Error: " + ex.Message);
        }
    }

    protected void ddlPageSize_SelectedIndexChanged(object sender, EventArgs e)
    {
        PageSize = int.Parse(ddlPageSize.SelectedValue);
        CurrentPage = 1;
        BindData();
    }

    protected void rptPages_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        CurrentPage = int.Parse(e.CommandArgument.ToString());
        BindData();
    }

    protected void btnPrev_Click(object sender, EventArgs e)
    {
        if (CurrentPage > 1)
        {
            CurrentPage--;
            BindData();
        }
    }

    protected void btnNext_Click(object sender, EventArgs e)
    {
        CurrentPage++;
        BindData();
    }

    private void resetup()
    {
        chkVisibleUp.Checked = false;
        txtLinkUp.Text = "";
        //txtOfferUp.Text = "";
        //txtAboutOfferUp.Text = "";
    }
    protected void btnCancel_Click(object sender, EventArgs e)
    {
        resetup();
        updatePanel.Visible = false;
        viewPanel.Visible = true;
    }
    protected void btnDelete_Click(object sender, EventArgs e)
    {
        try
        {
            for (int i = 0; i < rpSilder.Items.Count; i++)
            {
                CheckBox chk = (CheckBox)rpSilder.Items[i].FindControl("sliderid");
                bool isChecked = chk != null && chk.Checked;
                if (!isChecked && chk != null)
                {
                    isChecked = !string.IsNullOrEmpty(Request.Form[chk.UniqueID]);
                }
                if (isChecked)
                {
                    int id;
                    if (int.TryParse(chk.Text, out id))
                    {
                        SliderData sdata = new SliderData();
                        sdata.DeleteById(id);
                    }
                }
            }
            SearchText = "";
            txtSearch.Text = "";
            Response.Redirect("GerateQuareCode.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
        }
        catch (Exception ex)
        {
            ShowError("Delete Error: " + ex.Message);
        }
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        SearchText = txtSearch.Text.Trim();
        CurrentPage = 1;
        BindData();
    }

    protected void btnClearSearch_Click(object sender, EventArgs e)
    {
        txtSearch.Text = "";
        SearchText = "";
        CurrentPage = 1;
        BindData();
    }

    private void ShowError(string msg)
    {
        string js = "alert('" + msg.Replace("'", "\\'").Replace("\r", " ").Replace("\n", " ") + "');";
        ClientScript.RegisterStartupScript(this.GetType(), "apperror", js, true);
    }

    private void ShowMessage(string msg)
    {
        string safeMessage = msg.Replace("\\", "\\\\").Replace("'", "\\'").Replace("\r", " ").Replace("\n", " ");
        ClientScript.RegisterStartupScript(GetType(), "qrregenerated", "alert('" + safeMessage + "');", true);
    }

    private string SanitizeFileName(string name)
    {
        if (string.IsNullOrEmpty(name)) return "";
        name = name.Trim();
        name = name.Replace("..", "");
        char[] invalid = { '/', '\\', ':', '*', '?', '"', '<', '>', '|' };
        foreach (char c in invalid)
            name = name.Replace(c.ToString(), "");
        return name.Trim();
    }
    protected void btnCloseMessage_Click(object sender, EventArgs e)
    {
        panelMessage.Visible = false;
        panel1.Visible = false;
    }
}
