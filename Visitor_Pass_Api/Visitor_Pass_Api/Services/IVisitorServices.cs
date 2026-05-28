using Microsoft.AspNetCore.Mvc;
using System.Data;
using Visitor_Pass_Api.View_Models;

namespace Visitor_Pass_Api.Services
{
	public interface IVisitorServices
	{

		#region Visitor


		Task<VisitorViewModel> AddUpdateVisitor(VisitorViewModel VisitorVm);
		Task<IList<VisitorViewModel>> SearchVisitor(string SearchTerm);


		#endregion Visitor

		#region VisitTimeline
		Task<VisitTimelineViewModel> AddCheckIn(CheckInRequest request);
		Task<VisitTimelineViewModel> AddCheckOut(CheckOutRequest request);

		#endregion VisitTimeline

		#region Visit Request
		Task<IList<VisitRequestViewModel>> DepartmentVisitReport(int DeptID, DateTime StartDate,DateTime EndDate);
		Task<VisitDetailResponse> GetVisitDetail(int VisitID);
		Task<IList<VisitRequestViewModel>> SendApprovalRequest(int VisitID, int SentBySecurityID, int IsEmergency,string EmergencyReason, int TokenValidMinutes);
		Task<IList<VisitRequestViewModel>> ProcessEmailApproval(string Token, string Decision, string RejectionReason);
		Task<IList<VisitRequestViewModel>> HostRaisesEmergencyVisit(int VisitorID, [FromQuery] string FullName, [FromQuery] string MobileNumber, string Email,	string Company,int IDProofTypeID, string IDNumber ,string VehicleNumber ,int UnitID ,int DeptID ,int GateID, string PurposeOfVisit , string EmergencyReason, int HostUserID);

		//DASHBOARD
		//Task<IList<VisitRequestViewModel>> GetVisitorDashboard (int Unitid, string SearchText, string StatusFilter, DateOnly FromDate, DateOnly ToDate, int PageNumber, int PageSize);
		Task<IEnumerable<VisitorDashboardViewModel>> GetVisitorDashboard(int? Unitid, string? SearchText, DateTime? FromDate,DateTime? ToDate);

		Task<VisitorActionsViewModel> GetVisitorActions(int? VisitID);


		#endregion Visit Request

		#region Gate

		Task<IList<DropdownVM>> GET_GateDD();
		#endregion Gate


	}
}
