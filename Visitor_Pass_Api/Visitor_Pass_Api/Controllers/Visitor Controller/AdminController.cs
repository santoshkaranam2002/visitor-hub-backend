using Microsoft.AspNetCore.Mvc;
using Visitor_Pass_Api.Services;
using Visitor_Pass_Api.View_Models;

namespace Visitor_Pass_Api.Controllers.VisitorController
{
	[Route("api/[controller]")]
	[ApiController]
	public class AdminController : Controller
	{
		private IAdminServices AdminServices { get; set; }
		public AdminController(IAdminServices _AdminServices)
		{
			AdminServices = _AdminServices;
		}

		#region Department
		[HttpPost]
		[Route("AddUpdateDepartment")]
		public async Task<IActionResult> AddUpdateDepartment(DepartmentViewModel Department)
		{
			var result = await AdminServices.AddUpdateDepartment(Department);

			var response = new ApiResponse<DepartmentViewModel>
			{
				//Message = "Successful",
				Status = 200,
				Response = result
			};

			return Ok(response);
		}

		[HttpGet]
		[Route("GetDepartmentById/{Id}")]
		public async Task<IActionResult> GetDepartmentById(int Id)
		{
			var result = await AdminServices.GetDepartmentById(Id);

			return Ok(result);
		}

		[HttpGet]
		[Route("GetDepartmentList")]
		public IActionResult GetDepartmentList()
		{
			var result = AdminServices.GetDepartmentList().Result;
			return Ok(result);
		}

		[HttpDelete]
		[Route("DeleteDepartment/{Id}")]
		public IActionResult DeleteDepartment(int Id)
		{
			//(int UserID, int UnitId, int GLcode);
			var result = AdminServices.DeleteDepartment(Id).Result;
			return Ok(result);
		}

		[HttpPost]
		[Route("ProcessApproval")]
		public async Task<IActionResult> ProcessApproval(ProcessApprovalViewModel vm)
		{
			var result = await AdminServices.ProcessApproval(vm);
			return Ok(new ApiResponse<ApprovalResultViewModel>
			{
				Status = 200,
				Response = result
			});
		}
		[HttpGet]
		[Route("GET_DepartmentDD")]
		public async Task<IActionResult> GET_DepartmentDD()
		{
			var result = await AdminServices.GET_DepartmentDD();

			return Ok(result);
		}
		#endregion Department

		#region User Master

		[HttpPost]
		[Route("AddUpdateUser")]
		public async Task<IActionResult> AddUpdateUser(UserViewModels UserVm)
		{
			var result = await AdminServices.AddUpdateUser(UserVm);

			var response = new ApiResponse<UserViewModels>
			{
				//Message = "Successful",
				Status = 200,
				Response = result
			};

			return Ok(response);
		}

		[HttpGet]
		[Route("GetUserByid/{unitid}/{UserId}")]
		public async Task<IActionResult> GetUserByid(int unitid, int UserId)
		{
			var result = await AdminServices.GetUserByid(unitid, UserId);

			return Ok(result);
		}

		[HttpGet]
		[Route("GetlistofUser/{Unitid}")]
		public async Task<IActionResult> GetlistofUser(int Unitid)
		{
			var result = await AdminServices.GetlistofUser(Unitid);
			return Ok(new ApiResponse<IList<UserViewModels>>
			{
				Status = 200,
				Response = result
			});
		}

		[HttpDelete]
		[Route("DeleteUser/{Userid}/{Unitid}")]
		public IActionResult DeleteUser(int Userid, int Unitid)
		{
			//(int UserID, int UnitId, int GLcode);
			var result = AdminServices.DeleteUser(Userid, Unitid).Result;
			return Ok(result);
		}

		[HttpGet("GetUsersByDepartment")]
		public async Task<IActionResult> GetUsersByDepartment(int deptId)
		{
			var result = await AdminServices.GetUsersByDepartment(deptId);

			return Ok(result);
		}

		[HttpGet("GetUserEmailByUserID")]
		public async Task<IActionResult> GetUserEmailByUserID(int userId)
		{
			var result = await AdminServices.GetUserEmailByUserID(userId);

			return Ok(result);
		}


		//[HttpGet]
		//[Route("GetVisitorsByLoggedInUser")]
		//public async Task<IActionResult> GetVisitorsByLoggedInUser([FromQuery] int LoggedInUserID,[FromQuery] int PageNumber = 1,[FromQuery] int PageSize = 10)
		//{
		//	var result = await AdminServices.GetVisitorsByLoggedInUser(
		//		LoggedInUserID, PageNumber, PageSize);

		//	return Ok(new ApiResponse<IList<UserVisitorListViewModel>>
		//	{
		//		Status = 200,
		//		Response = result
		//	});
		//}

		[HttpGet]
		[Route("GetVisitorsByLoggedInUser")]
		public async Task<IActionResult> GetVisitorsByLoggedInUser(
	[FromQuery] int LoggedInUserID,
	[FromQuery] int PageNumber = 1,
	[FromQuery] int PageSize = 10)
		{
			// Validate — UserID must be passed
			if (LoggedInUserID <= 0)
				return Ok(new ApiResponse<string>
				{
					Status = 400,
					Response = "LoggedInUserID is required."
				});

			var result = await AdminServices.GetVisitorsByLoggedInUser(
				LoggedInUserID, PageNumber, PageSize);

			return Ok(new ApiResponse<IList<UserVisitorListViewModel>>
			{
				Status = 200,
				Response = result
			});
		}
		[HttpGet("Get_UserValidate")]
		public async Task<IActionResult> Get_UserValidate(string UserName, string Password)
		{
			var result = await AdminServices.Get_UserValidate( UserName, Password);

			return Ok(result);
		}

		[HttpGet("ForgotPassword")]
		public async Task<IActionResult> ForgotPassword(int UNITID, string UserName)
		{
			var result = await AdminServices.ForgotPassword(UNITID, UserName);

			return Ok(result);
		}

		[HttpGet("Get_SecurityValidate")]
		public async Task<IActionResult> Get_SecurityValidate(string UserName, string Password)
		{
			var result = await AdminServices.Get_SecurityValidate(UserName, Password);

			return Ok(result);
		}
		#endregion User Master

		#region Role

		[HttpPost]
		[Route("AddUpdateRole")]
		public async Task<IActionResult> AddUpdateRole(RoleViewModel Role)
		{
			var result = await AdminServices.AddUpdateRole(Role);

			var response = new ApiResponse<RoleViewModel>
			{
				//Message = "Successful",
				Status = 200,
				Response = result
			};

			return Ok(response);
		}

		[HttpGet]
		[Route("GetRolebyID/{Roleid}")]
		public async Task<IActionResult> GetRolebyID(int Roleid)
		{
			var result = await AdminServices.GetRolebyID(Roleid);

			return Ok(result);
		}

		[HttpGet]
		[Route("GetRoleList")]
		public IActionResult GetRoleList()
		{
			var result = AdminServices.GetRoleList().Result;
			return Ok(result);
		}

		[HttpDelete]
		[Route("DeleteRole/{RoleID}/{UserId}")]
		public IActionResult DeleteRole(int RoleID, int UserId)
		{
			var result = AdminServices.DeleteRole(RoleID, UserId).Result;
			return Ok(result);
		}


		#endregion Role

		#region
		[HttpGet]
		[Route("GetUnit")]
		public async Task<IActionResult> GetUnit()
		{
			var result = await AdminServices.GetUnit();

			return Ok(result);
		}
		#endregion

	}
}
