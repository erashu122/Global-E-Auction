using iTextSharp.text;
using NLog;
using System;
using System.Collections.Generic;
using System.Data.Linq;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;


public partial class clsAuctionBid
{
    AuctionDataClassesDataContext db;
    public static List<clsAuctionBid> GetList
    {
        get
        {
            AuctionDataClassesDataContext sdb = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
            List<clsAuctionBid> _lst = sdb.clsAuctionBids.Where(c => c.Delete.Value == 0).ToList();
            return _lst;
        }
    }
    public void insert_Data()
    {
        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        //_ActiveUser = AppDetails.GetActiveUser();
        //_UserSystem = SystemDetails.GetUser_IP();
        _CreationDate = SystemDetails.IndiaNow;
        _ModificationDate = SystemDetails.IndiaNow;
        _Delete = 0;
        db.clsAuctionBids.InsertOnSubmit(this);
        db.SubmitChanges();
    }
    public static void insert_BulkData(List<clsAuctionBid> data)
    {
        //string ActiveUser = AppDetails.GetActiveUser();
        //string UserSys = SystemDetails.GetUser_IP();
        AuctionDataClassesDataContext sdb = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        data.ForEach(c =>
        {
            //c.ActiveUser = ActiveUser;
            //c.UserSystem = UserSys;
            c.CreationDate = SystemDetails.IndiaNow;
            c.ModificationDate = SystemDetails.IndiaNow;
            c.Delete = 0;
        });
        sdb.clsAuctionBids.InsertAllOnSubmit(data);
        sdb.SubmitChanges();
    }
    public void delete_Data()
    {
        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        clsAuctionBid obj = db.clsAuctionBids.Single(c => c.ID == ID);
        obj.ActiveUser = AppDetails.GetActiveUser();
        obj.UserSystem = SystemDetails.GetUser_IP();
        obj.Delete = 1;
        obj.ModificationDate = SystemDetails.IndiaNow;
        db.SubmitChanges();
        db.Refresh(RefreshMode.OverwriteCurrentValues, obj);
    }
    public void update_Data()
    {
        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        clsAuctionBid obj = db.clsAuctionBids.Single(c => c.ID == ID);
        obj.ActiveUser = AppDetails.GetActiveUser();
        obj.EventID = _EventID;
        obj.SubEventId = _SubEventId;
        obj.UserId = _UserId;
        obj.EndDate = _EndDate;
        obj.EndTime = _EndTime;
        obj.ExpendedTime = _ExpendedTime;
        obj.UserSystem = SystemDetails.GetUser_IP();
        obj.ModificationDate = SystemDetails.IndiaNow;
        db.SubmitChanges();
        db.Refresh(RefreshMode.OverwriteCurrentValues, obj);
    }
}
public partial class clsAutoBid
{
    AuctionDataClassesDataContext db;
    static List<clsEvent> events;
    static List<clsSubEvent> subEvents;
    static List<clsLogin> users;
    static clsAutoBid()
    {
        events = clsEvent.GetList;
        subEvents = clsSubEvent.GetList;
        users = clsLogin.GetList;
    }
    public string SubEventNo
    {
        set { }
        get
        {
            clsSubEvent e = subEvents.Find(c => c.ID == _SubEventID);
            if (e == null)
            {
                subEvents = clsSubEvent.GetList;
                e = subEvents.Find(c => c.ID == _SubEventID);
                if (e == null)
                    return "";
                else
                    return e.SubEventNo;
            }
            else
                return e.SubEventNo;
        }
    }
    public string Quantity
    {
        set { }
        get
        {
            clsSubEvent e = subEvents.Find(c => c.ID == _SubEventID);
            if (e == null)
            {
                subEvents = clsSubEvent.GetList;
                e = subEvents.Find(c => c.ID == _SubEventID);
                if (e == null)
                    return "";
                else
                    return e.Quantity + e.Unit;
            }
            else
                return e.Quantity + e.Unit;
        }
    }
    public string Qty
    {
        set { }
        get
        {
            clsSubEvent e = subEvents.Find(c => c.ID == _SubEventID);
            if (e == null)
            {
                subEvents = clsSubEvent.GetList;
                e = subEvents.Find(c => c.ID == _SubEventID);
                if (e == null)
                    return "";
                else
                    return e.Quantity;
            }
            else
                return e.Quantity;
        }
    }
    public string EventName
    {
        get
        {
            clsEvent e = events.Find(c => c.ID == _EventID);
            if (e == null)
            {
                events = clsEvent.GetList;
                e = events.Find(c => c.ID == _EventID);
                if (e == null)
                    return "";
                else
                    return e.AuctionName;
            }
            else
                return e.AuctionName;
        }
    }
    public string SubEventName
    {
        get
        {
            clsSubEvent e = subEvents.Find(c => c.ID == _SubEventID);
            if (e == null)
            {
                subEvents = clsSubEvent.GetList;
                e = subEvents.Find(c => c.ID == _SubEventID);
                if (e == null)
                    return "";
                else
                    return e.SubLotName;
            }
            else
                return e.SubLotName;
        }
    }
    public string Specifications
    {
        get
        {
            clsSubEvent e = subEvents.Find(c => c.ID == _SubEventID);
            if (e == null)
            {
                subEvents = clsSubEvent.GetList;
                e = subEvents.Find(c => c.ID == _SubEventID);
                if (e == null)
                    return "";
                else
                    return e.Specifications;
            }
            else
                return e.Specifications;
        }
    }
    public string UserName
    {
        get
        {
            clsLogin e = users.Find(c => c.UserId == _Userid);
            if (e == null)
            {
                users = clsLogin.GetList;
                e = users.Find(c => c.UserId == _Userid);
                if (e == null)
                    return "";
                else
                    return e.UserName;
            }
            else
                return e.UserName;
        }
    }
    public DateTime BidDateTime 
    {
        get { return _BidDate.Value + _BidTime.Value; }
    }
    public static List<clsAutoBid> GetList
    {
        get
        {
            AuctionDataClassesDataContext sdb = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
            List<clsAutoBid> lst = sdb.clsAutoBids.Where(c => c.Delete == 0).ToList();
            foreach (var bid in lst)
            {
                bid.Amount = clsCrypto.Decrypt(bid.Amount); // Call your decryption function
            }
            return lst;
        }
    }
    public static List<clsAutoBid> GetautoBidsbyId(long id)
    {
        using (AuctionDataClassesDataContext sdb = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString))
        {
            List<clsAutoBid> bids = sdb.clsAutoBids
                                      .Where(c => c.EventID == id && c.Delete.Value == 0).ToList();

            foreach (var bid in bids)
            {
                bid.Amount = clsCrypto.Decrypt(bid.Amount); // Call your decryption function
            }

            return bids;
        }
    }

    public void insert_Data()
    {
        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        _ActiveUser = _Userid.Value.ToString();
        _CreationDate = SystemDetails.IndiaNow;
        _ModificationDate = SystemDetails.IndiaNow;
        _Delete = 0;
        db.clsAutoBids.InsertOnSubmit(this);
        db.SubmitChanges();
    }
    public void update_Data()
    {
        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        clsAutoBid obj = db.clsAutoBids.Single(c => c.ID == _ID);
        obj.EventID = _EventID;
        obj.SubEventID = _SubEventID;
        obj.Userid = _Userid;
        obj.Amount = _Amount;
        obj.BidDate = _BidDate;
        obj.BidTime = _BidTime;
        obj.BidStatus = _BidStatus;
        obj.Failed = _Failed;
        obj.ActiveUser = _ActiveUser;
        obj.UserSystem = _UserSystem;
        obj.ModificationDate = SystemDetails.IndiaNow;
        db.SubmitChanges();
        db.Refresh(System.Data.Linq.RefreshMode.OverwriteCurrentValues, obj);
    }
    public void delete_Data()
    {
        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        clsAutoBid obj = db.clsAutoBids.Single(c => c.ID == _ID);
        obj.Delete = 1;
        obj.ActiveUser = _ActiveUser;
        obj.UserSystem = _UserSystem;
        obj.ModificationDate = SystemDetails.IndiaNow;
        db.SubmitChanges();
        db.Refresh(System.Data.Linq.RefreshMode.OverwriteCurrentValues, obj);
    }
}
public partial class clsArticle
{
    
    AuctionDataClassesDataContext db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
    public static List<clsArticle> GetList
    {
        get
        {
            AuctionDataClassesDataContext sdb = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
            var data = sdb.clsArticles.Where(x => (x.Delete ?? false) == false).ToList();
            return data;
        }
    }
    public void Insert_Data(clsArticle obj)
    {
        obj.Delete = false;
        obj.CreateDate = DateTime.Now;
        obj.CreatedBy = AppDetails.GetActiveUser();
        obj.SystemInfo = SystemDetails.GetUser_IP();
        db.clsArticles.InsertOnSubmit(obj);

        db.SubmitChanges();
    }
    public void Update_Data(clsArticle obj)
    {
        var data = db.clsArticles.Where(x => x.Id == obj.Id).FirstOrDefault();
        if (data != null)
        {
            data.Title = SanitizeInput.SanitizeText(obj.Title);
            data.Subtitle = SanitizeInput.SanitizeText(obj.Subtitle);
            data.Description = SanitizeInput.SanitizeText(obj.Description);
            data.WriteUpDate = obj.WriteUpDate;
            data.Author = obj.Author;
            data.ContentType = SanitizeInput.SanitizeText(obj.ContentType);
            data.RefImages = obj.RefImages;
            data.RefLink = obj.RefLink;
            data.UpdatedBy = AppDetails.GetActiveUser();
            data.ModifyDate = DateTime.Now;
            data.SystemInfo = SystemDetails.GetUser_IP();
            data.Delete = false;
            db.clsArticles.GetModifiedMembers(data);
            db.SubmitChanges();
        }
    }

    public void Delete_Data(int Id)
    {
        var data = db.clsArticles.Where(x => x.Id == Id).FirstOrDefault();
        if (data != null)
        {
            data.Delete = true;
            db.clsArticles.GetModifiedMembers(data);
            db.SubmitChanges();
        }
    }
}

public partial class clsBid
{
    static List<clsEvent> events;
    static List<clsSubEvent> subEvents;
    static List<clsLogin> users;
    static List<clsRegister> registers;
    static clsBid()
    {
        events = clsEvent.GetListAll;
        subEvents = clsSubEvent.GetListAll;
        users = clsLogin.GetListAll;
        registers = clsRegister.GetListAll;
    }
    public string EventNo
    {
        set { }
        get
        {
            clsEvent e = events.Find(c => c.ID == _EventID);
            if (e == null)
            {
                events = clsEvent.GetList;
                e = events.Find(c => c.ID == _EventID);
                if (e == null)
                    return "";
                else
                    return e.EventNo;
            }
            else
                return e.EventNo;
    }
    }
    public string Quantity
    {
        set { }
        get {
            clsSubEvent e = subEvents.Find(c => c.ID == _SubEventID);
            if (e == null)
            {
                subEvents = clsSubEvent.GetList;
                e = subEvents.Find(c => c.ID == _SubEventID);
                if (e == null)
                    return "";
                else
                    return e.Quantity;
            }
            else
                return e.Quantity;
        }
    }

    public string SerialNo
    {
        set { }
        get
        {
            clsSubEvent e = subEvents.Find(c => c.ID == _SubEventID);
            if (e == null)
            {
                subEvents = clsSubEvent.GetList;
                e = subEvents.Find(c => c.ID == _SubEventID);
                if (e == null)
                    return "";
                else
                    return e.SerialNo.ToString();
            }
            else
                return e.SerialNo.ToString();
        }
    }
    public string StartAmt
    {
        set { }
        get
        {
            clsSubEvent e = subEvents.Find(c => c.ID == _SubEventID);
            if (e == null)
            {
                subEvents = clsSubEvent.GetList;
                e = subEvents.Find(c => c.ID == _SubEventID);
                if (e == null)
                    return "";
                else
                    return e.StartValuestr;
            }
            else
                return e.StartValuestr;
        }
    }
    public string SubEventNo
    {
        set { }
        get
        {
            clsSubEvent e = subEvents.Find(c => c.ID == _SubEventID);
            if (e == null)
            {
                subEvents = clsSubEvent.GetList;
                e = subEvents.Find(c => c.ID == _SubEventID); if (e == null)
                    return "";
                else
                    return e.SubEventNo;
            }
            else
                return e.SubEventNo;
        }
    }
    public string EventName
    {
        set{}
        get
        {
            clsEvent e = events.Find(c => c.ID == _EventID);
            if (e == null)
            {
                events = clsEvent.GetList;
                e = events.Find(c => c.ID == _EventID);
                if (e == null)
                    return "";
                else
                    return e.AuctionName;
            }
            else
                return e.AuctionName;
        }
    }
    public string SubEventName
    {
        set{}
        get
        {
            clsSubEvent e = subEvents.Find(c => c.ID == _SubEventID);
            if (e == null)
            {
                subEvents = clsSubEvent.GetList;
                e = subEvents.Find(c => c.ID == _SubEventID);
                if (e == null)
                    return "";
                else
                    return e.SubLotName;
            }
            else
                return e.SubLotName;
        }
    }
    public string Specifications
    { set { }
    get {
            clsSubEvent e = subEvents.Find(c => c.ID == _SubEventID);
            if (e == null)
            {
                subEvents = clsSubEvent.GetList;
                e = subEvents.Find(c => c.ID == _SubEventID); if (e == null)
                    return "";
                else
                    return e.Specifications;
            }
            else
                return e.Specifications;
        }
    }
    public string UserName
    {
        set { }
        get
        {
            clsLogin e = users.Find(c => c.UserId == _UserId);
            if (e == null)
            {
                users = clsLogin.GetList;
                e = users.Find(c => c.UserId == _UserId);
                if (e == null)
                    return "";
                else
                    return e.UserName;
            }
            else
                return e.UserName;
        }
    }
    public string MobileNo
    {
        set { }
        get
        {
            clsRegister e = registers.Find(c => c.UserID == _UserId);
            if (e == null)
            {
                registers = clsRegister.GetList;
                e = registers.Find(c => c.UserID == _UserId);
                if (e == null)
                    return "";
                else
                    return e.CellNumber;
            }
            else
                return e.CellNumber;
        }
    }
    public DateTime BidDateTime
    {
        get { return _BidDate.Value + _BidTime.Value; }
    }
    private static readonly Dictionary<string, string> decryptedCache = new Dictionary<string, string>();
    private static readonly object cacheLock = new object();

    private static string GetDecrypted(string encrypted)
    {
        string decrypted;

        lock (cacheLock)
        {
            if (decryptedCache.TryGetValue(encrypted, out decrypted))
                return decrypted;

            decrypted = clsCrypto.Decrypt(encrypted);
            decryptedCache[encrypted] = decrypted;
        }

        return decrypted;
    }

