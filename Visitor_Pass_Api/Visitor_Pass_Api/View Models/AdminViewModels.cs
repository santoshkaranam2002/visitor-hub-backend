namespace Visitor_Pass_Api.View_Models
{
	public class AdminViewModels
	{
	}

	public class UnitViewModel
	{
		public int UnitID { get; set; }
		public string UnitCode { get; set; }
		public string UnitName { get; set; }
		public string Address { get; set; }
		public int Value { get; set; }
		public string Label { get; set; }
	}

	//public class UserViewModels
	//{
	//public int Userid { get; set; }
	//public int? UnitID { get; set; }
	//public int? DeptID { get; set; }
	//public int? RoleID { get; set; }
	//public string FirstName { get; set; } = "";
	//public string? LastName { get; set; }
	//public string UserName { get; set; } = "";
	//public string PasswordHash { get; set; } = "";
	//public string? MobileNumber { get; set; }
	//public string? Email { get; set; }
	//public string? PhoneNo { get; set; }
	//public string? Designation { get; set; }
	//public DateTime? DateOfBirth { get; set; }
	//public string? Address { get; set; }
	//public string? PhotoPath { get; set; }
	//public int CreatedByUserID { get; set; }  // renamed from Userid
	//public string? Message { get; set; }

	//// REMOVED — system fields, set on login not on add/update
	//// public DateTime? LastLogin  
	//// public string?   SessionId  
	//// public int?      flag       
	//// public DateTime? LoginTime  

	//}

	public class UserViewModels
	{
		public int UserID { get; set; }   // ← was "Userid", rename to "UserID"
		public int? UnitID { get; set; }
		public int? DeptID { get; set; }
		public int? RoleID { get; set; }
		public string FirstName { get; set; } = "";
		public string? LastName { get; set; }
		public string UserName { get; set; } = "";
		public string? PasswordHash { get; set; }
		public string? MobileNumber { get; set; }
		public string? Email { get; set; }
		public string? PhoneNo { get; set; }
		public string? Designation { get; set; }
		public DateTime? DateOfBirth { get; set; }
		public string? Address { get; set; }
		public string? PhotoPath { get; set; }
		public string? DepartmentName { get; set; }  // useful for list display
		public string? RoleName { get; set; }  // useful for list display
		public string? UnitName { get; set; }  // useful for list display
		public string? Message { get; set; }

		//CreatedByUserID removed from GET list ViewModel — not needed for display
	}

	public class RoleViewModel
	{
		public int UnitID { get; set; }
		public int RoleID { get; set; }
		public string RoleName { get; set; } = "";
		public int User_AccessID { get; set; }
		public int IsSuperAdmin { get; set; }
		public int UserId { get; set; }

	}

	public class DepartmentViewModel
	{
		public int DeptID { get; set; }
		public int UnitID { get; set; }
		public string DeptCode { get; set; } = "";
		public string DeptName { get; set; } = "";
		public string? Narration { get; set; }
		public int UserId { get; set; }
		public string? Message { get; set; }  // add this
		public string departmentName { get; set; }
	}
	public class DropdownVM
	{
		public int Value { get; set; }
		public string Label { get; set; }
    }
	
	public class ApiResponse<T>
	{
		//public string Message { get; set; }
		public int Status { get; set; }
		public T Response { get; set; }
	}

	public class ProcessApprovalViewModel
	{
		public int VisitID { get; set; }
		public string Decision { get; set; } = "";   // "Approved" or "Rejected"
		public int ApprovedByUserID { get; set; }
		public string? RejectionReason { get; set; }
	}

	public class ApprovalResultViewModel
	{
		public int VisitID { get; set; }
		public string? Decision { get; set; }
		public string? ApprovalStatus { get; set; }
		public string? VisitStatus { get; set; }
		public DateTime? ApprovedAt { get; set; }
		public string? RejectionReason { get; set; }
		public string? VisitorName { get; set; }
		public string? MobileNumber { get; set; }
		public string? Department { get; set; }
		public string? ApprovedBy { get; set; }
		public string? Message { get; set; }
	}

	public class UserVisitorSummaryViewModel
	{
		public int TotalVisitors { get; set; }
		public int Pending { get; set; }
		public int Active { get; set; }
		public int Completed { get; set; }
		public int Cancelled { get; set; }
	}

	public class UserVisitorListViewModel
	{
		public int VisitID { get; set; }
		public int VisitorID { get; set; }
		public string VisitorCode { get; set; }
		public string VisitorName { get; set; }
		public string AvatarInitial { get; set; }
		public string MobileNumber { get; set; }
		public string Email { get; set; }
		public string Company { get; set; }
		public string PhotoPath { get; set; }
		public string Department { get; set; }
		public string EntryGate { get; set; }
		public string PersonToMeetName { get; set; }
		public string PurposeOfVisit { get; set; }
		public string VisitType { get; set; }
		public DateTime? StartDate { get; set; }
		public DateTime? EndDate { get; set; }
		public string ApprovalStatus { get; set; }
		public string StatusLabel { get; set; }
		public string VisitStatus { get; set; }
		public DateTime? CheckInTime { get; set; }
		public DateTime? CheckOutTime { get; set; }
		public int? DurationMinutes { get; set; }
		public bool IsEmergencyVisit { get; set; }
		public string RejectionReason { get; set; }
		public DateTime CreatedDate { get; set; }
		public bool CanApprove { get; set; }
		public bool CanReject { get; set; }
		public int TotalRecords { get; set; }
	}

	public class UserVisitorResponseViewModel
	{
		public UserVisitorSummaryViewModel Summary { get; set; }
		public IList<UserVisitorListViewModel> Visitors { get; set; }
	}


}
