using Visitor_Pass_Api.View_Models;

namespace Visitor_Pass_Api.Services
{
	public interface IAdminServices
	{
		#region Department

		Task<DepartmentViewModel> AddUpdateDepartment(DepartmentViewModel Department);
		Task<DepartmentViewModel> GetDepartmentById(int Id);
		Task<IList<DepartmentViewModel>> GetDepartmentList();
		Task<bool> DeleteDepartment(int Id);
		Task<ApprovalResultViewModel> ProcessApproval(ProcessApprovalViewModel Approval);
		Task<IList<DropdownVM>> GET_DepartmentDD();

		#endregion Department

		#region User Master

		Task<UserViewModels> AddUpdateUser(UserViewModels UserVm);
		Task<UserViewModels> GetUserByid(int unitid, int UserId);  
		Task<IList<UserViewModels>> GetlistofUser(int Unitid);
		Task<bool> DeleteUser(int Userid, int Unitid);
		Task<IEnumerable<UserViewModels>> GetUsersByDepartment(int deptId);

		Task<UserViewModels> GetUserEmailByUserID(int userId);
		//Task<UserVisitorResponseViewModel> GetVisitorsByLoggedInUser(int LoggedInUserID,int PageNumber,int PageSize);

		Task<IList<UserVisitorListViewModel>> GetVisitorsByLoggedInUser(int LoggedInUserID,int PageNumber,int PageSize);
		Task<IEnumerable<UserViewModels>> Get_UserValidate(string UserName, string Password);
		
		Task<IEnumerable<UserViewModels>> ForgotPassword(int UNITID, string UserName);

		Task<IEnumerable<UserViewModels>> Get_SecurityValidate(string UserName, string Password);

		#endregion User Master

		#region Role

		Task<RoleViewModel> AddUpdateRole(RoleViewModel Role);
		Task<IList<RoleViewModel>> GetRoleList();
		Task<RoleViewModel> GetRolebyID(int Roleid);
		Task<bool> DeleteRole(int RoleID, int UserId);

		#endregion Role

		#region Unit
		Task<IList<UnitViewModel>> GetUnit();
		
		#endregion


	}
}
     

	   