    AuctionDataClassesDataContext db;
    public static List<clsBid> GetList
    {
        get
        {
            AuctionDataClassesDataContext sdb = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
            List<clsBid> bids = sdb.clsBids.Where(c => c.Delete == 0).ToList();
            System.Threading.Tasks.Parallel.ForEach(bids, bid =>
            {
                bid.SetDecryptedAmount(GetDecrypted(bid.Amount));
            });
            return bids;
        }
    }
    public static List<clsBid> GetBidsbyId(long id)
    {
        using (AuctionDataClassesDataContext sdb = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString))
        {
            List<clsBid> bids = sdb.clsBids
                                      .Where(c => c.EventID == id && c.Delete.Value == 0).ToList();

            System.Threading.Tasks.Parallel.ForEach(bids, bid =>
            {
                bid.SetDecryptedAmount(GetDecrypted(bid.Amount));
            });

            return bids;
        }
    }
    public static List<clsBid> GetListAll
    {
        get
        {
            AuctionDataClassesDataContext sdb = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
            List<clsBid> bids = sdb.clsBids.ToList();
            foreach (var bid in bids)
            {
                bid.Amount = clsCrypto.Decrypt(bid.Amount); // Call your decryption function
            }
            return bids;
        }
    }
    public void insert_Data()
    {
        db=new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        _ActiveUser = _UserId.Value.ToString();
        //_UserSystem = SystemDetails.GetUser_IP();
        _CreationDate = SystemDetails.IndiaNow;
        _ModificationDate = SystemDetails.IndiaNow;
        _Delete = 0;
        db.clsBids.InsertOnSubmit(this);
        db.SubmitChanges();
            
    }
    public void update_Data()
    {
        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        clsBid obj = db.clsBids.Single(c => c.ID == _ID);
        obj.EventID = _EventID;
        obj.SubEventID = _SubEventID;
        obj.UserId = _UserId;
        obj.Amount = _Amount;
        obj.BidDate = _BidDate;
        obj.BidTime = _BidTime;
        obj.BidStatus = _BidStatus;
        obj.Failed = _Failed;
        obj.ActiveUser = _ActiveUser;
        obj.UserSystem = _UserSystem;
        obj.ModificationDate = SystemDetails.IndiaNow;
        db.SubmitChanges();
        db.Refresh(RefreshMode.OverwriteCurrentValues, obj);
    }
    public void delete_Data()
    {
        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        clsBid obj = db.clsBids.Single(c => c.ID == _ID);
        obj.Delete = 1;
        obj.ActiveUser = _ActiveUser;
        obj.UserSystem = _UserSystem;
        obj.ModificationDate = SystemDetails.IndiaNow;
        db.SubmitChanges();
        db.Refresh(RefreshMode.OverwriteCurrentValues, obj);
    }
}
public partial class clsCertificate
{
    AuctionDataClassesDataContext db;
    public static List<clsCertificate> GetList
    {
        get
        {
            AuctionDataClassesDataContext sdb = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
            List<clsCertificate> lst = sdb.clsCertificates.Where(c => c.Delete == 0).ToList();
            return lst;
        }
    }
    public void insert_Data()
    {
        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        _ActiveUser = AppDetails.GetActiveUser();
        _UserSystem = SystemDetails.GetUser_IP();
        _CreationDate = SystemDetails.IndiaNow;
        _ModificationDate = SystemDetails.IndiaNow;
        _Delete = 0;
        db.clsCertificates.InsertOnSubmit(this);
        db.SubmitChanges();
    }
    public void update_Data()
    {
        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        clsCertificate obj = db.clsCertificates.Single(c => c.ID == _ID);

        obj.UserId = _UserId;
        obj.Alias = _Alias;
        obj.CertificatePath = _CertificatePath;
        obj.Type = _Type;
        obj.Expiry = _Expiry;
        obj.ActiveUser = _ActiveUser;
        obj.UserSystem = _UserSystem;
        obj.ModificationDate = SystemDetails.IndiaNow;
        db.SubmitChanges();
        db.Refresh(RefreshMode.OverwriteCurrentValues, obj);
    }
    public void delete_Data() {
        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        clsCertificate obj = db.clsCertificates.Single(c => c.ID == _ID);
        obj.Delete = 1;
        obj.ActiveUser = _ActiveUser;
        obj.UserSystem = _UserSystem;
        obj.ModificationDate = SystemDetails.IndiaNow;
        db.SubmitChanges();
        db.Refresh(RefreshMode.OverwriteCurrentValues, obj);
    }

}
public partial class clsDocDownloader 
{
    AuctionDataClassesDataContext db;
    static List<clsEvent> events;
    static clsDocDownloader()
    { events = clsEvent.GetList; }
    public string EventName
    {
        set { }
        get
        {
            clsEvent e = events.Find(c => c.ID == _EventId);
            if (e == null)
            {
                events = clsEvent.GetList;
                e = events.Find(c => c.ID == _EventId);
                if (e == null)
                    return "";
                else
                    return e.AuctionName;
            }
            else
                return e.AuctionName;
        }
    }
    public static List<clsDocDownloader> GetList {
        get {
            AuctionDataClassesDataContext sdb = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
            List<clsDocDownloader> lst = sdb.clsDocDownloaders.Where(c => c.Delete == 0).ToList();
            return lst;
        }
    }
    public void insert_Data()
    {
        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        _ActiveUser = AppDetails.GetActiveUser();
        _UserSystem = SystemDetails.GetUser_IP();
        _CreationDate = SystemDetails.IndiaNow;
        _ModificationDate = SystemDetails.IndiaNow;
        _Delete = 0;
        
        db.clsDocDownloaders.InsertOnSubmit(this);
        db.SubmitChanges();
    }
    public void delete_Data()
    {
        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        clsDocDownloader obj = db.clsDocDownloaders.Single(c => c.id == _id);
        obj.Delete = 1;
        obj.ActiveUser = AppDetails.GetActiveUser();
        obj.UserSystem = SystemDetails.GetUser_IP();
        obj.ModificationDate = SystemDetails.IndiaNow;
        db.SubmitChanges();
        db.Refresh(RefreshMode.OverwriteCurrentValues, obj);
    }

}
public class DocumentUpload
{
    public static List<string> GetList
    {
        get
        {
            List<string> docs = new List<string>();
            docs.Add(Stamp);
            docs.Add(Sign);
            docs.Add(Letter_Head);
            docs.Add(Pan_No);
            docs.Add(GST_No);
            docs.Add(Aadhar_No);
            docs.Add(Metal_Scrap);
            docs.Add(Waste_Paper);
            docs.Add(Cut_Tyres);
            docs.Add(Petroleum_Products_MOEF);
            docs.Add(Plastic_Scrap_MOEF);
            docs.Add(E_Waste_MOEF);
            docs.Add(Glass_MOEF);
            docs.Add(Lead_MOEF);
            docs.Add(Zinc_MOEF);
            docs.Add(Marble);
            docs.Add(Liquor);
            docs.Add(Used_Clothes);
            docs.Add(PE_Safety);
            docs.Add(Pesticides);
            docs.Add(Old_Generator);
            docs.Add(Petroleum_Products_SPCB);
            docs.Add(Chemical);
            docs.Add(Food_Items);
            docs.Add(Misc_1);
            docs.Add(Misc_2);
            docs.Add(Lead_SPCB);
            docs.Add(Zinc_SPCB);
            docs.Add(Tyrecord);
            docs.Add(Plastic_Scrap_SPCB);
            docs.Add(Plastic_Scrap_Recycler);
            docs.Add(E_Waste_SPCB);
            docs.Add(Wireless_Plan);
            docs.Add(Batteries);
            docs.Add(All);
            docs.Add(Decontamination);
            docs.Add(FSSAI_Certificate);
            docs.Add(Reqd_Doc_1);
            docs.Add(Reqd_Doc_2);
            docs.Add(Reqd_Doc_3);
            docs.Add(BSIyr);
            docs.Add(BSIIyr);
            docs.Add(BSIIIyr);
            docs.Add(KYC_Form);
            docs.Add(PLIyr);
            docs.Add(PLIIyr);
            docs.Add(PLIIIyr);
            docs.Add(Company_Profile);
            docs.Add(Any_Other_Document);
            return docs.OrderBy(c => c).ToList();
        }
    }
    public static string Stamp { get { return "Stamp"; } }
    public static string Sign { get { return "Sign"; } }
    public static string Letter_Head { get { return "Letter Head"; } }
    public static string Pan_No { get { return "PAN No"; } }
    public static string GST_No { get { return "GST No"; } }
    public static string Aadhar_No { get { return "Aadhar No"; } }
    public static string Metal_Scrap { get { return "Metal Scrap (SPCB / CPCB)"; } }
    public static string Waste_Paper { get { return "Waste Paper(SPCB / CPCB)"; } }
    public static string Cut_Tyres { get { return "Cut Tyres (MOEF & DGFT License )"; } }
    public static string Petroleum_Products_MOEF { get { return "Petroleum Products (MOEF/Actual User)"; } }
    public static string Plastic_Scrap_MOEF { get { return "Plastic Scrap (MOEF & Special Import License)"; } }
    public static string E_Waste_MOEF { get { return "E- Waste (MOEF)/ CPCB, SPCB"; } }
    public static string Glass_MOEF { get { return "MOEF (Glass)"; } }
    public static string Lead_MOEF { get { return "MOEF (Lead)"; } }
    public static string Zinc_MOEF { get { return "MOEF (Zinc)"; } }
    public static string Marble { get { return "Marble (DGFT License)"; } }
    public static string Liquor { get { return "Liquor"; } }
    public static string KYC_Form { get { return "KYC Form"; } }
    public static string Used_Clothes { get { return "Used Clothes (DGFT/ Actual User)"; } }
    public static string PE_Safety { get { return "Petroleum and Explosives Safety Organisation"; } }
    public static string Pesticides { get { return "Pesticides (Central Insecticide Board)"; } }
    public static string Old_Generator { get { return "Old Generator"; } }
    public static string Petroleum_Products_SPCB { get { return "Petroleum Products (SPCB)"; } }
    public static string Chemical { get { return "Chemical"; } }
    public static string Any_Other_Document { get { return "Any Other Document"; } }
    public static string Company_Profile { get { return "Company Profile"; } }
    public static string Food_Items { get { return "Food Items"; } }
    public static string Misc_1 { get { return "Miscellenous 1"; } }
    public static string Misc_2 { get { return "Miscellenous 2"; } }
    public static string Lead_SPCB { get { return "SPCB (Lead)"; } }
    public static string Zinc_SPCB { get { return "SPCB (Zinc)"; } }
    public static string Tyrecord { get { return "Actual User (Tyrecord Fabrics)"; } }
    public static string Plastic_Scrap_SPCB{ get { return "Plastic Scrap (SPCB / CPCB)"; } }
    public static string Plastic_Scrap_Recycler { get { return "Plastic Scrap Recycler (SPCB / CPCB)"; } }
    public static string E_Waste_SPCB { get { return "E- Waste (CPCB, SPCB)"; } }
    public static string Wireless_Plan { get { return "Wireless Planning & Coordination"; } }
    public static string Batteries { get { return "Batteries - SPCB/ CPCB"; } }
    public static string All { get { return "All"; } }
    public static string Decontamination { get { return "SPCB/Decontamination"; } }
    public static string FSSAI_Certificate { get { return "FSSAI Registration Certificate"; } }
    public static string Reqd_Doc_1 { get { return "Required Document1"; } }
    public static string Reqd_Doc_2 { get { return "Required Document 2"; } }
    public static string Reqd_Doc_3 { get { return "Required Document 3"; } }
    public static string BSIyr { get { return "Balance Sheet Last Year"; } }
    public static string BSIIyr { get { return "Balance Sheet 2nd Last Year"; } }
    public static string BSIIIyr { get { return "Balance Sheet 3rd Last Year"; } }
    public static string PLIyr { get { return "Profit & Loss Account Last Year"; } }
    public static string PLIIyr { get { return "Profit & Loss Account 2nd Last Year"; } }
    public static string PLIIIyr { get { return "Profit & Loss 3rd Last Year"; } }
}
public partial class clsDocument 
{
    
    AuctionDataClassesDataContext db;
    public static List<clsDocument> GetList {
        get
        {
            AuctionDataClassesDataContext sdb = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
            List<clsDocument> lst = sdb.clsDocuments.Where(c => c.Delete == 0).ToList();
            return lst;
        }
    }
    public void insert_Data()
    {
        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        _ActiveUser = AppDetails.GetActiveUser();
        _UserSystem = SystemDetails.GetUser_IP();
        _CreationDate = SystemDetails.IndiaNow;
        _ModificationDate = SystemDetails.IndiaNow;
        _Delete = 0;
        db.clsDocuments.InsertOnSubmit(this);
        db.SubmitChanges();
    }
    public void delete_Data()
    {
        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        clsDocument obj = db.clsDocuments.Single(c => c.ID == _ID);
        obj.ActiveUser = AppDetails.GetActiveUser();
        obj.UserSystem = SystemDetails.GetUser_IP();
        obj.ModificationDate = SystemDetails.IndiaNow;
        obj.Delete = 1;
        db.SubmitChanges();
        db.Refresh(RefreshMode.OverwriteCurrentValues, obj);
    }
    public void update_Data()
    {
        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        clsDocument obj = db.clsDocuments.Single(c => c.ID == _ID);
        obj.ActiveUser = AppDetails.GetActiveUser();
        obj.EventId = _EventId;
        obj.Link = _Link;
        obj.NameOfDocument = SanitizeInput.SanitizeText(_NameOfDocument);
        obj.UserSystem = SystemDetails.GetUser_IP();
        obj.ModificationDate = SystemDetails.IndiaNow;
        obj.Delete = _Delete;
        obj.status = _status;
            obj.feedback = _feedback;
        db.SubmitChanges();
        db.Refresh(RefreshMode.OverwriteCurrentValues, obj);
    }
}
public partial class clsEvent 
{
    
    public DateTime Start
    {
        get { return _StartDate.Value + _StartTime.Value; }
    }
    public DateTime ResultStart
    {
        get { return _ResultDateStart.Value + _ResultTimeStart.Value; }
    }
    public DateTime ResultEnd
    {
        get { return _ResultDateEnd.Value + _ResultTimeEnd.Value; }
    }
    public string EventName { get { return _EventNo + "-" + _EventName; } }
    public DateTime End
    {
        get { return _EndDate.Value + _EndTime.Value; }
    }
    AuctionDataClassesDataContext db;
    public static List<clsEvent> GetList 
    {
        get { return LoadEvents(false); }
    }

    public static List<clsEvent> GetActiveList()
    {
        return LoadEvents(true);
    }

    private static List<clsEvent> LoadEvents(bool activeOnly)
    {
        using (var context = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString))
        {
            var events = context.clsEvents.Where(c => c.Delete == 0);
            if (activeOnly)
                events = events.Where(c => c.Is_Active == true);
            if (AppDetails.GetUserType().ToLower() == "client")
            {
                long userid = Convert.ToInt64(AppDetails.GetActiveUser());
                events = events.Where(c => c.CreatedBy == userid);
            }
            return events.ToList();
        }
    }
    public static clsEvent GeteventsbyId(long id)
    {
        using (AuctionDataClassesDataContext sdb = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString))
        {
            clsEvent evt = sdb.clsEvents
                                      .FirstOrDefault(c => c.ID == id && c.Delete.Value == 0);
            return evt;

            
        }
    }
    public static List<clsEvent> GetListAll { get
        {
            AuctionDataClassesDataContext sdb = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
            List<clsEvent> lst = sdb.clsEvents.ToList();
            if (AppDetails.GetUserType().ToLower() == "client")
            {
                long userid = Convert.ToInt64(AppDetails.GetActiveUser());
                lst = lst.FindAll(c => c.CreatedBy == userid);
            }
            return lst;
        }
    }

    public string GenerateEventNo()
    {
        long num = 0;
        if (GetList.Count > 0)
            num = GetList.Max(c => Convert.ToInt64(c.EventNo));
        num += 1;
        return num.ToString("000000");
    }
    public void insert_Data()
    {
        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        _ActiveUser = AppDetails.GetActiveUser();
        _UserSystem = SystemDetails.GetUser_IP();
        _CreationDate = SystemDetails.IndiaNow;
        _ModificationDate = SystemDetails.IndiaNow;
        _Delete = 0;
        _Is_Active = false;
        _Approved_By = "";
        _CreatedBy = Convert.ToInt64(AppDetails.GetActiveUser());
        _EventNo = GenerateEventNo();
        db.clsEvents.InsertOnSubmit(this);
        db.SubmitChanges();
    }
    public void update_Data()
    {
        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        clsEvent obj = db.clsEvents.Single(c => c.ID == ID);
        obj.ActiveUser = _ActiveUser;
        obj.Address = SanitizeInput.SanitizeText(_Address);
        obj.Details = SanitizeInput.SanitizeText(_Details);
        obj.EndDate = _EndDate;
        obj.EndTime = _EndTime;
        obj.AuctionSubType = SanitizeInput.SanitizeText(_AuctionSubType);
        obj.EventTitle = _EventTitle;
        obj.MaterialInspectionEndDate = _MaterialInspectionEndDate;
        obj.MaterialInspectionStartDate = _MaterialInspectionStartDate;
        obj.AuctionName = SanitizeInput.SanitizeText(_EventName);
        obj.EventType = SanitizeInput.SanitizeText(_EventType);
        obj.InspectionDate = _InspectionDate;
        obj.Encrypted = _Encrypted;
        obj.LotCount = _LotCount;
        obj.Currency = _Currency;
        obj.ShowStatus = _ShowStatus;
        obj.Onbehalf = _Onbehalf;
        obj.DocDownload = _DocDownload;
        obj.FlagMsg = _FlagMsg;
        obj.TnC = _TnC;
        obj.StartDate = _StartDate;
        obj.StartTime = _StartTime;
        obj.TimeExtension = _TimeExtension;
        obj.UserSystem = _UserSystem;
        obj.AutoExtension = _AutoExtension;
        obj.ModificationDate = SystemDetails.IndiaNow;
        obj.ResultDateEnd = _ResultDateEnd;
        obj.ResultDateStart = _ResultDateStart;
        obj.ResultTimeEnd = _ResultTimeEnd;
        obj.ResultTimeStart = _ResultTimeStart;
        obj.Is_Active = _Is_Active;
        obj.Approved_By = "";
        obj.Approval_Message = "";
        db.SubmitChanges();
        db.Refresh(RefreshMode.OverwriteCurrentValues, obj);
    }
    public void Approve_Data()
    {
        using (var context = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString))
        {
            clsEvent obj = context.clsEvents.Single(c => c.ID == ID);
            obj.Is_Active = _Is_Active;
            obj.Approved_By = _Approved_By;
            obj.Approval_Message = _Approval_Message;
            obj.Approval_Date = _Approval_Date;
            context.SubmitChanges();
        }
    }
    public void delete_Data()
    {
        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        clsEvent obj = db.clsEvents.Single(c => c.ID == ID);
        obj.ActiveUser = AppDetails.GetActiveUser();
        obj.UserSystem = SystemDetails.GetUser_IP();
        obj.Delete = 1;
        obj.ModificationDate = SystemDetails.IndiaNow;
        db.SubmitChanges();
        db.Refresh(RefreshMode.OverwriteCurrentValues, obj);
    }
}
public partial class clsEventPermission 
{
    static List<clsEvent> events;
    static List<clsSubEvent> subEvents;
    static List<clsLogin> users;
    static clsEventPermission()
    {
        events = clsEvent.GetList;
        subEvents = clsSubEvent.GetList;
        users = clsLogin.GetList;
    }

