using System;

namespace Visitor_Pass_Api.View_Models
{

	public class VisitorViewModel
	{
		// Visitor info
			public int VisitorID { get; set; }
			public string? VisitorCode { get; set; }
			public string FullName { get; set; } = "";
			public string MobileNumber { get; set; } = "";
			public string? Email { get; set; }
			public string? Company { get; set; }
			public string? Address { get; set; }
			public int? IDProofTypeID { get; set; }
			public string? IDNumber { get; set; }
			public string? VehicleNumber { get; set; }
			public string? PhotoPath { get; set; }   // ← was string, now string?
			public bool IsBlacklisted { get; set; }
			public string? Message { get; set; }

			// Visit details
			public int UnitID { get; set; }
			public int DeptID { get; set; }
			public int? GateID { get; set; }
			public int? PersonToMeetUserID { get; set; }
			public string? PersonToMeetName { get; set; }
			public string? PurposeOfVisit { get; set; }
			public string? VisitType { get; set; }
			public DateTime StartDate { get; set; }
			public DateTime EndDate { get; set; }
			public int CreatedByUserID { get; set; }

			// Verification
			public string? TeamMembersJson { get; set; }
			public string? DevicesJson { get; set; }
		
	}

	public class  VisitTeamMemberViewModel
	{
		public int TeamMemberID { get; set; }
		public int VisitID { get; set; }
		public string MemberName { get; set; }
		public string IDProofType { get; set; }
		public string IDNumber { get; set; }

		
	}

	public class  VisitDeviceViewModel
	{
		public int DeviceID { get; set; }
		public string DeviceType { get; set; }
		public string SerialNumber { get; set; }	
	    public int VisitID { get; set; }
		

	}

	public class VisitRequestViewModel
	{
		public int VisitID { get; set; }
		public string VisitorCode { get; set; }
		public string FullName { get; set; }
		public string MobileNumber { get; set; }
		public string Company { get; set; }
		public string Address { get; set; }
		public string IDProofType { get; set; }
		public string IDNumber { get; set; }
		public string VehicleNumber { get; set; }
		public string PhotoPath { get; set; }
		public string Department { get; set; }
		public string EntryGate { get; set; }
		public string PurposeOfVisit { get; set; }
		public string VisitType { get; set; }
		public DateTime StartDate { get; set; }
		public DateTime EndDate { get; set; }
		public string PersonToMeet { get; set; }
		public string ApprovalStatus { get; set; }
		public string VisitStatus { get; set; }
		public DateTime? CheckInTime { get; set; }
		public DateTime? CheckOutTime { get; set; }
		public DateTime CreatedAt { get; set; }
		public string RejectionReason { get; set; }
		


	}


	public class VisitTimelineViewModel
	{
		
		public string ActionByName { get; set; }
		public string Action { get; set; }
		public string Notes { get; set; }
		public DateTime ActionAt { get; set; }
		public int TimelineID { get; set; }
		public int VisitID { get; set; }
		public int? ActionBy { get; set; }
		public int  CheckInByUserID { get; set; }
		public int CheckOutByUserID { get; set; }
	}
	public class CheckInRequest
	{
		public int VisitID { get; set; }
		public int CheckInByUserID { get; set; }
		public int? CreatedByUserID { get; set; }
	}
	public class CheckOutRequest
	{
		public int VisitID { get; set; }
		public int CheckOutByUserID { get; set; }
	}
	public class IdProofTypeViewModel
	{
		public int IDProofTypeID { get; set; }
		public string ProofName { get; set; } = "";
	}

	public class GateViewModel
	{
		public int GateID { get; set; }
		public int UnitID { get; set; }
		public string GateName { get; set; } = "";
		public string Location { get; set; } = "";

	}

	public class VisitDetailResponse
	{
		public VisitRequestViewModel VisitInfo { get; set; }
		public IList<VisitTeamMemberViewModel> TeamMembers { get; set; }
		public IList<VisitDeviceViewModel> Devices { get; set; }
		public IList<VisitTimelineViewModel> Timeline { get; set; }
	}

	public class VisitorDashboardViewModel
	{
		public int VisitID { get; set; }
		public int VisitorID { get; set; }
		public string VisitorID_Display { get; set; }
		public string VisitorName { get; set; }
		public string Contact { get; set; }
		public string Company { get; set; }
		public string Department { get; set; }
		public string PersonToMeet { get; set; }
		public DateTime DateAndTime { get; set; }
		public string StatusLabel { get; set; }
		public string VisitStatus { get; set; }
		public string ApprovalStatus { get; set; }
		public bool IsEmergencyVisit { get; set; }
		public int TotalRecords { get; set; }
	}
	public class VisitorDashboardSummaryViewModel
	{
		public int TotalVisitors { get; set; }
		public int Pending { get; set; }
		public int Active { get; set; }
		public int Done { get; set; }
		public int StaffOnDuty { get; set; }
	}
	public class VisitorDashboardResponseViewModel
	{
		public VisitorDashboardSummaryViewModel Summary { get; set; }
		public IList<VisitorDashboardViewModel> Visitors { get; set; }
	}

	public class VisitorActionsViewModel
	{
		public int VisitID { get; set; }
		public string VisitStatus { get; set; }
		public string ApprovalStatus { get; set; }
		public string VisitorName { get; set; }
		public string VisitorCode { get; set; }
		public string MobileNumber { get; set; }
		public string Company { get; set; }
		public string Department { get; set; }
		public string PersonToMeet { get; set; }
		public string PersonToMeetEmail { get; set; }
		public string PurposeOfVisit { get; set; }
		public DateTime? StartDate { get; set; }
		public DateTime? EndDate { get; set; }
		public DateTime? CheckInTime { get; set; }
		public DateTime? CheckOutTime { get; set; }
		public bool IsEmergencyVisit { get; set; }
		public string EmergencyReason { get; set; }
		public bool CanCheckIn { get; set; }
		public bool CanCheckOut { get; set; }
		public bool CanCancel { get; set; }
		public bool CanViewDetails { get; set; }
	}
}
