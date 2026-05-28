using Microsoft.AspNetCore.Mvc;
using System.Data;
using System.Data.SqlClient;
using Visitor_Pass_Api.Pages;
using Visitor_Pass_Api.Services;
using Visitor_Pass_Api.View_Models;

namespace Visitor_Pass_Api.Controllers.Visitor_Controller
{
	[Route("api/[controller]")]
	[ApiController]

	public class VisitorModuleController : Controller
	{
		private IVisitorServices VisitorServices { get; set; }
		public VisitorModuleController(IVisitorServices _VisitorServices)
		{
			VisitorServices = _VisitorServices;
		}
		public SendMailConfig sendMailConfig = new SendMailConfig();
		#region Visitor

		[HttpPost]
		[Route("AddUpdateVisitor")]
		[Consumes("multipart/form-data")]
		public async Task<IActionResult> AddUpdateVisitor([FromForm] VisitorViewModel visitorVm, IFormFile? photo)
		{
			try
			{
				if (photo != null && photo.Length > 0)
				{
					string folderPath = Path.Combine(
						Directory.GetCurrentDirectory(),
						"wwwroot/VisitorPhotos");

					if (!Directory.Exists(folderPath))
						Directory.CreateDirectory(folderPath);

					string fileName =
						Guid.NewGuid().ToString() +
						Path.GetExtension(photo.FileName);

					string fullPath = Path.Combine(folderPath, fileName);

					using (var stream = new FileStream(fullPath, FileMode.Create))
					{
						await photo.CopyToAsync(stream);
					}

					visitorVm.PhotoPath = "/VisitorPhotos/" + fileName;
				}

				var result = await VisitorServices.AddUpdateVisitor(visitorVm);

				return Ok(new ApiResponse<VisitorViewModel>
				{
					Status = 200,
					Response = result
				});
			}
			catch (Exception ex)
			{
				return BadRequest(ex.Message);
			}
		}
		[HttpGet("SearchVisitor/{SearchTerm}")]
		public async Task<IActionResult> SearchVisitor(string SearchTerm)
		{
			var result = await VisitorServices.SearchVisitor(SearchTerm);
			return Ok(result);
		}
		#endregion Visitor

		#region VisitTimeline

		//[HttpPost]
		//[Route("AddCheckIn")]
		//public async Task<IActionResult> AddCheckIn(VisitTimelineViewModel VisitTime)
		//{
		//	var result = await VisitorServices.AddCheckIn(new VisitTimelineViewModel
		//	{
		//		VisitID = VisitTime.VisitID,
		//		CheckInByUserID = VisitTime.CheckInByUserID
		//	});

		//	if (result == null)
		//		return BadRequest("Check-in failed. Verify visit status and approval.");

		//	return Ok(result);
		//}

		[HttpPost]
		[Route("AddCheckIn")]
		public async Task<IActionResult> AddCheckIn(CheckInRequest request)
		{
			try
			{
				var result = await VisitorServices.AddCheckIn(request);

				if (result == null)
				{
					return BadRequest(new
					{
						message = "Check-in failed."
					});
				}

				return Ok(result);
			}
			catch (SqlException ex) when (ex.Number == 50002)
			{
				return BadRequest(new
				{
					message = ex.Message
				});
			}
			catch (Exception ex)
			{
				return StatusCode(500, new
				{
					message = "Unexpected error.",
					detail = ex.Message
				});
			}
		}

		[HttpPost]
		[Route("AddCheckOut")]
		public async Task<IActionResult> AddCheckOut(CheckOutRequest request)
		{
			try
			{
				var result = await VisitorServices.AddCheckOut(request);

				if (result == null)
				{
					return BadRequest(new
					{
						message = "Check-out failed."
					});
				}

				return Ok(result);
			}
			catch (SqlException ex) when (ex.Number == 50003)
			{
				return BadRequest(new
				{
					message = ex.Message
				});
			}
			catch (Exception ex)
			{
				return StatusCode(500, new
				{
					message = "Unexpected error.",
					detail = ex.Message
				});
			}
		}
		#endregion VisitTimeline

		#region Visit Request