    AuctionDataClassesDataContext db;
    public string EventName
    {
        set { }
        get
        {
            clsEvent e = events.Find(c => c.ID == _EventID);
            if (e == null)
            {
                events = clsEvent.GetList;
                e = events.Find(c => c.ID == _EventID);
                if (e == null)
                    return "";
                else
                    return e.AuctionName;
            }
            else
                return e.AuctionName;
        }
    }
    public string SubEventName
    {
        set { }
        get
        {
            clsSubEvent e = subEvents.Find(c => c.ID == _SubEventID);
            if (e == null)
            {
                subEvents = clsSubEvent.GetList;
                e = subEvents.Find(c => c.ID == _SubEventID);
                if (e == null)
                    return "";
                else
                    return e.SubLotName;
            }
            else
                return e.SubLotName;
        }
    }
    public string EventNo
    {
        set { }
        get
        {
            clsEvent e = events.Find(c => c.ID == _EventID);
            if (e == null)
            {
                events = clsEvent.GetList;
                e = events.Find(c => c.ID == _EventID);
                if (e == null)
                    return "";
                else
                    return e.EventNo;
            }
            else
                return e.EventNo;
        }
    }
    public string SubEventNo
    {
        set { }
        get
        {
            clsSubEvent e = subEvents.Find(c => c.ID == _SubEventID);
            if (e == null)
            {
                subEvents = clsSubEvent.GetList;
                e = subEvents.Find(c => c.ID == _SubEventID); if (e == null)
                    return "";
                else
                    return e.SubEventNo;
            }
            else
                return e.SubEventNo;
        }
    }
    public string UserName
    {
        set { }
        get
        {
            clsLogin e = users.Find(c => c.UserId == _n_UserID);
            if (e == null)
            {
                users = clsLogin.GetList;
                e = users.Find(c => c.UserId == _n_UserID);
                if (e == null)
                    return "";
                else
                    return e.UserName;
            }
            else
                return e.UserName;
        }
    }
    public static List<clsEventPermission> GetList
    {
        get
        {
            AuctionDataClassesDataContext sdb = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
            List<clsEventPermission> _lst = sdb.clsEventPermissions.Where(c => c.Delete.Value == 0).ToList();
            return _lst;
        }
    }
    public static List<clsEventPermission> GetPermissionbyId(long id)
    {
        using (AuctionDataClassesDataContext sdb = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString))
        {
            List<clsEventPermission> permissions = sdb.clsEventPermissions
                                      .Where(c => c.EventID == id && c.Delete.Value == 0).ToList();

           

            return permissions;
        }
    }

    public static HashSet<decimal> GetEventIdsForUser(long userId)
    {
        using (var context = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString))
        {
            var ids = context.clsEventPermissions
                .Where(permission => permission.UserID == userId && permission.Delete == 0 && permission.EventID.HasValue)
                .Select(permission => permission.EventID.Value)
                .Distinct()
                .ToList();
            return new HashSet<decimal>(ids);
        }
    }
    public void insert_Data()
    {
        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        _ActiveUser = AppDetails.GetActiveUser();
        _UserSystem = SystemDetails.GetUser_IP();
        _CreationDate = SystemDetails.IndiaNow;
        _ModificationDate = SystemDetails.IndiaNow;
        _Delete = 0;
        db.clsEventPermissions.InsertOnSubmit(this);
        db.SubmitChanges();
    }
    public static void insert_BulkData(List<clsEventPermission> objs)
    {
        string activeuser = AppDetails.GetActiveUser();
        string usersys = SystemDetails.GetUser_IP();
        AuctionDataClassesDataContext sdb = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        objs.ForEach(c =>
        {
            c.ActiveUser = activeuser;
            c.UserSystem = SystemDetails.GetUser_IP();
            c.CreationDate = SystemDetails.IndiaNow;
            c.ModificationDate = SystemDetails.IndiaNow;
            c.Delete = 0;
        });
        sdb.clsEventPermissions.InsertAllOnSubmit(objs);
        sdb.SubmitChanges();
    }
    public void delete_Data()
    {
        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        clsEventPermission obj = db.clsEventPermissions.Single(c => c.ID == _ID);
        db.clsEventPermissions.DeleteOnSubmit(obj);
        db.SubmitChanges();
    }
    public static void delete_EventData(long EventId)
    {
        AuctionDataClassesDataContext sdb = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        List<clsEventPermission> objs = sdb.clsEventPermissions.Where(c => c.EventID == EventId).ToList();
        sdb.clsEventPermissions.DeleteAllOnSubmit(objs);
        sdb.SubmitChanges();
    }
    public static void delete_UserData(long EventId, long userID)
    {
        AuctionDataClassesDataContext sdb = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        List<clsEventPermission> objs = sdb.clsEventPermissions.Where(c => c.UserID == userID && c.EventID == EventId).ToList();
        sdb.clsEventPermissions.DeleteAllOnSubmit(objs);
        sdb.SubmitChanges();
    }
    public static int WithdrawSelected(long eventId, List<decimal> permissionIds)
    {
        const int batchSize = 1000;
        using (var db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString))
        {
            int count = 0;
            for (int offset = 0; offset < permissionIds.Count; offset += batchSize)
            {
                var ids = permissionIds.Skip(offset).Take(batchSize).ToArray();
                var permissions = db.clsEventPermissions
                    .Where(c => c.EventID == eventId && c.Delete == 0 && ids.Contains(c.ID))
                    .ToList();
                db.clsEventPermissions.DeleteAllOnSubmit(permissions);
                count += permissions.Count;
            }
            db.SubmitChanges();
            return count;
        }
    }

    public static void ReplaceForUser(long eventId, long userId, List<clsEventPermission> permissions)
    {
        string activeUser = AppDetails.GetActiveUser();
        string userSystem = SystemDetails.GetUser_IP();
        DateTime now = SystemDetails.IndiaNow;
        foreach (clsEventPermission permission in permissions)
        {
            permission.ActiveUser = activeUser;
            permission.UserSystem = userSystem;
            permission.CreationDate = now;
            permission.ModificationDate = now;
            permission.Delete = 0;
        }

        using (var db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString))
        {
            db.Connection.Open();
            using (var transaction = db.Connection.BeginTransaction(System.Data.IsolationLevel.Serializable))
            {
                db.Transaction = transaction;
                var previous = db.clsEventPermissions
                    .Where(c => c.UserID == userId && c.EventID == eventId).ToList();
                db.clsEventPermissions.DeleteAllOnSubmit(previous);
                db.SubmitChanges();

                db.clsEventPermissions.InsertAllOnSubmit(permissions);
                var request = db.clsTenderRequests
                    .Where(c => c.EventId == eventId && c.Userid == userId && c.Delete == 0)
                    .OrderBy(c => c.ID).FirstOrDefault();
                if (request != null)
                {
                    request.ActiveUser = activeUser;
                    request.UserSystem = userSystem;
                    request.Delete = 1;
                    request.Permit = 1;
                    request.ModificationDate = now;
                }

                db.SubmitChanges();
                transaction.Commit();
            }
        }
    }
    public void update_Data()
    {
        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        clsEventPermission obj = db.clsEventPermissions.Single(c => c.ID == ID);
        obj.ActiveUser = AppDetails.GetActiveUser();
        obj.EventID = _EventID;
        obj.SubEventID = _SubEventID;
        obj.UserID = _n_UserID;
        obj.ReservePrice = _ReservePrice;
        obj.DocDownload = _DocDownload;
        obj.UserSystem = SystemDetails.GetUser_IP();
        obj.ModificationDate = SystemDetails.IndiaNow;
        db.SubmitChanges();
        db.Refresh(RefreshMode.OverwriteCurrentValues, obj);
    }
}
public partial class clsLoginFail
{
    AuctionDataClassesDataContext db;
    public static List<clsLoginFail> GetList
    {
        get
        {
            AuctionDataClassesDataContext sdb = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
            List<clsLoginFail> _lst = sdb.clsLoginFails.ToList();
            return _lst;
        }
    }
    public void insert_Data()
    {
        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        _UserSystem = SystemDetails.GetUser_IP();
        //_UserID = Convert.ToDecimal(AppDetails.GetActiveUser());
        _CreationDate = SystemDetails.IndiaNow;
        _ModificationDate = SystemDetails.IndiaNow;
        db.clsLoginFails.InsertOnSubmit(this);
        db.SubmitChanges();
    }
    public void delete_Data()
    {
        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        //string usersys = SystemDetails.GetUser_IP();
        clsLoginFail obj = clsLoginFail.GetList.Find(c => c.ID == ID);
        if (obj != null)
        {
            db.clsLoginFails.Attach(obj);
            db.clsLoginFails.DeleteOnSubmit(obj);
        }
        db.SubmitChanges();
    }

    public void update_Data()
    {
        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        clsLoginFail obj = db.clsLoginFails.Single(c => c.ID == ID);
        obj.UserID = _UserID;
        obj.Attempt = _Attempt;
        obj.UserSystem = SystemDetails.GetUser_IP();
        obj.ModificationDate = SystemDetails.IndiaNow;
        db.SubmitChanges();
        db.Refresh(RefreshMode.OverwriteCurrentValues, obj);
    }
}
public partial class clsInspectionBid 
{
    AuctionDataClassesDataContext db;
    public static List<clsInspectionBid> GetList
    {
        get
        {
            AuctionDataClassesDataContext sdb = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
            List<clsInspectionBid> _lst = sdb.clsInspectionBids.Where(c => c.Delete.Value == 0).ToList();
            return _lst;
        }
    }
    public void insert_Data()
    {
        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        _ActiveUser = AppDetails.GetActiveUser();
        _UserSystem = SystemDetails.GetUser_IP();
        _CreationDate = SystemDetails.IndiaNow;
        _ModificationDate = SystemDetails.IndiaNow;
        _Delete = 0;
        db.clsInspectionBids.InsertOnSubmit(this);
        db.SubmitChanges();
    }
    public void update_Data()
    {
        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        clsInspectionBid obj = db.clsInspectionBids.Single(c => c.ID == ID);
        obj.ActiveUser = AppDetails.GetActiveUser();
        obj.EventID = _EventID;
        obj.SubEventID = _SubEventID;
        obj.UserId = _UserId;
        obj.Amount = _Amount;
        obj.InspectionTime = _InspectionTime;
        obj.UserSystem = SystemDetails.GetUser_IP();
        obj.ModificationDate = SystemDetails.IndiaNow;
        db.SubmitChanges();
        db.Refresh(RefreshMode.OverwriteCurrentValues, obj);
    }
    public void delete_Data()
    {
        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        clsInspectionBid obj = db.clsInspectionBids.Single(c => c.ID == ID);
        obj.ActiveUser = AppDetails.GetActiveUser();
        obj.UserSystem = SystemDetails.GetUser_IP();
        obj.Delete = 1;
        obj.ModificationDate = SystemDetails.IndiaNow;
        db.SubmitChanges();
        db.Refresh(RefreshMode.OverwriteCurrentValues, obj);
    }

}
public partial class clsLogin 
{
    AuctionDataClassesDataContext db;
    public string Userwithtype
    {
        get { return _UserName + " [" + _UserType + "]"; }
    }
    public static long getNewUserId()
    {
        long maxid = clsLogin.GetList.Max(c => c.UserId).Value;
        maxid++;
        return maxid;
    }
    public static List<clsLogin> GetList
    {
        get
        {
            AuctionDataClassesDataContext sdb = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
            List<clsLogin> _lst = sdb.clsLogins.ToList().FindAll(c => c.Delete.Value == 0);
            return _lst;
        }
    }

    public static List<clsLogin> GetListAll { get
        {
            AuctionDataClassesDataContext sdb = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
            List<clsLogin> _lst = sdb.clsLogins.ToList();
            return _lst;
        }
    }
    public static clsLogin GetbyId(long id)
    {
        using (AuctionDataClassesDataContext sdb = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString))
        {
            clsLogin logins = sdb.clsLogins
                                      .Where(c => c.UserId == id && c.Delete.Value == 0).FirstOrDefault();



            return logins;
        }
    }
    public void insert_Data()
    {
        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        _ActiveUser = AppDetails.GetActiveUser();
        _UserId = getNewUserId();
        _UserSystem = SystemDetails.GetUser_IP();
        _CreationDate = SystemDetails.IndiaNow;
        _ModificationDate = SystemDetails.IndiaNow;
        _Delete = 0;
        db.clsLogins.InsertOnSubmit(this);
        db.SubmitChanges();
    }
    public void delete_Data()
    {
        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        clsLogin obj = db.clsLogins.Single(c => c.ID == ID);
        obj.ActiveUser = AppDetails.GetActiveUser();
        obj.UserSystem = SystemDetails.GetUser_IP();
        obj.Delete = 1;
        obj.ModificationDate = SystemDetails.IndiaNow;
        db.SubmitChanges();
        db.Refresh(RefreshMode.OverwriteCurrentValues, obj);
    }
    public void update_Data()
    {
        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        clsLogin obj = db.clsLogins.Single(c => c.ID == ID);
        obj.ActiveUser = AppDetails.GetActiveUser();
        obj.Block = _Block;
        obj.DefaultPassword = _DefaultPassword;
        obj.EmailID = _EmailID;
        obj.Inactive = _Inactive;
        obj.LoginOnce = _LoginOnce;
        obj.UserType = _UserType;
        obj.Password = _Password;
        obj.PersonName = _PersonName;
        obj.UserName = _UserName;
        obj.UserId = _UserId;
        obj.UserSystem = SystemDetails.GetUser_IP();
        obj.ModificationDate = SystemDetails.IndiaNow;
        db.SubmitChanges();
        db.Refresh(RefreshMode.OverwriteCurrentValues, obj);
    }
}
public partial class clsPwdReset 
{
    AuctionDataClassesDataContext db;
    public string ActiveUser;
    public static List<clsPwdReset> GetList
    {
        get
        {
            AuctionDataClassesDataContext sdb = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
            List<clsPwdReset> _lst = sdb.clsPwdResets.ToList();
            return _lst;
        }
    }
    public void insert_Data()
    {
        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        _UserSystem = SystemDetails.GetUser_IP();
        _CreationDate = SystemDetails.IndiaNow;
        _ModificationDate = SystemDetails.IndiaNow;
        db.clsPwdResets.InsertOnSubmit(this);
        db.SubmitChanges();
    }
    public void delete_Data()
    {
        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        clsPwdReset obj = db.clsPwdResets.Single(c => c.ID == _ID);
        db.clsPwdResets.DeleteOnSubmit(obj);
        db.SubmitChanges();
    }
    public void update_Data()
    {
        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        clsPwdReset obj = db.clsPwdResets.Single(c => c.ID == ID);
        obj.Messgae = _Messgae;
        obj.UserId = _UserId;
        obj.UserSystem = SystemDetails.GetUser_IP();
        obj.ModificationDate = SystemDetails.IndiaNow;
        db.SubmitChanges();
        db.Refresh(RefreshMode.OverwriteCurrentValues, obj);
    }
}
public partial class clsReservePrice
{
    AuctionDataClassesDataContext db;
    public static List<clsReservePrice> GetList
    {
        get
        {
            AuctionDataClassesDataContext sdb = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
            List<clsReservePrice> _lst = sdb.clsReservePrices.ToList();
            return _lst;
        }
    }
   
    public void insert_Data()
    {
        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        _Reserved_by = Convert.ToInt64(AppDetails.GetActiveUser()); 
        db.clsReservePrices.InsertOnSubmit(this);
        db.SubmitChanges();
    }
    public void delete_Data()
    {
        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        clsReservePrice obj = db.clsReservePrices.Single(c => c.ID == _ID);
        db.clsReservePrices.DeleteOnSubmit(obj);
        db.SubmitChanges();
    }
    public void update_Data()
    {
        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        clsReservePrice obj = db.clsReservePrices.Single(c => c.ID == ID);
        obj.Reserved_by = Convert.ToInt64(AppDetails.GetActiveUser());
        obj.reserve_price = _reserve_price;
        obj.sta_price = _sta_price;
        db.SubmitChanges();
        db.Refresh(RefreshMode.OverwriteCurrentValues, obj);
    }
}
public partial class clsPasswordHistory
{
    AuctionDataClassesDataContext db;
    public static List<clsPasswordHistory> GetList
    {
        get
        {
            AuctionDataClassesDataContext sdb = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
            List<clsPasswordHistory> _lst = sdb.clsPasswordHistories.ToList();
            return _lst;
        }
    }

    public static bool checkPassword(long userid, string password)
    {
        List<clsPasswordHistory> pwds = GetList.FindAll(c => c.UserID.Value == userid);
        if (pwds.Count() > 3)
        {
            pwds = pwds.OrderByDescending(c => c.ChangeDate.Value).Take(3).ToList();
        }
        return (pwds.Exists(c => c.Password == password));
    }


