using System.Net;
using System.Net.Mail;
using System.Reflection;
using Visitor_Pass_Api.View_Models;

namespace Visitor_Pass_Api.Pages
{
	public class SendMailConfig
	{
		public LiveLinkViewModel liveLinkViewModel { get; set; } = new LiveLinkViewModel();
		private bool IsValidEmail(string email)
		{
			try
			{
				var mailAddress = new MailAddress(email);
				return true;
			}
			catch
			{
				return false;
			}
		}
		public async Task<string> SendMail(string fromEmailId, string toEmail,string VisitorName,string emailType = "Email")
		{
			try
			{
				// Validate the email address
				if (!IsValidEmail(fromEmailId))
				{
					return "Invalid Fromemail address.";
				}
				if (!IsValidEmail(toEmail))
				{
					return "Invalid Toemail address.";
				}

				//Credentials

				string smtpServer = liveLinkViewModel.SMPTServer;
				int smtpPort = liveLinkViewModel.SMPTSPort;
				string smtpUsername = liveLinkViewModel.SMPTSUsername;
				string smtpPassword = liveLinkViewModel.SMPTSPassword;
				string fromEmail = liveLinkViewModel.FromEmail;  // Must be same as username for Office 365
				string encryptionType = liveLinkViewModel.EncryptionType; // Explicit encryption type specification

				string subject = $"Seeking Permission for {VisitorName}";
				int year = DateTime.Now.Year;
				string body = null;


				//Create the email body with a button

				string link = liveLinkViewModel.LiveLink; // Live link

				string Viewlink = $"{liveLinkViewModel.LiveLink}";
                string sendername = $"{fromEmailId}";

				if (emailType == "Email") //Clarify
				{
					
					body = $@"
                          <html>
                          <head>

                          <style>
                                  body {{ font - family: Arial, sans-serif;
                                      color: #333333;
                                      line-height: 1.6;
                                      padding: 20px;
                                  }}
                                  .container {{ max - width: 600px;
                                      margin: 0 auto;
                                      border: 1px solid #e0e0e0;
                                      border-radius: 8px;
                                      padding: 20px;
                                      background-color: #f9f9f9;
                                  }}
                                  .header {{ text - align: center;
                                      padding-bottom: 20px;
                                      border-bottom: 1px solid #e0e0e0;
                                  }}
                                  .header h1 {{ font - size: 24px;
                                      margin: 0;
                                      color: #4c5daf;
                                  }}
                                  .content {{ padding: 20px 0;
                                  }}
                                  .content p {{ margin: 0 0 20px 0;
                                  }}
                                  .button-container {{ text - align: center;
                                      margin: 30px 0;                                
                                  }}
                                  .review_btn {{ color: #fff !important;
                                  }}
                                  .button {{ display: inline-block;
                                      padding: 10px 20px;
                                      font-size: 16px;
                                      color: white;
                                      background-color: #4c5daf;
                                      text-decoration: none;
                                      border-radius: 5px;
                                  }}
                                  .footer {{ text - align: center;
                                      font-size: 12px;
                                      color: #777777;
                                      border-top: 1px solid #e0e0e0;
                                      padding-top: 20px;
                                      margin-top: 20px;
                                  }}

                                  .text-center {{ text - align: center;
                                  }}
                                  .imp-note {{ font - size: 24px;
                                      margin: 0px 0px 4px 0px;
                                      color: #4c5daf;
                                  }}

                                  .brand-header {{ display: flex;
                                          align-items: center;
                                          gap: 18px;
                                  }}
                                  .brand-addr {{ width: 90%;
                                      margin: 0 auto;
                                      line-height: 1.4;
                                  }}


                           </style>

                          </head>
                          <body>
                              <div class='container'>     


                                      <div class='header'>
                                          <div class='brand-header'>
                                              <img src='https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcQiFnG910Y5MrrTJB5l2LIYbyyIYpemsMc3Dw&s' alt='brand logo' class='brand-logo-fix' style='width: 85px;'>

                                             <div class='brand-name''>
                                                  <h1 class='b-text'>Hinduja National Power Corporation Ltd</h1>
                                                  <p class='brand-addr'><small>Palavalasa Village
                                                      T.Devada Post,
                                                      Steel Plant (Sub office),
                                                      Pedagantayada Mandal,
                                                      Visakhapatnam-530031, A.P India</small>
                                                  </p>
                                              </div>
                                          </div>
                                      </div>

                                  <div class='content'> 
                                           <p>VisitorName : {VisitorName}</p>                                            		                              		                                                                   
                                      <p>Please check the details by clicking the button below:</p>
                                      <div class='button-container'>
                                          <a href='{Viewlink}' class='button review_btn'>View</a>
                                      </div>
                                      <p>IF YOU HAVE ANY QUERIES, feel free to contact our support team.</p>
                                      <p>Best regards</p>
                                      <p>{sendername}</p>
                                  </div>
                                  <div class='footer'>
                                      <p>&copy; {year} HNPCL. All rights reserved.</p>
                                  </div>
                              </div>
                          </body>
                      </html>";
				}	
                
				var client = new SmtpClient(smtpServer, smtpPort)
				{
					UseDefaultCredentials = false,
					Credentials = new NetworkCredential(smtpUsername, smtpPassword),
					EnableSsl = true
				};

				var mailMessage = new MailMessage
				{
					From = new MailAddress(fromEmail),
					Subject = subject,
					Body = body,
					IsBodyHtml = true
				};

				// Use the email provided by the user
				mailMessage.To.Add(toEmail);

				// Send the email asynchronously
				await client.SendMailAsync(mailMessage);

				return "Email sent successfully.";

			}
			catch (SmtpException smtpEx)
			{
				return $"SMTP Error: {smtpEx.Message}";
			}
			catch (Exception ex)
			{
				return $"An error occurred: {ex.Message}";
			}
		}
	}
}