		[HttpGet("DepartmentVisitReport")]
		public async Task<IActionResult> DepartmentVisitReport(int DeptID,[FromQuery] DateTime StartDate, [FromQuery] DateTime EndDate)
		{
			var result = await VisitorServices.DepartmentVisitReport(DeptID, StartDate, EndDate);
			return Ok(result);
		}

		[HttpGet("GetVisitDetail/{VisitID}")]
		public async Task<IActionResult> GetVisitDetail(int VisitID)
		{
			var result = await VisitorServices.GetVisitDetail(VisitID);
			return Ok(result);
		}

		[HttpGet("SendApprovalRequest")]
		public async Task<IActionResult> SendApprovalRequest(int VisitID, int SentBySecurityID, int IsEmergency,string EmergencyReason, int TokenValidMinutes)
		{
			var result = await VisitorServices.SendApprovalRequest(VisitID, SentBySecurityID, IsEmergency , EmergencyReason ,TokenValidMinutes);
			return Ok(result);
		}

		[HttpGet("ProcessEmailApproval")]
		public async Task<IActionResult> ProcessEmailApproval(string Token, [FromQuery] string Decision, [FromQuery] string RejectionReason)
		{
			var result = await VisitorServices.ProcessEmailApproval(Token, Decision, RejectionReason);
			return Ok(result);
		}

		[HttpGet("HostRaisesEmergencyVisit")]
		public async Task<IActionResult> HostRaisesEmergencyVisit(int VisitorID, [FromQuery] string FullName, [FromQuery] string MobileNumber, string Email,
			string Company, int IDProofTypeID, string IDNumber, string VehicleNumber, int UnitID, int DeptID, int GateID, string PurposeOfVisit, string EmergencyReason, int HostUserID)
		{
			var result = await VisitorServices.HostRaisesEmergencyVisit(VisitorID, FullName, MobileNumber, Email, Company, IDProofTypeID, IDNumber, VehicleNumber, UnitID, DeptID, GateID, PurposeOfVisit, EmergencyReason, HostUserID);
			return Ok(result);
		}



		//[HttpGet]
		//[Route("GetVisitorDashboard")]
		//public async Task<IActionResult> GetVisitorDashboard(
		//[FromQuery] int? Unitid,
		//[FromQuery] string? SearchText,
		//[FromQuery] string? StatusFilter,
		//[FromQuery] DateTime? FromDate,
		//[FromQuery] DateTime? ToDate)
		//{
		//	var result = await VisitorServices.GetVisitorDashboard(
		//		Unitid, SearchText, StatusFilter,
		//		FromDate, ToDate);

		//	return Ok(new ApiResponse<VisitorDashboardResponseViewModel>
		//	{
		//		Status = 200,
		//		Response = result
		//	});
		//}

		[HttpGet]
		[Route("GetVisitorDashboard")]
		public async Task<IActionResult> GetVisitorDashboard(int? Unitid, string? SearchText, DateTime? FromDate,DateTime? ToDate)
		{
			var result = await VisitorServices.GetVisitorDashboard(
				Unitid,
				SearchText,
				FromDate,
				ToDate
			);

			return Ok(result);
		}

		[HttpGet]
		[Route("GetVisitorActions")]
		public async Task<IActionResult> GetVisitorActions([FromQuery] int? VisitID)
		{
			var result = await VisitorServices.GetVisitorActions(VisitID);
			return Ok(new ApiResponse<VisitorActionsViewModel>
			{
				Status = 200,
				Response = result
			});
		}
		#endregion Visit Request

		#region Gate

		[HttpGet]
		[Route("GET_GateDD")]
		public async Task<IActionResult> GET_GateDD()
		{
			var result = await VisitorServices.GET_GateDD();
			return Ok(result);
		}

		#endregion Gate

		#region Send Email
		[HttpGet]
		[Route("SendMail/{fromEmail}/{toEmail}/{VisitorName}")]
		public async Task<IActionResult> SendMail(string fromEmail, string toEmail,string VisitorName)
		{
			var result = await sendMailConfig.SendMail(fromEmail, toEmail, VisitorName);

			return Ok(result);
		}
		#endregion Send Email
	}
}