    public void insert_Data()
    {
        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        _ActiveUser = AppDetails.GetActiveUser();
        _UserSystem = SystemDetails.GetUser_IP();
        _CreationDate = SystemDetails.IndiaNow;
        _ModificationDate = SystemDetails.IndiaNow;
        db.clsPasswordHistories.InsertOnSubmit(this);
        db.SubmitChanges();
    }
    public void delete_Data()
    {
        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        clsPasswordHistory obj = db.clsPasswordHistories.Single(c => c.ID == _ID);
        obj.Delete = true;
        obj.UserSystem = SystemDetails.GetUser_IP();
        obj.ModificationDate = SystemDetails.IndiaNow;
        db.SubmitChanges();
        db.Refresh(RefreshMode.OverwriteCurrentValues, obj);
    }
    public void update_Data()
    {
        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        clsPasswordHistory obj = db.clsPasswordHistories.Single(c => c.ID == ID);
        obj.ChangeDate = _ChangeDate;
        obj.Password= _Password;
        obj.UserID = _UserID;
        obj.ActiveUser = AppDetails.GetActiveUser();
        obj.UserSystem = SystemDetails.GetUser_IP();
        obj.ModificationDate = SystemDetails.IndiaNow;
        db.SubmitChanges();
        db.Refresh(RefreshMode.OverwriteCurrentValues, obj);
    }
}
public partial class tblH1status
{
    AuctionDataClassesDataContext db;
    public static List<tblH1status> GetList
    {
        get
        {
            AuctionDataClassesDataContext sdb = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
            List<tblH1status> _lst = sdb.clsh1status.ToList();
            return _lst;
        }
    }

    


    public void insert_Data()
    {
        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        _Approved_by = Convert.ToInt32(AppDetails.GetActiveUser());
        _dt_creationDate = SystemDetails.IndiaNow;
        db.clsh1status.InsertOnSubmit(this);
        db.SubmitChanges();
    }
    
    public void update_Data()
    {
        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        tblH1status obj = db.clsh1status.Single(c => c.ID == ID);
        if (obj == null)
        {
            throw new Exception(
                "H1 status record not found. ID: " + ID);
        }
        obj._c_bidStatus = _c_bidStatus;
        obj._Approved_by = _Approved_by;
        obj.isLetter= _isLetter;
        obj.isorder= _isorder;
        obj.Letterpath= _Letterpath;
        obj.Orderpath= _Orderpath;
        obj._OrderDate = _OrderDate;
        obj.LetterDate = _LetterDate;
        obj.OrderNo = _OrderNo;

        db.SubmitChanges();
        db.Refresh(RefreshMode.OverwriteCurrentValues, obj);
    }
}
public partial class clsQuotation
{
    AuctionDataClassesDataContext db;

    static List<clsEvent> events;
    static List<clsSubEvent> subEvents;
    static List<clsLogin> users;
    static clsQuotation()
    {
        events = clsEvent.GetList;
        subEvents = clsSubEvent.GetList;
        users = clsLogin.GetList;
    }
    public string EventNo
    {
        set { }
        get
        {
            clsEvent e = events.Find(c => c.ID == _EventID);
            if (e == null)
            {
                events = clsEvent.GetList;
                e = events.Find(c => c.ID == _EventID);
                if (e == null)
                    return "";
                else
                    return e.EventNo;
            }
            else
                return e.EventNo;
        }
    }
    public string Quantity
    {
        set { }
        get
        {
            clsSubEvent e = subEvents.Find(c => c.ID == _SubEventID);
            if (e == null)
            {
                subEvents = clsSubEvent.GetList;
                e = subEvents.Find(c => c.ID == _SubEventID);
                if (e == null)
                    return "";
                else
                    return e.Quantity;
            }
            else
                return e.Quantity;
        }
    }
    public string SubEventNo
    {
        set { }
        get
        {
            clsSubEvent e = subEvents.Find(c => c.ID == _SubEventID);
            if (e == null)
            {
                subEvents = clsSubEvent.GetList;
                e = subEvents.Find(c => c.ID == _SubEventID); if (e == null)
                    return "";
                else
                    return e.SubEventNo;
            }
            else
                return e.SubEventNo;
        }
    }
    public string EventName
    {
        set { }
        get
        {
            clsEvent e = events.Find(c => c.ID == _EventID);
            if (e == null)
            {
                events = clsEvent.GetList;
                e = events.Find(c => c.ID == _EventID);
                if (e == null)
                    return "";
                else
                    return e.AuctionName;
            }
            else
                return e.AuctionName;
        }
    }
    public string SubEventName
    {
        set { }
        get
        {
            clsSubEvent e = subEvents.Find(c => c.ID == _SubEventID);
            if (e == null)
            {
                subEvents = clsSubEvent.GetList;
                e = subEvents.Find(c => c.ID == _SubEventID);
                if (e == null)
                    return "";
                else
                    return e.SubLotName;
            }
            else
                return e.SubLotName;
        }
    }
    public string Specifications
    {
        set { }
        get
        {
            clsSubEvent e = subEvents.Find(c => c.ID == _SubEventID);
            if (e == null)
            {
                subEvents = clsSubEvent.GetList;
                e = subEvents.Find(c => c.ID == _SubEventID); if (e == null)
                    return "";
                else
                    return e.Specifications;
            }
            else
                return e.Specifications;
        }
    }
    public string UserName
    {
        set { }
        get
        {
            clsLogin e = users.Find(c => c.UserId == _UserId);
            if (e == null)
            {
                users = clsLogin.GetList;
                e = users.Find(c => c.UserId == _UserId);
                if (e == null)
                    return "";
                else
                    return e.UserName;
            }
            else
                return e.UserName;
        }
    }
    public DateTime QuoteDateTime
    {
        get { return _QuoteDate.Value + _QuoteTime.Value; }
    }
    public static List<clsQuotation> GetList
    {
        get
        {
            AuctionDataClassesDataContext sdb = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
            List<clsQuotation> _lst = sdb.clsQuotations.Where(c => c.Delete.Value == 0).ToList();
            return _lst;
        }
    }
    public void insert_Data()
    {
        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        _ActiveUser = AppDetails.GetActiveUser();
        _UserSystem = SystemDetails.GetUser_IP();
        _CreationDate = SystemDetails.IndiaNow;
        _ModificationDate = SystemDetails.IndiaNow;
        _Delete = 0;
        db.clsQuotations.InsertOnSubmit(this);
        db.SubmitChanges();
    }
    public void delete_Data()
    {
        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        clsQuotation obj = db.clsQuotations.Single(c => c.ID == ID);
        obj.ActiveUser = AppDetails.GetActiveUser();
        obj.UserSystem = SystemDetails.GetUser_IP();
        obj.Delete = 1;
        obj.ModificationDate = SystemDetails.IndiaNow;
        db.SubmitChanges();
        db.Refresh(RefreshMode.OverwriteCurrentValues, obj);
    }
    public void update_Data()
    {
        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        clsQuotation obj = db.clsQuotations.Single(c => c.ID == ID);
        obj.ActiveUser = AppDetails.GetActiveUser();
        obj.EventID = _EventID;
        obj.SubEventID = _SubEventID;
        obj.UserId = _UserId;
        obj.Amount = _Amount;
        obj.Failed = _Failed;
        obj.QuoteDate = _QuoteDate;
        obj.QuoteStatus = _QuoteStatus;
        obj.QuoteTime = _QuoteTime;
        obj.UserSystem = SystemDetails.GetUser_IP();
        obj.ModificationDate = SystemDetails.IndiaNow;
        db.SubmitChanges();
        db.Refresh(RefreshMode.OverwriteCurrentValues, obj);
    }
}
public partial class clsRegister
{

    
    public string Products
    {
        get { return _Product + ((_Category == "") ? "" : " : " + _Category); }

    }
    public string OrgName
    {
        set { _OrganisationName = value; }
        get { return (_OrganisationName != "" ? _OrganisationName : _FirstName + " " + _LastName); }
    }
    public string Name
    {
        get { return _FirstName + " " + _LastName; }
    }
    public string Address
    {
        get { return _Address1 + ", " + _Address2 + ", " + _City + ", " + _State + ", " + Country + "-" + _Pin; }
    }
    AuctionDataClassesDataContext db;
    private static readonly Logger logger = LogManager.GetCurrentClassLogger();
    public static List<clsRegister> GetList
    {
        get
        {
            AuctionDataClassesDataContext sdb = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
            List<clsRegister> _lst = sdb.clsRegisters.Where(c => c.Delete.Value == 0).ToList();
            return _lst;
        }
    }
    private static long getNewID {
    get {
            long id = GetList.Max(c => c.RegistrationID);
            return (id + 1);

        }
    }

    public static List<clsRegister> GetListAll { get
        {
            AuctionDataClassesDataContext sdb = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
            List<clsRegister> _lst = sdb.clsRegisters.ToList();
            return _lst;
        }
    }
    public static clsRegister GetbyId(long id)
    {
        using (AuctionDataClassesDataContext sdb = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString))
        {
            clsRegister logins = sdb.clsRegisters
                                      .Where(c => c.UserID == id && c.Delete.Value == 0).FirstOrDefault();



            return logins;
        }
    }
    public bool insert_Data()
    {
        try
        {

            db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
            _RegistrationID = getNewID;
            _RegistrationNo = "GEA-"+_RegistrationID.ToString("000000");
            _ActiveUser = AppDetails.GetActiveUser();
            _UserSystem = SystemDetails.GetUser_IP();
            _CreationDate = SystemDetails.IndiaNow;
            _ModificationDate = SystemDetails.IndiaNow;
            _Delete = 0;
            if (_RegStatus == null)
            {
                _RegStatus = "New";
                _RegistrationDate = DateTime.Now;
                _RenewalDate = DateTime.Now.AddDays(365);
                _ExpiryDate = DateTime.Now.AddDays(364);
            }
            db.clsRegisters.InsertOnSubmit(this);
            db.SubmitChanges();
            return true;
        }
        catch (Exception ex)
        { 
            logger.Error(ex.Message + ex.InnerException);
            return false; 
        }
    }
    public void delete_Data()
    {
        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        clsRegister obj = db.clsRegisters.Single(c => c.ID == ID);
        obj.ActiveUser = AppDetails.GetActiveUser();
        obj.UserSystem = SystemDetails.GetUser_IP();
        obj.Delete = 1;
        obj.ModificationDate = SystemDetails.IndiaNow;
        db.SubmitChanges();
        db.Refresh(RefreshMode.OverwriteCurrentValues, obj);
    }
    public void update_Data()
    {
        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        clsRegister obj = db.clsRegisters.Single(c => c.ID == _ID);
        obj.db = db;
        obj.ActiveUser = AppDetails.GetActiveUser();
        obj.Address1 = SanitizeInput.SanitizeText(_Address1);
        obj.Address2 = SanitizeInput.SanitizeText(_Address2);
        obj.AddressProof = SanitizeInput.SanitizeText(_AddressProof);
        obj.Category = SanitizeInput.SanitizeText(_Category);
        obj.CellNumber = SanitizeInput.SanitizeNumber(_CellNumber);
        obj.City = _City;
        obj.Country = _Country;
        obj.Designation = SanitizeInput.SanitizeText(_Designation);
        obj.EmailId = SanitizeInput.SanitizeEmail(_EmailId);
        obj.FaxNumber = SanitizeInput.SanitizeFax(_FaxNumber);
        obj.FirstName = _FirstName;
        obj.LandlineNumber = _LandlineNumber;
        obj.LastName = SanitizeInput.SanitizeText(_LastName);
        obj.OrganisationName = SanitizeInput.SanitizeText(_OrganisationName);
        obj.Pan = _Pan;
        obj.PassportPhoto = _PassportPhoto;
        obj.Password = _Password;
        obj.Pin = _Pin;
        obj.Product = SanitizeInput.SanitizeText(_Product);
        obj.Provider = _Provider;
        obj.State = _State;
        obj.Type = _Type;
        obj.UserID = _UserID;
        obj.PANNo = _PANNo;
        obj.GSTNo = _GSTNo;
        obj.BankName = _BankName;
        obj.IFSCCode = _IFSCCode;
        obj.AccountHolder = _AccountHolder;
        obj.AccountNo = _AccountNo;
        obj.ChequePic = _ChequePic;
        obj.RegStatus = _RegStatus;
        obj.RegistrationDate = _RegistrationDate;
        obj.RenewalDate = _RenewalDate;
        obj.ExpiryDate = _ExpiryDate;
        obj.currency_type = _currency_type;
        //obj._AccountHolder
        obj.UserSystem = SystemDetails.GetUser_IP();
        obj.ModificationDate = SystemDetails.IndiaNow;
        try
        {
            db.SubmitChanges();
            db.Refresh(RefreshMode.OverwriteCurrentValues, obj);
        }
        catch(ChangeConflictException e)
        {
            throw e;
        }
        
    }
}
public partial class clsRequestUnblock 
{
    AuctionDataClassesDataContext db;
    private string _ActiveUser;
    public string ActiveUser
    {
        set { _ActiveUser = value; }
        get { return _ActiveUser; }
    }
    public static List<clsRequestUnblock> GetList
    {
        get
        {
            AuctionDataClassesDataContext sdb = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
            List<clsRequestUnblock> _lst = sdb.clsRequestUnblocks.ToList();
            return _lst;
        }
    }
    public void insert_Data()
    {
        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        _UserSystem = SystemDetails.GetUser_IP();
        _CreationDate = SystemDetails.IndiaNow;
        _ModificationDate = SystemDetails.IndiaNow;
        db.clsRequestUnblocks.InsertOnSubmit(this);
        db.SubmitChanges();
    }
    public void delete_Data()
    {
        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        clsRequestUnblock obj = db.clsRequestUnblocks.Single(c => c.ID == ID);
        db.clsRequestUnblocks.DeleteOnSubmit(obj);
        db.SubmitChanges();
    }
    public void update_Data()
    {
        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        clsRequestUnblock obj = db.clsRequestUnblocks.Single(c => c.ID == ID);
        obj.ReadStatus = _ReadStatus;
        obj.UserID = _UserID;
        obj.UserSystem = SystemDetails.GetUser_IP();
        obj.ModificationDate = SystemDetails.IndiaNow;
        db.SubmitChanges();
        db.Refresh(RefreshMode.OverwriteCurrentValues, obj);
    }
}
public partial class clsSubEvent 
{
    static List<clsEvent> events;
    static clsSubEvent() { events = clsEvent.GetList; }
    AuctionDataClassesDataContext db;
    public string StartValuestr
    {
        get { return _StartValue.Value.ToString("0.00"); }
    }
    public string SubEventName { get { return _SubEventNo + "-" + _SubEventName; } }
    public double Increment
    {
        set { _Increment = value; }
        get
        {
            if (_SubEventType == "Reverse Auction" || _SubEventType == "Dutch Auction")
                return _Increment.Value * -1;
            else
                return _Increment.Value;
        }
    }
    public static string GenerateSubeventNo()
    {
        long num = 0;
        if (GetList.Count > 0)
            num = GetList.Max(c => Convert.ToInt64(c.ID));
        num += 1;
        return num.ToString("000000");
    }
    public string Incrementstr
    {
        get
        {
            return _Increment.Value.ToString("0.00");
        }
    }
    public string AuctionSubType
    {
        get
        {
            clsEvent evt = clsEvent.GetList.Find(c => c.ID == EventID);
            return evt.AuctionSubType;
        }
    }
    public DateTime Start { get { return _StartDate.Value + _StartTime.Value; } }
    public DateTime End {get { return _EndDate.Value + _EndTime.Value; } }

    public string StartStr { get { return (_StartDate.Value + _StartTime.Value).ToString("dd-MMM-yyyy HH:mm:ss"); } }
    public string EndStr { get { return (_EndDate.Value + _EndTime.Value).ToString("dd-MMM-yyyy HH:mm:ss"); } }
    public string EventName
    {
        set { }
        get
        {
            clsEvent e = events.Find(c => c.ID == _EventID);
            if (e == null)
            {
                events = clsEvent.GetList;
                e = events.Find(c => c.ID == _EventID);
                if (e == null)
                    return "";
                else
                    return e.EventNo + "-" + e.AuctionName;
            }
            else
                return e.AuctionName;
        }
    }
    public string EventNo
    {
        set { }
        get
        {
            clsEvent e = events.Find(c => c.ID == _EventID);
            if (e == null)
            {
                events = clsEvent.GetList;
                e = events.Find(c => c.ID == _EventID);
                if (e == null)
                    return "";
                else
                    return e.EventNo;
            }
            else
                return e.EventNo;
        }
    }
    public static List<clsSubEvent> GetList
    {
        get
        { 
                AuctionDataClassesDataContext sdb = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
                List<clsSubEvent> _lst = sdb.clsSubEvents.Where(c => c.Delete.Value == 0).ToList();
                if (AppDetails.GetUserType().ToLower() == "client")
                {
                    long userid = Convert.ToInt64(AppDetails.GetActiveUser());
                    _lst = _lst.FindAll(c => c.CreatedBy == userid);
                }
                return _lst;
            
        }
    }
    public static Dictionary<decimal, int> GetLotCounts(IEnumerable<decimal> eventIds)
    {
        var ids = eventIds.Distinct().ToList();
        var counts = new Dictionary<decimal, int>();
        if (ids.Count == 0)
            return counts;

        using (var context = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString))
        {
            var lots = context.clsSubEvents.Where(lot => lot.Delete == 0 && lot.EventID.HasValue);
            if (string.Equals(AppDetails.GetUserType(), "client", StringComparison.OrdinalIgnoreCase))
            {
                long userId = Convert.ToInt64(AppDetails.GetActiveUser());
                lots = lots.Where(lot => lot.CreatedBy == userId);
            }

            for (int offset = 0; offset < ids.Count; offset += 1000)
            {
                var batch = ids.Skip(offset).Take(1000).ToList();
                var grouped = lots.Where(lot => batch.Contains(lot.EventID.Value))
                    .GroupBy(lot => lot.EventID.Value)
                    .Select(group => new { EventId = group.Key, Count = group.Count() });
                foreach (var group in grouped)
                    counts.Add(group.EventId, group.Count);
            }
        }

