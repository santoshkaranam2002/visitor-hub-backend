namespace Visitor_Pass_Api.View_Models
{
	public class LiveLinkViewModel
	{

		//Live link
		public string LiveLink { get; set; } = "http://dms1.thekgtech.com/";

		//Gmail
		public string SMPTServer { get; set; } = "smtp.gmail.com";
		public int SMPTSPort { get; set; } = 587;
		public string SMPTSUsername { get; set; } = "ybhanuaa@gmail.com";
		public string SMPTSPassword { get; set; } = "znsipawuembwcdqp";
		public string FromEmail { get; set; } = "xxxxx@gmail.com";
		public string EncryptionType { get; set; }

		// Live DB Connection for  Attachmentd
		public string DefaultConnection { get; set; } = @"Data Source =SQL6028.site4now.net; Initial Catalog=db_ac0c7d_dmsvendortest; User ID = db_ac0c7d_dmsvendortest_admin; password = dbserver@123;Connection Timeout=1200;";

		//=================================================================================================

		////Local DB Connection for  Attachmentd
		//public string LiveLink { get; set; } = "https://localhost:7289/";

		////Gmail
		//public string SMPTServer { get; set; } = "smtp.gmail.com";
		//public int SMPTSPort { get; set; } = 587;
		//public string SMPTSUsername { get; set; } = "ybhanuaa@gmail.com";
		//public string SMPTSPassword { get; set; } = "znsipawuembwcdqp";
		//public string FromEmail { get; set; } = "xxxxx@gmail.com";
		//public string EncryptionType { get; set; }

		////public string DefaultConnection { get; set; } = @"Data Source=DESKTOP-FHCP932;Initial Catalog=DMS_ATTACHMENTS@21-03-26;Integrated Security=True;";
		//public string DefaultConnection { get; set; } = @"Data Source=DESKTOP-A4FBRDT;Initial Catalog=DMS;Integrated Security=True;";

		//=========================================================================================================================================================

		// Server link
		//public string LiveLink { get; set; } = "http://192.168.2.208:8082/";

		////OutLook
		//public string SMPTServer { get; set; } = "smtp.office365.com";
		//public int SMPTSPort { get; set; } = 587; // Port 587 for STARTTLS encryption
		//public string SMPTSUsername { get; set; } = "commercial.hnp@hindujagroup.com";
		//public string SMPTSPassword { get; set; } = "Z)260094240376ok";
		//public string FromEmail { get; set; } = "commercial.hnp@hindujagroup.com";
		//public string EncryptionType { get; set; } = "STARTTLS"; // Explicit encryption type specification

		// Server DB Connection for  Attachments
		//public string DefaultConnection { get; set; } = @"Data Source = HNP-DMS-SERVER; Initial Catalog=DMS_ATTACHMENTS; User ID = SA; password = dbserver@123;Connection Timeout=1200;";

		//END Server link
	}
}