        return counts;
    }

    public static List<clsSubEvent> GetsubeventById(long id)
    {
        using (AuctionDataClassesDataContext sdb = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString))
        {
            DateTime now = SystemDetails.IndiaNow;

            List<clsSubEvent> subEvents = sdb.clsSubEvents
                                      .Where(c => c.EventID == id && c.Delete.Value == 0 ).ToList();

            if (subEvents != null && AppDetails.GetUserType().ToLower() == "client")
            {
                long userId = Convert.ToInt64(AppDetails.GetActiveUser());

                // Client can only access their own records
                subEvents = subEvents
                 .Where(c => c.CreatedBy == userId)
                 .ToList();
            }

            return subEvents;
        }
    }
   
    public static clsSubEvent GetbyId(long id)
    {
        using (AuctionDataClassesDataContext sdb = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString))
        {
            clsSubEvent subEvents = sdb.clsSubEvents
                                      .Where(c => c.ID == id && c.Delete.Value == 0).FirstOrDefault();



            return subEvents;
        }
    }
    public static List<clsSubEvent> GetListAll {
        get
        {
            AuctionDataClassesDataContext sdb = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
            List<clsSubEvent> _lst = sdb.clsSubEvents.ToList();
            if (AppDetails.GetUserType().ToLower() == "client")
            {
                long userid = Convert.ToInt64(AppDetails.GetActiveUser());
                _lst = _lst.FindAll(c => c.CreatedBy == userid);
            }
            return _lst;
        }
    }
    
    public void insert_Data()
    {
        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        _ActiveUser = AppDetails.GetActiveUser();
        _UserSystem = SystemDetails.GetUser_IP();
        _CreationDate = SystemDetails.IndiaNow;
        if (string.IsNullOrEmpty(_SubEventNo))
        {
            _SubEventNo = GenerateSubeventNo();
        }
        _ModificationDate = SystemDetails.IndiaNow;
        _Delete = 0;
        _CreatedBy = Convert.ToInt64(AppDetails.GetActiveUser());
        db.clsSubEvents.InsertOnSubmit(this);
        db.SubmitChanges();
    }
    public static void insert_BulkData(List<clsSubEvent> data)
    {
        string ActiveUser = AppDetails.GetActiveUser();
        string UserSys = SystemDetails.GetUser_IP();
        string number = GenerateSubeventNo();
        long num = Convert.ToInt64(number);
        AuctionDataClassesDataContext sdb = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        data.ForEach(c =>
        {
            c.SubEventNo = num.ToString("000000");
            num++;
            c.ActiveUser = ActiveUser;
            c.UserSystem = UserSys;
            c.CreationDate = SystemDetails.IndiaNow;
            c.ModificationDate = SystemDetails.IndiaNow;
            c.Delete = 0;
            
        });
        sdb.clsSubEvents.InsertAllOnSubmit(data);
        sdb.SubmitChanges();
    }
    public void delete_Data()
    {
        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);

        clsSubEvent obj = db.clsSubEvents.Single(c => c.ID == ID);
        obj.ActiveUser = AppDetails.GetActiveUser();
        obj.UserSystem = SystemDetails.GetUser_IP();
        obj.Delete = 1;
        obj.ModificationDate = SystemDetails.IndiaNow;
        db.SubmitChanges();
        db.Refresh(RefreshMode.OverwriteCurrentValues, obj);
    }
    public void update_Data()
    {
        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        clsSubEvent obj = db.clsSubEvents.Single(c => c.ID == ID);
        obj.ActiveUser = _ActiveUser;
        obj.EventID = _EventID;
        obj.Details = _Details;
        obj.ImagePath = _ImagePath;
        obj.EndDate = _EndDate;
        obj.EndTime = _EndTime;
        obj.IncrementValue = _Increment;
        obj.Location = _Location;
        obj.Rule = _Rule;
        obj.SerialNo = SerialNo;
        obj.Specifications = _Specifications;
        obj.StartDate = _StartDate;
        obj.StartTime = _StartTime;
        obj.StartValue = _StartValue;
        obj.Quantity = _Quantity;
        obj.Unit = _Unit;
        obj.SubLotName = _SubEventName;
        obj.SubEventType = _SubEventType;
        obj.UserSystem = _UserSystem;
        obj.ModificationDate = SystemDetails.IndiaNow;
        obj.expected_amount = _expected_amount;
        obj.is_continue = _is_continue;
        obj.decrement_time = _decrement_time;
        db.SubmitChanges();
        db.Refresh(RefreshMode.OverwriteCurrentValues, obj);
    }
    public void update_DataTimed()
    { 
        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        db.UpdateTimedSubEvent(Convert.ToInt64(_EventID), _SerialNo);
    }
}
public partial class clsTenderDoc
{
    static List<clsEvent> events;
    static List<clsSubEvent> subEvents;
    static List<clsLogin> users;
    static clsTenderDoc()
    {
        events = clsEvent.GetList;
        subEvents = clsSubEvent.GetList;
        users = clsLogin.GetList;
    }
    AuctionDataClassesDataContext db;
    public string EventName
    {
        set { }
        get
        {
            clsEvent e = events.Find(c => c.ID == _EventID);
            if (e == null)
            {
                events = clsEvent.GetList;
                e = events.Find(c => c.ID == _EventID);
                if (e == null)
                    return "";
                else
                    return e.AuctionName;
            }
            else
                return e.AuctionName;
        }
    }
    bool _DocDownload;
    public bool DocDownload
    {
        set { _DocDownload = value; }
        get
        {
            clsEventPermission e = clsEventPermission.GetList.Find(c => c.SubEventID == _SubEventID && c.UserID == _UserID);
            if (e == null)
                return false;
            else
                return e.DocDownload;
        }
    }
    public string SubEventName
    {
        set { }
        get
        {
            clsSubEvent e = subEvents.Find(c => c.ID == _SubEventID);
            if (e == null)
            {
                subEvents = clsSubEvent.GetList;
                e = subEvents.Find(c => c.ID == _SubEventID);
                if (e == null)
                    return "";
                else
                    return e.SubLotName;
            }
            else
                return e.SubLotName;
        }
    }
    public string UserName
    {
        set { }
        get
        {
            clsLogin e = users.Find(c => c.UserId == _UserID);
            if (e == null)
            {
                users = clsLogin.GetList;
                e = users.Find(c => c.UserId == _UserID);
                if (e == null)
                    return "";
                else
                    return e.UserName;
            }
            else
                return e.UserName;
        }
    }
    public static List<clsTenderDoc> GetList
    {
        get
        {
            AuctionDataClassesDataContext sdb = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
            List<clsTenderDoc> _lst = sdb.clsTenderDocs.Where(c => c.Delete.Value == 0).ToList();
            return _lst;
        }
    }
    public void insert_Data()
    {
        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        _ActiveUser = AppDetails.GetActiveUser();
        _UserSystem = SystemDetails.GetUser_IP();
        _CreationDate = SystemDetails.IndiaNow;
        _ModificationDate = SystemDetails.IndiaNow;
        _Delete = 0;
        db.clsTenderDocs.InsertOnSubmit(this);
        db.SubmitChanges();
    }
    public void delete_Data()
    {
        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        clsTenderDoc obj = db.clsTenderDocs.Single(c => c.ID == ID);
        obj.ActiveUser = AppDetails.GetActiveUser();
        obj.UserSystem = SystemDetails.GetUser_IP();
        obj.Delete = 1;
        obj.ModificationDate = SystemDetails.IndiaNow;
        db.SubmitChanges();
        db.Refresh(RefreshMode.OverwriteCurrentValues, obj);
    }
    public void update_Data()
    {
        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        clsTenderDoc obj = db.clsTenderDocs.Single(c => c.ID == ID);
        obj.ActiveUser = AppDetails.GetActiveUser();
        obj.EventID = _EventID;
        obj.KeyFilePath = _KeyFilePath;
        obj.NewFilePath = _NewFilePath;
        obj.OldFilePath = _OldFilePath;
        obj.SubEventID = _SubEventID;
        obj.UserID = _UserID;
        obj.UserSystem = SystemDetails.GetUser_IP();
        obj.ModificationDate = SystemDetails.IndiaNow;
        db.SubmitChanges();
        db.Refresh(RefreshMode.OverwriteCurrentValues, obj);
    }
}
public partial class clsTenderRequest 
{
    static List<clsEvent> events;
    static List<clsLogin> users;
    static clsTenderRequest()
    {
        events = clsEvent.GetList;
        users = clsLogin.GetList;
    }
    AuctionDataClassesDataContext db;
    public string EventName
    {
        set { }
        get
        {
            clsEvent e = events.Find(c => c.ID == _EventId);
            if (e == null)
            {
                events = clsEvent.GetList;
                e = events.Find(c => c.ID == _EventId);
                if (e == null)
                    return "";
                else
                    return e.AuctionName;
            }
            else
                return e.AuctionName;
        }
    }
    public string UserName
    {
        set { }
        get
        {
            clsLogin e = users.Find(c => c.UserId == _Userid);
            if (e == null)
            {
                users = clsLogin.GetList;
                e = users.Find(c => c.UserId == _Userid);
                if (e == null)
                    return "";
                else
                    return e.UserName;
            }
            else
                return e.UserName;
        }
    }
    public static List<clsTenderRequest> GetList
    {
        get
        {
            AuctionDataClassesDataContext sdb = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
            List<clsTenderRequest> _lst = sdb.clsTenderRequests.Where(c => c.Delete.Value == 0).ToList();
            return _lst;
        }
    }
    public void insert_Data()
    {
        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        _ActiveUser = AppDetails.GetActiveUser();
        _UserSystem = SystemDetails.GetUser_IP();
        _CreationDate = SystemDetails.IndiaNow;
        _ModificationDate = SystemDetails.IndiaNow;
        _Delete = 0;
        db.clsTenderRequests.InsertOnSubmit(this);
        db.SubmitChanges();
    }
    public static void insert_BulkData(List<clsTenderRequest> data)
    {
        string ActiveUser = AppDetails.GetActiveUser();
        string UserSys = SystemDetails.GetUser_IP();
        AuctionDataClassesDataContext sdb = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        data.ForEach(c =>
        {
            c.ActiveUser = ActiveUser;
            c.UserSystem = UserSys;
            c.CreationDate = SystemDetails.IndiaNow;
            c.ModificationDate = SystemDetails.IndiaNow;
            c.Delete = 0;
        });
        sdb.clsTenderRequests.InsertAllOnSubmit(data);
        sdb.SubmitChanges();
    }
    public void delete_Data()
    {
        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        clsTenderRequest obj = db.clsTenderRequests.Single(c => c.ID == ID);
        obj.ActiveUser = AppDetails.GetActiveUser();
        obj.UserSystem = SystemDetails.GetUser_IP();
        obj.Delete = 1;
        obj.Permit = 1;
        obj.ModificationDate = SystemDetails.IndiaNow;
        db.SubmitChanges();
        db.Refresh(RefreshMode.OverwriteCurrentValues, obj);
    }
    public void update_Data()
    {
        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        clsTenderRequest obj = db.clsTenderRequests.Single(c => c.ID == ID);
        obj.ActiveUser = AppDetails.GetActiveUser();
        obj.EventId = _EventId;
        obj.Permit = _Permit;
        obj.Userid = _Userid;
        obj.UserSystem = SystemDetails.GetUser_IP();
        obj.ModificationDate = SystemDetails.IndiaNow;
        db.SubmitChanges();
        db.Refresh(RefreshMode.OverwriteCurrentValues, obj);
    }
}
public partial class clsUserLog
{
    static List<clsEvent> events;
    static List<clsLogin> users;
    static clsUserLog()
    {
        events = clsEvent.GetList;
        users = clsLogin.GetList;
    }
    AuctionDataClassesDataContext db;
    public string UserType
    {
        set { }
        get
        {
            clsLogin e = users.Find(c => c.UserId == _UserID);
            if (e == null)
            {
                users = clsLogin.GetList;
                e = users.Find(c => c.UserId == _UserID);
                if (e == null)
                    return "";
                else
                    return e.UserType;
            }
            else
                return e.UserType;
        }
        
    }
    
    public string UserName
    {
        set { }
        get
        {
            clsLogin e = users.Find(c => c.UserId == _UserID);
            if (e == null)
            {
                users = clsLogin.GetList;
                e = users.Find(c => c.UserId == _UserID);
                if (e == null)
                    return "";
                else
                    return e.UserName;
            }
            else
                return e.UserName;
        }
    }
    public static List<clsUserLog> GetList
    {
        get
        {
            AuctionDataClassesDataContext sdb = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
            List<clsUserLog> _lst = sdb.clsUserLogs.Where(c => c.Delete.Value == 0).ToList();
            return _lst;
        }
    }
    public static clsUserLog GetLatestLogForUser(long userId)
    {
        using (var db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString))
        {
            return db.clsUserLogs
                .Where(x => x.Delete == 0 && x.UserID == userId)
                .OrderByDescending(x => x.ID)
                .FirstOrDefault();
        }
    }
    public void insert_Data()
    {
        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        _UserSystem = SystemDetails.GetUser_IP();
        _CreationDate = SystemDetails.IndiaNow;
        _ModificationDate = SystemDetails.IndiaNow;
        _Delete = 0;
        db.clsUserLogs.InsertOnSubmit(this);
        db.SubmitChanges();
    }
    public static void insert_BulkData(List<clsUserLog> data)
    {
        string ActiveUser = AppDetails.GetActiveUser();
        string UserSys = SystemDetails.GetUser_IP();
        AuctionDataClassesDataContext sdb = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        data.ForEach(c =>
        {
            c.UserSystem = UserSys;
            c.CreationDate = SystemDetails.IndiaNow;
            c.ModificationDate = SystemDetails.IndiaNow;
            c.Delete = 0;
        });
        sdb.clsUserLogs.InsertAllOnSubmit(data);
        sdb.SubmitChanges();
    }
    public void delete_Data()
    {
        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        clsUserLog obj = db.clsUserLogs.Single(c => c.ID == ID);
        db.clsUserLogs.DeleteOnSubmit(obj);
        db.SubmitChanges();
        db.Refresh(RefreshMode.OverwriteCurrentValues, obj);
    }
    public void update_Data()
    {
        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        clsUserLog obj = db.clsUserLogs.Single(c => c.ID == ID);
        obj.LogStatus = _LogStatus;
        obj.UserID = _UserID;
        obj.UserSystem = SystemDetails.GetUser_IP();
        obj.ModificationDate = SystemDetails.IndiaNow;
        db.SubmitChanges();
        db.Refresh(RefreshMode.OverwriteCurrentValues, obj);
    }
}
public partial class clsSubEventImage 
{
    static List<clsEvent> events;
    static List<clsSubEvent> subEvents;
    static List<clsLogin> users;
    static clsSubEventImage()
    {
        events = clsEvent.GetList;
        subEvents = clsSubEvent.GetList;
        users = clsLogin.GetList;
    }
    AuctionDataClassesDataContext db;
    public string EventName
    {
        set { }
        get
        {
            clsEvent e = events.Find(c => c.ID == _EventID);
            if (e == null)
            {
                events = clsEvent.GetList;
                e = events.Find(c => c.ID == _EventID);
                if (e == null)
                    return "";
                else
                    return e.AuctionName;
            }
            else
                return e.AuctionName;
        }
    }
    public string SubEventName
    {
        set { }
        get
        {
            clsSubEvent e = subEvents.Find(c => c.ID == _SubEventID);
            if (e == null)
            {
                subEvents = clsSubEvent.GetList;
                e = subEvents.Find(c => c.ID == _SubEventID);
                if (e == null)
                    return "";
                else
                    return e.SubLotName;
            }
            else
                return e.SubLotName;
        }
    }
    public static List<clsSubEventImage> GetList
    {
        get
        {
            AuctionDataClassesDataContext sdb = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
            List<clsSubEventImage> _lst = sdb.clsSubEventImages.Where(c => !c.Delete.Value).ToList();
            return _lst;
        }
    }
    public void insert_Data()
    {
        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        _ActiveUser = AppDetails.GetActiveUser();
        _UserSystem = SystemDetails.GetUser_IP();
        _CreationDate = SystemDetails.IndiaNow;
        _Modificationdate = SystemDetails.IndiaNow;
        _Delete = false;
        db.clsSubEventImages.InsertOnSubmit(this);
        db.SubmitChanges();
    }
    public static void insert_BulkData(List<clsSubEventImage> objs)
    {
        string activeuser = AppDetails.GetActiveUser();
        string usersys = SystemDetails.GetUser_IP();
        AuctionDataClassesDataContext sdb = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        objs.ForEach(c =>
        {
            c.ActiveUser = activeuser;
            c.UserSystem = SystemDetails.GetUser_IP();
            c.CreationDate = SystemDetails.IndiaNow;
            c.Modificationdate = SystemDetails.IndiaNow;
            c.Delete = false;
        });
        sdb.clsSubEventImages.InsertAllOnSubmit(objs);
        sdb.SubmitChanges();
    }
    public void delete_Data()
    {
        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        clsSubEventImage obj = db.clsSubEventImages.Single(c => c.ID == _ID);
        db.clsSubEventImages.DeleteOnSubmit(obj);
        db.SubmitChanges();
    }
    public static void delete_EventData(long EventId)
    {
        AuctionDataClassesDataContext sdb = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        List<clsSubEventImage> objs = sdb.clsSubEventImages.Where(c => c.EventID == EventId).ToList();
        sdb.clsSubEventImages.DeleteAllOnSubmit(objs);
        sdb.SubmitChanges();
    }
    public static void delete_SubEventData(long EventId, long subeventID)
    {
        AuctionDataClassesDataContext sdb = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        List<clsSubEventImage> objs = sdb.clsSubEventImages.Where(c => c.SubEventID == subeventID && c.EventID == EventId).ToList();
        sdb.clsSubEventImages.DeleteAllOnSubmit(objs);
        sdb.SubmitChanges();
    }
    public void update_Data()
    {
        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        clsSubEventImage obj = db.clsSubEventImages.Single(c => c.ID == ID);
        obj.ActiveUser = AppDetails.GetActiveUser();
        obj.EventID = _EventID;
        obj.SubEventID = _SubEventID;
        obj.ImagePath = _ImagePath;
        obj.UserSystem = SystemDetails.GetUser_IP();
        obj.Modificationdate = SystemDetails.IndiaNow;
        db.SubmitChanges();
        db.Refresh(RefreshMode.OverwriteCurrentValues, obj);
    }
}
public partial class clsSignature
{
    AuctionDataClassesDataContext db;
    public static List<clsSignature> GetList
    {
        get
        {
            AuctionDataClassesDataContext sdb = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
            List<clsSignature> _lst = sdb.clsSignatures.Where(c => !c.Delete.Value).ToList();
            return _lst;
        }
    }
    public bool Exists()
    {
        return GetList.Exists(c => c.PersonName == _PersonName && !c.Delete.Value);
    }
    public void insert_Data()
    {
        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        _ActiveUser = AppDetails.GetActiveUser();
        _UserSystem = SystemDetails.GetUser_IP();
        _CreationDate = SystemDetails.IndiaNow;
        _ModificationDate = SystemDetails.IndiaNow;
        _Delete = false;
        db.clsSignatures.InsertOnSubmit(this);
        db.SubmitChanges();
    }
    public void delete_Data()
    {
        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        clsSignature obj = db.clsSignatures.Single(c => c.ID == ID);
        obj.Delete = true;
        obj.UserSystem = SystemDetails.GetUser_IP();
        obj.ModificationDate = SystemDetails.IndiaNow;
        obj.ActiveUser = AppDetails.GetActiveUser();
        db.SubmitChanges();
        db.Refresh(RefreshMode.OverwriteCurrentValues, obj);
    }
    public void update_Data()
    {
        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        clsSignature obj = db.clsSignatures.Single(c => c.ID == ID);
        obj.Default = _Default;
        obj.PersonName = _PersonName;
        obj.Signature = _Signature;
        obj.UserSystem = SystemDetails.GetUser_IP();
        obj.ModificationDate = SystemDetails.IndiaNow;
        obj.ActiveUser = AppDetails.GetActiveUser();
        db.SubmitChanges();
        db.Refresh(RefreshMode.OverwriteCurrentValues, obj);
    }
    public static string DefaultSign
    {
        get
        {
            clsSignature s = GetList.Find(c => c.Default.Value);
            if (s != null)
                return s.Signature;
            else
                return "";
        }
    }
}
public partial class clsAuctionFlashMsg
{
    AuctionDataClassesDataContext db;
    public static List<clsAuctionFlashMsg> GetList
    {
        get
        {
            AuctionDataClassesDataContext sdb = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
            List<clsAuctionFlashMsg> _lst = sdb.clsAuctionFlashMsgs.Where(c => !c.Delete.Value).ToList();
            return _lst;
        }
    }
    static List<clsEvent> events;
    static clsAuctionFlashMsg() { events = clsEvent.GetList; }
    public string EventName
    {
        set { }
        get
        {
            clsEvent e = events.Find(c => c.ID == Convert.ToDecimal(_EventID));
            if (e == null)
            {
                events = clsEvent.GetList;
                e = events.Find(c => c.ID == Convert.ToDecimal(_EventID));
                if (e == null)
                    return "";
                else
                    return e.AuctionName;
            }
            else
                return e.AuctionName;
        }
    }
    public bool Exists()
    {
        return GetList.Exists(c => c.EventID == EventID && !c.Delete.Value);
    }
    public void insert_Data()
    {
        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        _ActiveUser = AppDetails.GetActiveUser();
        _UserSystem = SystemDetails.GetUser_IP();
        _CreationDate = SystemDetails.IndiaNow;
        _ModificationDate = SystemDetails.IndiaNow;
        _Delete = false;
        db.clsAuctionFlashMsgs.InsertOnSubmit(this);
        db.SubmitChanges();
    }
    public void delete_Data()
    {
        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        clsAuctionFlashMsg obj = db.clsAuctionFlashMsgs.Single(c => c.ID == ID);
        obj.Delete = true;
        obj.UserSystem = SystemDetails.GetUser_IP();
        obj.ModificationDate = SystemDetails.IndiaNow;
        obj.ActiveUser = AppDetails.GetActiveUser();
        db.SubmitChanges();
        db.Refresh(RefreshMode.OverwriteCurrentValues, obj);
    }
    public void update_Data()
    {
        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        clsAuctionFlashMsg obj = db.clsAuctionFlashMsgs.Single(c => c.ID == ID);
        obj.EventID = _EventID;
        obj.Message = _Message;
        obj.UserSystem = SystemDetails.GetUser_IP();
        obj.ModificationDate = SystemDetails.IndiaNow;
        obj.ActiveUser = AppDetails.GetActiveUser();
        db.SubmitChanges();
        db.Refresh(RefreshMode.OverwriteCurrentValues, obj);
    }
    public static string getLatestMessage(string EventID)
    {
        AuctionDataClassesDataContext sdb = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        List<clsAuctionFlashMsg> aa = sdb.clsAuctionFlashMsgs.Where(c => c.EventID == EventID && !c.Delete.Value).ToList();
        if (aa.Count() > 0)
            return aa.OrderByDescending(c => c.ModificationDate.Value).First().Message;
        return "";
    }

}
public partial class clsCompanyGroup
{
    
    AuctionDataClassesDataContext db;
    public static List<clsCompanyGroup> GetList
    {
        get
        {
            AuctionDataClassesDataContext sdb = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
            List<clsCompanyGroup> _lst = sdb.clsCompanyGroups.Where(c=>!c.Delete.Value).ToList();
            return _lst;
        }
    }
    static List<clsEvent> events;
    static clsCompanyGroup() { events = clsEvent.GetList; }
    public bool Exists()
    {
        return GetList.Exists(c => c.GroupName == _GroupName && c.ID != _ID);
    }
    public void insert_Data()
    {
        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        _ActiveUser = AppDetails.GetActiveUser();
        _UserSystem = SystemDetails.GetUser_IP();
        _CreationDate = SystemDetails.IndiaNow;
        _ModificationDate = SystemDetails.IndiaNow;
        _Delete = false;
        db.clsCompanyGroups.InsertOnSubmit(this);
        db.SubmitChanges();
    }
    public void delete_Data()
    {
        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        clsCompanyGroup obj = db.clsCompanyGroups.Single(c => c.ID == ID);
        obj.Delete = true;
        obj.UserSystem = SystemDetails.GetUser_IP();
        obj.ModificationDate = SystemDetails.IndiaNow;
        obj.ActiveUser = AppDetails.GetActiveUser();
        db.SubmitChanges();
        db.Refresh(RefreshMode.OverwriteCurrentValues, obj);
    }
    public void update_Data()
    {
        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        clsCompanyGroup obj = db.clsCompanyGroups.Single(c => c.ID == ID);
        obj.Descriptions = SanitizeInput.SanitizeText(_Descriptions);
        obj.GroupName = SanitizeInput.SanitizeText(_GroupName);
        obj.UserSystem = SystemDetails.GetUser_IP();
        obj.ModificationDate = SystemDetails.IndiaNow;
        obj.ActiveUser = AppDetails.GetActiveUser();
        db.SubmitChanges();
        db.Refresh(RefreshMode.OverwriteCurrentValues, obj);
    }
}
public partial class clsGroupUser
{
    static List<clsListing> listings;
    static clsGroupUser()
    {
    }
    AuctionDataClassesDataContext db;
    
    public static List<clsGroupUser> GetList
    {
        get
        {
            AuctionDataClassesDataContext sdb = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
            List<clsGroupUser> _lst = sdb.clsGroupUsers.Where(c => !c.Delete.Value).ToList();
            return _lst;
        }
    }
    public void insert_Data()
    {
        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        _ActiveUser = AppDetails.GetActiveUser();
        _UserSystem = SystemDetails.GetUser_IP();
        _CreationDate = SystemDetails.IndiaNow;
        _ModificationDate = SystemDetails.IndiaNow;
        _Delete = false;
        db.clsGroupUsers.InsertOnSubmit(this);
        db.SubmitChanges();
    }
    public static void insert_BulkData(List<clsGroupUser> objs)
    {
        string activeuser = AppDetails.GetActiveUser();
        string usersys = SystemDetails.GetUser_IP();
        AuctionDataClassesDataContext sdb = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        objs.ForEach(c =>
        {
            c.ActiveUser = activeuser;
            c.UserSystem = SystemDetails.GetUser_IP();
            c.CreationDate = SystemDetails.IndiaNow;
            c.ModificationDate = SystemDetails.IndiaNow;
            c.Delete = false;
        });
        sdb.clsGroupUsers.InsertAllOnSubmit(objs);
        sdb.SubmitChanges();
    }
    public void delete_Data()
    {
        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        clsGroupUser obj = db.clsGroupUsers.Single(c => c.ID == _ID);
        db.clsGroupUsers.DeleteOnSubmit(obj);
        db.SubmitChanges();
    }
    public static void delete_ListingData(long CompanyGroupID)
    {
        AuctionDataClassesDataContext sdb = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        List<clsGroupUser> objs = sdb.clsGroupUsers.Where(c => c.CompanyGroupID == CompanyGroupID).ToList();
        sdb.clsGroupUsers.DeleteAllOnSubmit(objs);
        sdb.SubmitChanges();
    }

    public void update_Data()
    {
        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        clsGroupUser obj = db.clsGroupUsers.Single(c => c.ID == ID);
        obj.ActiveUser = AppDetails.GetActiveUser();
        obj.CompanyGroupID = _CompanyGroupID;
        obj.UserID = _UserID;
        obj.UserSystem = SystemDetails.GetUser_IP();
        obj.ModificationDate = SystemDetails.IndiaNow;
        db.SubmitChanges();
        db.Refresh(RefreshMode.OverwriteCurrentValues, obj);
    }
}
public partial class clsUserDoc
{
    AuctionDataClassesDataContext db;
    public static List<clsUserDoc> GetList
    {
        get
        {
            AuctionDataClassesDataContext sdb = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
            List<clsUserDoc> _lst = sdb.clsUserDocs.Where(c => !c.Delete.Value).ToList();
            return _lst;
        }
    }
    public long Exists()
    {
        clsUserDoc d = GetList.Find(c => c.UserID == UserID && c.DocType == _DocType && !c.Delete.Value);
        if (d != null)
            return d.ID;
        else
            return 0;
    }
    public void insert_Data()
    {
        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        _ActiveUser = AppDetails.GetActiveUser();
        _UserSystem = SystemDetails.GetUser_IP();
        _CreationDate = SystemDetails.IndiaNow;
        _ModificationDate = SystemDetails.IndiaNow;
        _Delete = false;
        db.clsUserDocs.InsertOnSubmit(this);
        db.SubmitChanges();
    }
    public void delete_Data()
    {
        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        clsUserDoc obj = db.clsUserDocs.Single(c => c.ID == ID);
        obj.Delete = true;
        obj.UserSystem = SystemDetails.GetUser_IP();
        obj.ModificationDate = SystemDetails.IndiaNow;
        obj.ActiveUser = AppDetails.GetActiveUser();
        db.SubmitChanges();
        db.Refresh(RefreshMode.OverwriteCurrentValues, obj);
    }
    public void update_Data()
    {
        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        clsUserDoc obj = db.clsUserDocs.Single(c => c.ID == ID);
        obj.DocFile = _DocFile;
        obj.DocType = _DocType;
        obj.UserID = _UserID;
        obj.UserSystem = SystemDetails.GetUser_IP();
        obj.ModificationDate = SystemDetails.IndiaNow;
        obj.ActiveUser = AppDetails.GetActiveUser();
        db.SubmitChanges();
        db.Refresh(RefreshMode.OverwriteCurrentValues, obj);
    }
}
public partial class clsMailID
{
    
    AuctionDataClassesDataContext db;
    public static List<clsMailID> GetList
    {
        get
        {
            AuctionDataClassesDataContext sdb = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
            List<clsMailID> _lst = sdb.clsMailIDs.Where(c => !c.Delete.Value).ToList();
            return _lst;
        }
    }
    public bool Exists()
    {
        return GetList.Exists(c => c.PersonName == _PersonName && !c.Delete.Value);
    }
    public void insert_Data()
    {
        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        _ActiveUser = AppDetails.GetActiveUser();
        _UserSystem = SystemDetails.GetUser_IP();
        _CreationDate = SystemDetails.IndiaNow;
        _ModificationDate = SystemDetails.IndiaNow;
        _Delete = false;
        db.clsMailIDs.InsertOnSubmit(this);
        db.SubmitChanges();
    }
    public void delete_Data()
    {
        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        clsMailID obj = db.clsMailIDs.Single(c => c.ID == ID);
        obj.Delete = true;
        obj.UserSystem = SystemDetails.GetUser_IP();
        obj.ModificationDate = SystemDetails.IndiaNow;
        obj.ActiveUser = AppDetails.GetActiveUser();
        db.SubmitChanges();
        db.Refresh(RefreshMode.OverwriteCurrentValues, obj);
    }
    public void update_Data()
    {
        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        clsMailID obj = db.clsMailIDs.Single(c => c.ID == ID);
        obj.Default = _Default;
        obj.PersonName = _PersonName;
        obj.EmailID = SanitizeInput.SanitizeEmail(_EmailID);
        obj.UserSystem = SystemDetails.GetUser_IP();
        obj.ModificationDate = SystemDetails.IndiaNow;
        obj.ActiveUser = AppDetails.GetActiveUser();
        db.SubmitChanges();
        db.Refresh(RefreshMode.OverwriteCurrentValues, obj);
    }
}
public partial class Currency_amount
{

    
    AuctionDataClassesDataContext db;
    public static List<Currency_amount> GetList
    {
        get
        {
            AuctionDataClassesDataContext sdb = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
            List<Currency_amount> _lst = sdb.Currency_amounts.ToList();
            return _lst;
        }
    }
    public static List<Currency_amount> GetdataList
    {
        get
        {
            AuctionDataClassesDataContext sdb = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
            List<Currency_amount> _lst = sdb.Currency_amounts.ToList();
            return _lst;
        }
    }
    public string getcurrency(int id)
    {
        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        Currency_amount obj = db.Currency_amounts.Single(c => c.countryid == _countryid);
        return obj.currency_symbol;
    }
    public bool Exists()
    {
        return GetList.Exists(c => c.id == _id);
    }
    public string currencyamount(int id)
    {
       
        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        string obj = db.Currency_amounts.Where(c => c.id == id).Select(x=>x.currency_name).FirstOrDefault();
        return obj;
    }

    public void update_Data()
    {
        ////db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        ////Currency_amount obj = db.Currency_amounts.Single(c => c.id == _id);
        ////obj.amount = _amount;
        ////obj.currency_name = _currency_name;
        ////db.ExecuteCommand("update currency_amount set currency_name='" + obj.currency_name + "',amount='" + obj.amount + "' where id='" + obj.id + "' ");
       
        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        Currency_amount obj = db.Currency_amounts.Single(c => c.id == _id);
        obj.amount = _amount;
        obj.currency_name = SanitizeInput.SanitizeText(_currency_name);
        db.SubmitChanges();
        // db.SubmitChanges();
        db.Refresh(RefreshMode.OverwriteCurrentValues, obj);
    }
}
public partial class CurrencyPrice_auctionWise
{
    AuctionDataClassesDataContext db;
    public static List<CurrencyPrice_auctionWise> GetList
    {
        get
        {
            AuctionDataClassesDataContext sdb = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
            List<CurrencyPrice_auctionWise> _lst = sdb.CurrencyPrice_auctionWises.ToList();
            return _lst;
        }
    }
    public void insert_Data()
    {
        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        _amount = amount;
        _auctionid = auctionid;
        _currencyid = currencyid;
        
        db.CurrencyPrice_auctionWises.InsertOnSubmit(this);
        db.SubmitChanges();

    }


    public bool Exists()
    {
        return GetList.Exists(c => c.id == _id);
    }
    public CurrencyPrice_auctionWise currencyamount(int id)
    {

        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        CurrencyPrice_auctionWise obj = db.CurrencyPrice_auctionWises.Single(c => c.id == id);
        return obj;
    }

    public void update_Data()
    {
        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        CurrencyPrice_auctionWise obj = db.CurrencyPrice_auctionWises.Single(c => c.id == _id);
        obj.amount = _amount;
        db.ExecuteCommand("update CurrencyPrice_auctionWise set amount='" + obj.amount + "' where id='" + obj.id + "' ");
         //db.SubmitChanges();
        db.Refresh(RefreshMode.OverwriteCurrentValues, obj);
    }
}
public partial class TblCountry
{
    AuctionDataClassesDataContext db;
    public static List<TblCountry> GetList
    {
        get
        {
            AuctionDataClassesDataContext sdb = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
            List<TblCountry> _lst = sdb.TblCountries.ToList();
            return _lst;
        }
    }
   
       
}
public partial class clsMembershipPlan
{
    AuctionDataClassesDataContext db;
    public static List<clsMembershipPlan> GetList
    {
        get
        {
            AuctionDataClassesDataContext sdb = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
            List<clsMembershipPlan> _lst = sdb.clsMembershipPlans.Where(c => !c.Delete.Value).ToList();
            return _lst;
        }
    }
    public bool Exists()
    {
        return GetList.Exists(c => c.MembershipPlan == _MembershipPlan && !c.Delete.Value);
    }
    public void insert_Data()
    {
        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        _ActiveUser = AppDetails.GetActiveUser();
        _UserSystem = SystemDetails.GetUser_IP();
        _CreationDate = SystemDetails.IndiaNow;
        _ModificationDate = SystemDetails.IndiaNow;
        _Delete = false;
        db.clsMembershipPlans.InsertOnSubmit(this);
        db.SubmitChanges();
    }
    public void delete_Data()
    {
        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        clsMembershipPlan obj = db.clsMembershipPlans.Single(c => c.ID == ID);
        obj.Delete = true;
        obj.UserSystem = SystemDetails.GetUser_IP();
        obj.ModificationDate = SystemDetails.IndiaNow;
        obj.ActiveUser = AppDetails.GetActiveUser();
        db.SubmitChanges();
        db.Refresh(RefreshMode.OverwriteCurrentValues, obj);
    }
    public void update_Data()
    {
        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        clsMembershipPlan obj = db.clsMembershipPlans.Single(c => c.ID == _ID);
        obj.MembershipPlan = _MembershipPlan;
        obj.Price = _Price;
        obj.Tenure = _Tenure;
        obj.UserSystem = SystemDetails.GetUser_IP();
        obj.ModificationDate = SystemDetails.IndiaNow;
        obj.ActiveUser = AppDetails.GetActiveUser();
        db.SubmitChanges();
        db.Refresh(RefreshMode.OverwriteCurrentValues, obj);
    }
}
public partial class clsPremiumUser
{
    AuctionDataClassesDataContext db;
    public static List<clsPremiumUser> GetList
    {
        get
        {
            AuctionDataClassesDataContext sdb = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
            List<clsPremiumUser> _lst = sdb.clsPremiumUsers.Where(c => !c.Delete.Value).ToList();
            return _lst;
        }
    }
    public bool Exists()
    {
        return GetList.Exists(c => c.UserID == UserID && !c.Expired.Value && !c.Delete.Value);
    }
    public void insert_Data()
    {
        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        _ActiveUser = AppDetails.GetActiveUser();
        _UserSystem = SystemDetails.GetUser_IP();
        _CreationDate = SystemDetails.IndiaNow;
        _ModificationDate = SystemDetails.IndiaNow;
        _Delete = false;
        db.clsPremiumUsers.InsertOnSubmit(this);
        db.SubmitChanges();
    }
    public void delete_Data()
    {
        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        clsPremiumUser obj = db.clsPremiumUsers.Single(c => c.ID == ID);
        obj.Delete = true;
        obj.UserSystem = SystemDetails.GetUser_IP();
        obj.ModificationDate = SystemDetails.IndiaNow;
        obj.ActiveUser = AppDetails.GetActiveUser();
        db.SubmitChanges();
        db.Refresh(RefreshMode.OverwriteCurrentValues, obj);
    }
    public void update_Data()
    {
        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        clsPremiumUser obj = db.clsPremiumUsers.Single(c => c.ID == ID);
        obj.UserID = _UserID;
        obj.StartDate = _StartDate;
        obj.EndDate = _EndDate;
        obj.Remark = _Remark;
        obj.Expired = _Expired;
        obj.UserSystem = SystemDetails.GetUser_IP();
        obj.ModificationDate = SystemDetails.IndiaNow;
        obj.ActiveUser = AppDetails.GetActiveUser();
        db.SubmitChanges();
        db.Refresh(RefreshMode.OverwriteCurrentValues, obj);
    }
}
public partial class clsAdvertisement
{
    
    AuctionDataClassesDataContext db;
    public static List<clsAdvertisement> GetList
    {
        get
        {
            AuctionDataClassesDataContext sdb = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
            List<clsAdvertisement> lst = sdb.clsAdvertisements.Where(c => !c.Delete.Value).ToList();
            return lst;
        }
    }
    public void insert_Data()
    {
        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        _ActiveUser = AppDetails.GetActiveUser();
        _UserSystem = SystemDetails.GetUser_IP();
        _CreationDate = SystemDetails.IndiaNow;
        _ModificationDate = SystemDetails.IndiaNow;
        _Delete = false;
        db.clsAdvertisements.InsertOnSubmit(this);
        db.SubmitChanges();
    }
    public void delete_Data()
    {
        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        clsAdvertisement obj = db.clsAdvertisements.Single(c => c.ID == _ID);
        obj.ActiveUser = AppDetails.GetActiveUser();
        obj.UserSystem = SystemDetails.GetUser_IP();
        obj.ModificationDate = SystemDetails.IndiaNow;
        obj.Delete = true;
        db.SubmitChanges();
        db.Refresh(RefreshMode.OverwriteCurrentValues, obj);
    }
    public void update_Data()
    {
        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        clsAdvertisement obj = db.clsAdvertisements.Single(c => c.ID == _ID);
        obj.ActiveUser = AppDetails.GetActiveUser();
        obj.AdDescription = SanitizeInput.SanitizeText(_AdDescription);
        obj.AdImage = _AdImage;
        obj.AdLink = _AdLink;
        obj.AdPosition = _AdPosition;
        obj.ContactDetails = _ContactDetails;
        obj.ContactPerson = _ContactPerson;
        obj.EndDate = _EndDate;
        obj.StartDate = _StartDate;
        obj.Title = SanitizeInput.SanitizeText(_Title);        
        obj.UserSystem = SystemDetails.GetUser_IP();
        obj.ModificationDate = SystemDetails.IndiaNow;
        obj.Delete = false;
        db.SubmitChanges();
        db.Refresh(RefreshMode.OverwriteCurrentValues, obj);
    }
}
public partial class clsTncAccept
{
    AuctionDataClassesDataContext db;
    public static List<clsTncAccept> GetList
    {
        get
        {
            AuctionDataClassesDataContext sdb = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
            List<clsTncAccept> _lst = sdb.clsTncAccepts.Where(c => !c.Delete.Value).ToList();
            return _lst;
        }
    }
    public bool Exists()
    {
        return GetList.Exists(c => c.UserID == UserID && !c.Accept.Value && !c.Delete.Value);
    }
    public static bool UserExists(long eventId, long userId)
    {
        AuctionDataClassesDataContext sdb = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
       return sdb.clsTncAccepts.Any(c => c.UserID == userId && c.EventID == eventId && c.Accept.Value && !c.Delete.Value);
    }
    public void insert_Data()
    {
        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        _ActiveUser = AppDetails.GetActiveUser();
        _UserSystem = SystemDetails.GetUser_IP();
        _CreationDate = SystemDetails.IndiaNow;
        _ModificationDate = SystemDetails.IndiaNow;
        _Delete = false;
        db.clsTncAccepts.InsertOnSubmit(this);
        db.SubmitChanges();
    }
    public void delete_Data()
    {
        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        clsTncAccept obj = db.clsTncAccepts.Single(c => c.ID == ID);
        obj.Delete = true;
        obj.UserSystem = SystemDetails.GetUser_IP();
        obj.ModificationDate = SystemDetails.IndiaNow;
        obj.ActiveUser = AppDetails.GetActiveUser();
        db.SubmitChanges();
        db.Refresh(RefreshMode.OverwriteCurrentValues, obj);
    }
    public void update_Data()
    {
        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        clsTncAccept obj = db.clsTncAccepts.Single(c => c.ID == ID);
        obj.UserID = _UserID;
        obj.Accept = _Accept;
        obj.EventID= _EventID;
        obj.UserSystem = SystemDetails.GetUser_IP();
        obj.ModificationDate = SystemDetails.IndiaNow;
        obj.ActiveUser = AppDetails.GetActiveUser();
        db.SubmitChanges();
        db.Refresh(RefreshMode.OverwriteCurrentValues, obj);
    }
}
public partial class clsListing
{
    
    AuctionDataClassesDataContext db;
    public static List<clsListing> GetList
    {
        get
        {
            AuctionDataClassesDataContext sdb = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
            List<clsListing> lst = sdb.clsListings.Where(c => c.Delete == 0).ToList();
            return lst;
        }
    }
    public void insert_Data()
    {
        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        _ActiveUser = AppDetails.GetActiveUser();
        _UserSystem = SystemDetails.GetUser_IP();
        _CreationDate = SystemDetails.IndiaNow;
        _ModificationDate = SystemDetails.IndiaNow;
        _Delete = 0;
        db.clsListings.InsertOnSubmit(this);
        db.SubmitChanges();
    }
    public void update_Data()
    {
        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        clsListing obj = db.clsListings.Single(c => c.ID == ID);
        obj.ApproxWeight = _ApproxWeight;
        obj.Category = SanitizeInput.SanitizeText(_Category);
        obj.Condition = _Condition;
        obj.Contactdetails = _Contactdetails;
        obj.Description = SanitizeInput.SanitizeText(_Description);
        obj.EndDate = _EndDate;
        obj.ExpectedPrice = _ExpectedPrice;
        obj.ApprovedDate = _ApprovedDate;
        obj.ListedBy = _ListedBy;
        obj.ListingDate = _ListingDate;
        obj.ListingID = _ListingID;
        obj.Location = _Location;
        obj.FormLink = _FormLink;
        obj.ListingNo = _ListingNo;
        obj.Notes = _Notes;
        obj.Remarks = _Remarks;
        obj.SaleName = _SaleName;
        obj.Qty = _Qty;
        obj.UserID = _UserID;
        obj.Approved = _Approved;
        obj.Specifications = _Specifications;
        obj.ActiveUser = _ActiveUser;
        obj.StartDate = _StartDate;
        obj.UserSystem = _UserSystem;
        obj.ModificationDate = SystemDetails.IndiaNow;
        db.SubmitChanges();
        db.Refresh(RefreshMode.OverwriteCurrentValues, obj);
    }
    public long getNewID()
    {
        if (GetList.Count == 0)
            return 1;
        long id = GetList.Max(c => c.ListingID).Value;
        return id + 1;
    }
    public void delete_Data()
    {
        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        clsListing obj = db.clsListings.Single(c => c.ID == ID);
        obj.ActiveUser = AppDetails.GetActiveUser();
        obj.UserSystem = SystemDetails.GetUser_IP();
        obj.Delete = 1;
        obj.ModificationDate = SystemDetails.IndiaNow;
        db.SubmitChanges();
        db.Refresh(RefreshMode.OverwriteCurrentValues, obj);
    }
}
public partial class clsListingImage
{
    static List<clsListing> listings;
    static clsListingImage()
    {
        listings = clsListing.GetList;
    }
    AuctionDataClassesDataContext db;
    public string SaleName
    {
        get
        {
            clsListing e = listings.Find(c => c.ID == _ListingID);
            if (e == null)
                return "";
            else
                return e.SaleName;
        }  
    }
    public static List<clsListingImage> GetList
    {
        get
        {
            AuctionDataClassesDataContext sdb = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
            List<clsListingImage> _lst = sdb.clsListingImages.Where(c => !c.Delete.Value).ToList();
            return _lst;
        }
    }
    public void insert_Data()
    {
        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        _ActiveUser = AppDetails.GetActiveUser();
        _UserSystem = SystemDetails.GetUser_IP();
        _CreationDate = SystemDetails.IndiaNow;
        _Modificationdate = SystemDetails.IndiaNow;
        _Delete = false;
        db.clsListingImages.InsertOnSubmit(this);
        db.SubmitChanges();
    }
    public static void insert_BulkData(List<clsListingImage> objs)
    {
        string activeuser = AppDetails.GetActiveUser();
        string usersys = SystemDetails.GetUser_IP();
        AuctionDataClassesDataContext sdb = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        objs.ForEach(c =>
        {
            c.ActiveUser = activeuser;
            c.UserSystem = SystemDetails.GetUser_IP();
            c.CreationDate = SystemDetails.IndiaNow;
            c.Modificationdate = SystemDetails.IndiaNow;
            c.Delete = false;
        });
        sdb.clsListingImages.InsertAllOnSubmit(objs);
        sdb.SubmitChanges();
    }
    public void delete_Data()
    {
        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        clsListingImage obj = db.clsListingImages.Single(c => c.ID == _ID);
        db.clsListingImages.DeleteOnSubmit(obj);
        db.SubmitChanges();
    }
    public static void delete_ListingData(long EventId)
    {
        AuctionDataClassesDataContext sdb = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        List<clsListingImage> objs = sdb.clsListingImages.Where(c => c.ListingID == EventId).ToList();
        sdb.clsListingImages.DeleteAllOnSubmit(objs);
        sdb.SubmitChanges();
    }
   
    public void update_Data()
    {
        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        clsListingImage obj = db.clsListingImages.Single(c => c.ID == ID);
        obj.ActiveUser = AppDetails.GetActiveUser();
        obj.ListingID = _ListingID;
        obj.ImagePath = _ImagePath;
        obj.UserSystem = SystemDetails.GetUser_IP();
        obj.Modificationdate = SystemDetails.IndiaNow;
        db.SubmitChanges();
        db.Refresh(RefreshMode.OverwriteCurrentValues, obj);
    }
}
public class LoginUser
{
    public string username;
    public string userid;
    public DateTime loginTime;
    public string PersonName;
    public string IPAddress;
    public static void checkActiveUsers(List<LoginUser> users)
    {
        users.RemoveAll(l => l.loginTime.AddHours(6) < DateTime.Now);
    }
}
public partial class clsEMDDetail
{
    static List<clsEvent> events;
    AuctionDataClassesDataContext db;
    static clsEMDDetail()
    {
        events = clsEvent.GetList;
    }
    public string EventName
    {
        set { }
        get
        {
            clsEvent e = events.Find(c => c.ID == _EventID);
            if (e == null)
            {
                events = clsEvent.GetList;
                e = events.Find(c => c.ID == _EventID);
                if (e == null)
                    return "";
                else
                    return e.AuctionName;
            }
            else
                return e.AuctionName;
        }
    }
    public static List<clsEMDDetail> GetList
    {
        get
        {
            AuctionDataClassesDataContext sdb = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
            List<clsEMDDetail> lst = sdb.clsEMDDetails.Where(c => c.Delete == 0).ToList();
            return lst;
        }
    }
    public void insert_Data()
    {
        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        _ActiveUser = AppDetails.GetActiveUser();
        _UserSystem = SystemDetails.GetUser_IP();
        _CreationDate = SystemDetails.IndiaNow;
        _ModificationDate = SystemDetails.IndiaNow;
        _Delete = 0;
        db.clsEMDDetails.InsertOnSubmit(this);
        db.SubmitChanges();
    }
    public void update_Data()
    {
        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        clsEMDDetail obj = db.clsEMDDetails.Single(c => c.ID == _ID);

        obj.UserID = _UserID;
        obj.AccountHolderName = _AccountHolderName;
        obj.AmountDeposit = _AmountDeposit;
        obj.BankName = _BankName;
        obj.DepositMethod = _DepositMethod;
        obj.EventID = _EventID;
        obj.Remarks = _Remarks;
        obj.Screenshot = _Screenshot;
        obj.TransactionDate = _TransactionDate;
        obj.TransactionID = _TransactionID;
        obj.ActiveUser = _ActiveUser;
        obj.UserSystem = _UserSystem;
        obj.ModificationDate = SystemDetails.IndiaNow;
        db.SubmitChanges();
        db.Refresh(RefreshMode.OverwriteCurrentValues, obj);
    }
    public void delete_Data()
    {
        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        clsEMDDetail obj = db.clsEMDDetails.Single(c => c.ID == _ID);
        obj.Delete = 1;
        obj.ActiveUser = _ActiveUser;
        obj.UserSystem = _UserSystem;
        obj.ModificationDate = SystemDetails.IndiaNow;
        db.SubmitChanges();
        db.Refresh(RefreshMode.OverwriteCurrentValues, obj);
    }
}
public partial class clsSDDetail
{
    static List<clsEvent> events;
    static List<clsSubEvent> subEvents;
    AuctionDataClassesDataContext db;
    static clsSDDetail()
    {
        events = clsEvent.GetList;
        subEvents = clsSubEvent.GetList;
    }
    public string EventName
    {
        set { }
        get
        {
            clsEvent e = events.Find(c => c.ID == _EventID);
            if (e == null)
            {
                events = clsEvent.GetList;
                e = events.Find(c => c.ID == _EventID);
                if (e == null)
                    return "";
                else
                    return e.AuctionName;
            }
            else
                return e.AuctionName;
        }
    }
    public string SubEventName
    {
        set { }
        get
        {
            clsSubEvent e = subEvents.Find(c => c.ID == _SubEventID);
            if (e == null)
            {
                subEvents = clsSubEvent.GetList;
                e = subEvents.Find(c => c.ID == _SubEventID);
                if (e == null)
                    return "";
                else
                    return e.SubEventName;
            }
            else
                return e.SubEventName;
        }
    }
    public static List<clsSDDetail> GetList
    {
        get
        {
            AuctionDataClassesDataContext sdb = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
            List<clsSDDetail> lst = sdb.clsSDDetails.Where(c => c.Delete == 0).ToList();
            return lst;
        }
    }
    public void insert_Data()
    {
        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        _UserSystem = SystemDetails.GetUser_IP();
        _CreationDate = SystemDetails.IndiaNow;
        _ModificationDate = SystemDetails.IndiaNow;
        _Delete = 0;
        db.clsSDDetails.InsertOnSubmit(this);
        db.SubmitChanges();
    }
    public void update_Data()
    {
        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        clsSDDetail obj = db.clsSDDetails.Single(c => c.ID == _ID);

        obj.UserID = _UserID;
        obj.AccountHolderName = _AccountHolderName;
        obj.AmountDeposit = _AmountDeposit;
        obj.BankName = _BankName;
        obj.DepositMethod = _DepositMethod;
        obj.EventID = _EventID;
        obj.SubEventID = _SubEventID;
        obj.status = _status;
        obj.Remarks = _Remarks;
        obj.Screenshot = _Screenshot;
        obj.TransactionDate = _TransactionDate;
        obj.TransactionID = _TransactionID;
        obj.UserSystem = _UserSystem;
        obj.ModificationDate = SystemDetails.IndiaNow;
        db.SubmitChanges();
        db.Refresh(RefreshMode.OverwriteCurrentValues, obj);
    }
    public void delete_Data()
    {
        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        clsSDDetail obj = db.clsSDDetails.Single(c => c.ID == _ID);
        obj.Delete = 1;
        obj.UserSystem = _UserSystem;
        obj.ModificationDate = SystemDetails.IndiaNow;
        db.SubmitChanges();
        db.Refresh(RefreshMode.OverwriteCurrentValues, obj);
    }
}

public partial class clsGatewayPayment
{
    static List<clsEvent> events;
    AuctionDataClassesDataContext db;
    static clsGatewayPayment()
    {
        events = clsEvent.GetList;

    }
    public string EventName
    {
        set { }
        get
        {
            clsEvent e = events.Find(c => c.ID == _EventId);
            if (e == null)
            {
                events = clsEvent.GetList;
                e = events.Find(c => c.ID == _EventId);
                if (e == null)
                    return "";
                else
                    return e.AuctionName;
            }
            else
                return e.AuctionName;
        }
    }
    

    public static List<clsGatewayPayment> GetList
    {
        get
        {
            AuctionDataClassesDataContext sdb = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
            List<clsGatewayPayment> lst = sdb.clsGatewayPayments.ToList();
            return lst;
        }
    }
    public void insert_Data()
    {
        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);        
        _CreatedOn = SystemDetails.IndiaNow;
        _UpdatedOn = SystemDetails.IndiaNow;
        db.clsGatewayPayments.InsertOnSubmit(this);
        db.SubmitChanges();
    }
    public void update_Data()
    {
        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        clsGatewayPayment obj = db.clsGatewayPayments.Single(c => c.Id == _Id);

        obj.OrderId = _OrderId;
        obj.EventId = _EventId;
        obj.SubEventId = _SubEventId;
        obj.Amount = _Amount;
        obj.GatewayTransactionId = _GatewayTransactionId;
        obj.UserId = _UserId;
        obj.RefundAmount = _RefundAmount;
        obj.RefundedOn = _RefundedOn;
        obj.RefundStatus = _RefundStatus;
        obj.RefundTransactionId = _RefundTransactionId;
        obj.PaymentStatus = _PaymentStatus;
        obj.UpdatedOn = SystemDetails.IndiaNow;
        db.SubmitChanges();
        db.Refresh(RefreshMode.OverwriteCurrentValues, obj);
    }
   
}

public partial class clsEventTaxesAndEmd
{
    static List<clsEvent> events;
    static List<clsSubEvent> subEvents;
    AuctionDataClassesDataContext db;
    static clsEventTaxesAndEmd()
    {
        events = clsEvent.GetList;
        subEvents = clsSubEvent.GetList;
    }
    public string EventName
    {
        set { }
        get
        {
            clsEvent e = events.Find(c => c.ID == _EventId);
            if (e == null)
            {
                events = clsEvent.GetList;
                e = events.Find(c => c.ID == _EventId);
                if (e == null)
                    return "";
                else
                    return e.AuctionName;
            }
            else
                return e.AuctionName;
        }
    }
    public string SubEventName
    {
        set { }
        get
        {
            clsSubEvent e = subEvents.Find(c => c.ID == _SubEventId);
            if (e == null)
            {
                subEvents = clsSubEvent.GetList;
                e = subEvents.Find(c => c.ID == _SubEventId);
                if (e == null)
                    return "";
                else
                    return e.SubEventName;
            }
            else
                return e.SubEventName;
        }
    }

    public static List<clsEventTaxesAndEmd> GetList
    {
        get
        {
            AuctionDataClassesDataContext sdb = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
            List<clsEventTaxesAndEmd> lst = sdb.clsEventTaxesAndEmds.ToList();
            return lst;
        }
    }
    public void insert_Data()
    {
        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        _CreatedOn = SystemDetails.IndiaNow;
        _UpdatedOn = SystemDetails.IndiaNow;
        db.clsEventTaxesAndEmds.InsertOnSubmit(this);
        db.SubmitChanges();
    }
    public void update_Data()
    {
        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
        clsEventTaxesAndEmd obj = db.clsEventTaxesAndEmds.Single(c => c.Id == _Id);

       
        obj.EventId = _EventId;
        obj.SubEventId = _SubEventId;
        obj.EmdAmount = _EmdAmount;
        obj.GST = _GST;
        obj.CGST = _CGST;
        obj.Status = _Status;
        obj.UpdatedOn = SystemDetails.IndiaNow;
        db.SubmitChanges();
        db.Refresh(RefreshMode.OverwriteCurrentValues, obj);
    }

}
public partial class tblcareer
{
    AuctionDataClassesDataContext db;

  
   
    
    public static List<tblcareer> GetList
    {
        get
        {
            AuctionDataClassesDataContext sdb = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
            List<tblcareer> _lst = sdb.tblcareers.ToList();
            return _lst;
        }
    }
    public void insert_Data()
    {
        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
       
        _datetime = SystemDetails.IndiaNow;
        _status = 1;
        db.tblcareers.InsertOnSubmit(this);
        db.SubmitChanges();
    }
   
    
}
public partial class tblcontact
{
    AuctionDataClassesDataContext db;




    public static List<tblcontact> GetList
    {
        get
        {
            AuctionDataClassesDataContext sdb = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);
            List<tblcontact> _lst = sdb.tblcontacts.ToList();
            return _lst;
        }
    }
    public void insert_Data()
    {
        db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString);

        _datetime = SystemDetails.IndiaNow;
        _sts = 1;
        db.tblcontacts.InsertOnSubmit(this);
        db.SubmitChanges();
    }


}
public static class SanitizeInput
{
    //public string Sanitize(string input)
    //{
    //    if (string.IsNullOrEmpty(input)) return input;

    //    return input.Replace("'", "''")
    //                .Replace("insert", "")
    //                .Replace("update", "")
    //                .Replace("delete", "")
    //                .Replace("trucate", "")
    //                .Replace("drop", "")
    //                .Trim();
    //}

    #region Text
    public static string SanitizeText(string input)
    {
        if (string.IsNullOrWhiteSpace(input)) return "";

        // Basic SQL Injection prevention
        input = input.Replace("'", "''");

        // Remove common SQL keywords
        input = Regex.Replace(input, @"\b(and|or|select|where|insert|update|delete|drop|truncate|exec|execute|alter|create|shutdown)\b", "", RegexOptions.IgnoreCase);

        // Remove common Remote Parameter commands
        input = Regex.Replace(input, @"\b(dir|cd|ipconfig|systeminfo|tasklist|taskkill|netstat|ping|tracert|nslookup|netsh|copy|del|ren|type|attrib|cipher|shutdown|gpupdate|sfc|chkdsk|regedit|mstsc|msg|qappsrv|qprocess|quser|Enter-PSSession|Get-Command|Invoke-Command)\b", "", RegexOptions.IgnoreCase);

        // Remove any dangerous characters
        input = Regex.Replace(input, @"[^\w\s@\-.,/]", ""); // Allow only letters, digits, space, @ - . ,

        return input.Trim();
    }
    public static void SanitizeText_TextBox(params TextBox[] textBoxList)
    {
        foreach (TextBox textBox in textBoxList)
        {
            try
            {
                textBox.Text = SanitizeText(textBox.Text);
            }
            catch (Exception ex) { }
        }
    }
    public static void SanitizeText_HtmlInputText(params HtmlInputText[] textBoxList)
    {
        foreach (HtmlInputText textBox in textBoxList)
        {
            try
            {
                textBox.Value = SanitizeText(textBox.Value);
            }
            catch (Exception ex) { }
        }
    }
    public static void SanitizeText_HtmlTextArea(params HtmlTextArea[] textBoxList)
    {
        foreach (HtmlTextArea textBox in textBoxList)
        {
            try
            {
                textBox.Value = SanitizeText(textBox.Value);
            }
            catch (Exception ex) { }
        }
    }
    public static void SanitizeText_Label(params Label[] textBoxList)
    {
        foreach (Label textBox in textBoxList)
        {
            try
            {
                textBox.Text = SanitizeText(textBox.Text);
            }
            catch (Exception ex) { }
        }
    }
    #endregion

    #region Email
    public static string SanitizeEmail(string input)
    { 
        if (string.IsNullOrWhiteSpace(input)) return "";

        // Allow only typical email characters
        input = Regex.Replace(input, @"[^a-zA-Z0-9@._\-]", "");

        return input.Trim();
    }
    public static void SanitizeEmail_TextBox(params TextBox[] textBoxList)
    {
        foreach (TextBox textBox in textBoxList)
        {
            try
            {
                textBox.Text = SanitizeEmail(textBox.Text);
            }
            catch (Exception ex) { }
        }
    }
    public static void SanitizeEmail_HtmlInputText(params HtmlInputText[] textBoxList)
    {
        foreach (HtmlInputText textBox in textBoxList)
        {
            try
            {
                textBox.Value = SanitizeEmail(textBox.Value);
            }
            catch (Exception ex) { }
        }
    }
    #endregion

    #region Number
    public static string SanitizeNumber(string input)
    {
        if (string.IsNullOrWhiteSpace(input)) return "";

        // Allow only digits
        input = Regex.Replace(input, @"[^\d]", "");

        return input.Trim();
    }
    public static void SanitizeNumber_TextBox(params TextBox[] textBoxList)
    {
        foreach (TextBox textBox in textBoxList)
        {
            try
            {
                textBox.Text = SanitizeNumber(textBox.Text);
            }
            catch (Exception ex) { }
        }
    }
    public static void SanitizeNumber_HtmlInputText(params HtmlInputText[] textBoxList)
    {
        foreach (HtmlInputText textBox in textBoxList)
        {
            try
            {
                textBox.Value = SanitizeNumber(textBox.Value);
            }
            catch (Exception ex) { }
        }
    }
    #endregion

    #region Dropdown
    public static string SanitizeDropdown(string input)
    {
        if (string.IsNullOrWhiteSpace(input)) return "";

        // Allow only letters, numbers, hyphens, underscores
        input = Regex.Replace(input, @"[^\w\-]", "");

        return input.Trim();
    }
    public static void SanitizeDropdown(params DropDownList[] dropDownList)
    {
        foreach (DropDownList ddl in dropDownList)
        {
            try
            {
                ddl.SelectedItem.Text = SanitizeDropdown(ddl.SelectedItem.Text);
            }
            catch (Exception ex) { }
        }
    }
    #endregion

    #region Fax
    public static string SanitizeFax(string input)
    {
        if (string.IsNullOrWhiteSpace(input)) return "";

        // Allow only digits, +, -, space, and parentheses
        input = Regex.Replace(input, @"[^0-9\+\-\s\(\)]", "");

        return input.Trim();
    }
    public static void SanitizeFax_TextBox(params TextBox[] textBoxList)
    {
        foreach (TextBox textBox in textBoxList)
        {
            try
            {
                textBox.Text = SanitizeFax(textBox.Text);
            }
            catch (Exception ex) { }
        }
    }
    public static void SanitizeFax_HtmlInputText(params HtmlInputText[] textBoxList)
    {
        foreach (HtmlInputText textBox in textBoxList)
        {
            try
            {
                textBox.Value = SanitizeFax(textBox.Value);
            }
            catch (Exception ex) { }
        }
    }
    #endregion 

    #region Url
    public static string SanitizeUrl(string inputUrl)
    {
        Uri uriResult;

        if (Uri.TryCreate(inputUrl, UriKind.Absolute, out uriResult))
        {
            // Allow only HTTP and HTTPS
            if (uriResult.Scheme == Uri.UriSchemeHttp || uriResult.Scheme == Uri.UriSchemeHttps)
            {
                return uriResult.ToString().Trim();
            }
        }
        return null; // or handle invalid URL appropriately
    }
    public static void SanitizeUrl_TextBox(params TextBox[] textBoxList)
    {
        foreach (TextBox textBox in textBoxList)
        {
            try
            {
                textBox.Text = SanitizeUrl(textBox.Text);
            }
            catch (Exception ex) { }
        }
    }
    public static void SanitizeUrl_HtmlInputText(params HtmlInputText[] textBoxList)
    {
        foreach (HtmlInputText textBox in textBoxList)
        {
            try
            {
                textBox.Value = SanitizeUrl(textBox.Value);
            }
            catch (Exception ex) { }
        }
    }
    #endregion

    #region Password
    public static string SanitizePassword(string input)
    {
        if (string.IsNullOrWhiteSpace(input)) return "";

        // Remove common SQL keywords
        input = Regex.Replace(input, @"\b(and|or|select|where|insert|update|delete|drop|truncate|exec|execute|alter|create|shutdown)\b", "", RegexOptions.IgnoreCase);

        // Remove common Remote Parameter commands
        input = Regex.Replace(input, @"\b(dir|cd|ipconfig|systeminfo|tasklist|taskkill|netstat|ping|tracert|nslookup|netsh|copy|del|ren|type|attrib|cipher|shutdown|gpupdate|sfc|chkdsk|regedit|mstsc|msg|qappsrv|qprocess|quser|Enter-PSSession|Get-Command|Invoke-Command)\b", "", RegexOptions.IgnoreCase);

        return input.Trim();
    }

    public static void SanitizePassword_TextBox(params TextBox[] textBoxList)
    {
        foreach (TextBox textBox in textBoxList)
        {
            try
            {
                textBox.Text = SanitizePassword(textBox.Text);
            }
            catch (Exception ex) { }
        }
    }
    public static void SanitizePassword_HtmlInputText(params HtmlInputText[] textBoxList)
    {
        foreach (HtmlInputText textBox in textBoxList)
        {
            try
            {
                textBox.Value = SanitizePassword(textBox.Value);
            }
            catch (Exception ex) { }
        }
    }
    public static void SanitizePassword_Label(params Label[] textBoxList)
    {
        foreach (Label textBox in textBoxList)
        {
            try
            {
                textBox.Text = SanitizePassword(textBox.Text);
            }
            catch (Exception ex) { }
        }
    }
    #endregion
}
