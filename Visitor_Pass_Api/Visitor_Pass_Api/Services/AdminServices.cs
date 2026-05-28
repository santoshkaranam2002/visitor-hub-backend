using Dapper;
using System.Data;
using System.Data.SqlClient;
using Visitor_Pass_Api.View_Models;

namespace Visitor_Pass_Api.Services
{
	public class AdminServices : IAdminServices
	{
		private readonly IConfiguration _configuration;
		private readonly string _connectionString;
		public AdminServices(IConfiguration configuratio)
		{
			_configuration = configuratio;
			_connectionString = _configuration.GetConnectionString("DefaultConnection");
		}

		#region Department
		public async Task<DepartmentViewModel> AddUpdateDepartment(DepartmentViewModel Department)
		{
			using (var conn = new SqlConnection(_connectionString))
			{
				try
				{
					var parameters = new DynamicParameters();

					parameters.Add("@Unitid", Department.UnitID, DbType.Int32);
					parameters.Add("@Id", Department.DeptID, DbType.Int32);
					parameters.Add("@DeptCode", Department.DeptCode, DbType.String);
					parameters.Add("@DeptName", Department.DeptName, DbType.String);
					parameters.Add("@Narration", Department.Narration, DbType.String);
					parameters.Add("@UserId", Department.UserId, DbType.Int32);

					var result = await conn.QueryFirstOrDefaultAsync<DepartmentViewModel>(
						"dbo.Usp_AddUpdateDepartment",
						parameters,
						commandType: CommandType.StoredProcedure);

					return result;
				}
				catch (Exception)
				{
					throw;
				}
			}
		}

	

		public async Task<bool> DeleteDepartment(int Id)
		{
			var parameters = new DynamicParameters();
			parameters.Add("Id", Id, DbType.Int32);
			using (var conn = new SqlConnection(_connectionString))
			{
				if (conn.State == ConnectionState.Closed)
					conn.Open();

				try
				{
					await conn.ExecuteAsync("dbo.Usp_DeleteDepartment", parameters, commandType: CommandType.StoredProcedure);
				}
				catch (Exception)
				{
					throw;
				}
				finally
				{
					if (conn.State == ConnectionState.Open)
						conn.Close();
				}
			}
			return true;
		}

		public async Task<DepartmentViewModel> GetDepartmentById(int Id)
		{
			try
			{
				var parameters = new DynamicParameters();
				parameters.Add("Id", Id, DbType.Int32);
				using (var conn = new SqlConnection(_connectionString))
				{
					if (conn.State == ConnectionState.Closed)
						conn.Open();

					return (DepartmentViewModel)await conn.QueryFirstOrDefaultAsync<DepartmentViewModel>
						("dbo.Usp_GetDepartmentById", parameters, commandType: CommandType.StoredProcedure);
				}
			}
			catch
			{
				throw;
			}
		}

		public async Task<IList<DepartmentViewModel>> GetDepartmentList()
		{
			try
			{
				using (var conn = new SqlConnection(_connectionString))
				{
					if (conn.State == ConnectionState.Closed)
						conn.Open();

					return (IList<DepartmentViewModel>)await conn.QueryAsync<DepartmentViewModel>
						("dbo.Usp_GetDepartmentList", commandType: CommandType.StoredProcedure);
				}
			}
			catch
			{
				throw;
			}
		}

		public async Task<ApprovalResultViewModel> ProcessApproval(ProcessApprovalViewModel Approval)
		{
			using var conn = new SqlConnection(_connectionString);

			var parameters = new DynamicParameters();
			parameters.Add("@VisitID", Approval.VisitID, DbType.Int32);
			parameters.Add("@Decision", Approval.Decision, DbType.String);
			parameters.Add("@ApprovedByUserID", Approval.ApprovedByUserID, DbType.Int32);
			parameters.Add("@RejectionReason", Approval.RejectionReason, DbType.String);

			var result = await conn.QueryFirstOrDefaultAsync<ApprovalResultViewModel>(
				"dbo.USP_ProcessApproval",
				parameters,
				commandType: CommandType.StoredProcedure);

			return result;
		}

		public async Task<IList<DropdownVM>> GET_DepartmentDD()
		{
			try
			{
				using (var conn = new SqlConnection(_connectionString))
				{
					if (conn.State == ConnectionState.Closed)
						conn.Open();

					return (IList<DropdownVM>)await conn.QueryAsync<DropdownVM>("dbo.USP_GetDepartmentDD", commandType: CommandType.StoredProcedure);
				}
			}
			catch
			{
				throw;
			}

		}


		#endregion Department

		#region User Master
		public async Task<UserViewModels> AddUpdateUser(UserViewModels UserVm)
		{
			using (var conn = new SqlConnection(_connectionString))
			{
				try
				{
					var parameters = new DynamicParameters();


					parameters.Add("@UserID", UserVm.UserID, DbType.Int32);  // add this
					parameters.Add("@UnitID", UserVm.UnitID, DbType.Int32);
					parameters.Add("@DeptID", UserVm.DeptID, DbType.Int32);
					parameters.Add("@RoleID", UserVm.RoleID, DbType.Int32);
					parameters.Add("@FirstName", UserVm.FirstName, DbType.String);
					parameters.Add("@LastName", UserVm.LastName, DbType.String);
					parameters.Add("@UserName", UserVm.UserName, DbType.String);
					parameters.Add("@PasswordHash", UserVm.PasswordHash, DbType.String);
					parameters.Add("@MobileNumber", UserVm.MobileNumber, DbType.String);
					parameters.Add("@Email", UserVm.Email, DbType.String);
					parameters.Add("@PhoneNo", UserVm.PhoneNo, DbType.String);
					parameters.Add("@Designation", UserVm.Designation, DbType.String);
					parameters.Add("@DateOfBirth", UserVm.DateOfBirth, DbType.Date);
					parameters.Add("@Address", UserVm.Address, DbType.String);
					parameters.Add("@PhotoPath", UserVm.PhotoPath, DbType.String);
					
					var result = await conn.QueryFirstOrDefaultAsync<UserViewModels>(
						"dbo.USP_AddUpdateUser",
						parameters,
						commandType: CommandType.StoredProcedure);

					return result;
				}
				catch (Exception)
				{
					throw;
				}
			}
		}

		public async Task<UserViewModels> GetUserByid(int unitid, int UserId)
		{
			try
			{
				var parameters = new DynamicParameters();
				parameters.Add("unitid", unitid, DbType.Int32);
				parameters.Add("UserId", UserId, DbType.Int32);
				using (var conn = new SqlConnection(_connectionString))
				{
					if (conn.State == ConnectionState.Closed)
						conn.Open();

					return (UserViewModels)await conn.QueryFirstOrDefaultAsync<UserViewModels>
						("dbo.USP_GetUserByid", parameters, commandType: CommandType.StoredProcedure);
				}
			}
			catch
			{
				throw;
			}
		}

		public async Task<IList<UserViewModels>> GetlistofUser(int Unitid)
		{
			try
			{
				var parameters = new DynamicParameters();
				parameters.Add("@Unitid", Unitid, DbType.Int32);

				using (var conn = new SqlConnection(_connectionString))
				{
					if (conn.State == ConnectionState.Closed)
						conn.Open();

					var result = await conn.QueryAsync<UserViewModels>(
						"dbo.USP_GetlistofUser",
						parameters,                              // ← pass parameters
						commandType: CommandType.StoredProcedure);

					return result.ToList();
				}
			}
			catch
			{
				throw;
			}
		}

		public async Task<bool> DeleteUser(int Userid, int Unitid)
		{
			var parameters = new DynamicParameters();
			parameters.Add("Userid", Userid, DbType.Int32);
			//parameters.Add("loginUserid", loginUserid, DbType.Int32);
			parameters.Add("Unitid", Unitid, DbType.Int32);
			using (var conn = new SqlConnection(_connectionString))
			{
				if (conn.State == ConnectionState.Closed)
					conn.Open();

				try
				{
					await conn.ExecuteAsync("dbo.USP_DeleteUser", parameters, commandType: CommandType.StoredProcedure);
				}
				catch (Exception)
				{
					throw;
				}
				finally
				{
					if (conn.State == ConnectionState.Open)
						conn.Close();
				}
			}
			return true;
		}

		public async Task<IEnumerable<UserViewModels>> GetUsersByDepartment(int deptId)
		{
			using (IDbConnection db = new SqlConnection(_connectionString))
			{
				DynamicParameters parameters = new DynamicParameters();

				parameters.Add("@DeptID", deptId, DbType.Int32);
				//parameters.Add("@UnitID", unitId, DbType.Int32);

				var result = await db.QueryAsync<UserViewModels>("USP_GetUsersByDepartment",parameters,commandType: CommandType.StoredProcedure);

				return result;
			}
		}


		public async Task<UserViewModels> GetUserEmailByUserID(int userId)
		{
			using (IDbConnection db = new SqlConnection(_connectionString))
			{
				DynamicParameters parameters = new DynamicParameters();

				parameters.Add("@UserID", userId, DbType.Int32);

				var result = await db.QueryFirstOrDefaultAsync<UserViewModels>("USP_GetUserEmailByUserID",
					parameters,commandType: CommandType.StoredProcedure);

				return result;
			}
		}

		//public async Task<UserVisitorResponseViewModel> GetVisitorsByLoggedInUser(int LoggedInUserID,int PageNumber,int PageSize)
		//{
		//	try
		//	{
		//		var parameters = new DynamicParameters();
		//		parameters.Add("@LoggedInUserID", LoggedInUserID, DbType.Int32);
		//		parameters.Add("@StatusFilter", StatusFilter, DbType.String);
		//		parameters.Add("@FromDate", FromDate, DbType.Date);
		//		parameters.Add("@ToDate", ToDate, DbType.Date);
		//		parameters.Add("@SearchText", SearchText, DbType.String);
		//		parameters.Add("@PageNumber", PageNumber, DbType.Int32);
		//		parameters.Add("@PageSize", PageSize, DbType.Int32);

		//		using (var conn = new SqlConnection(_connectionString))
		//		{
		//			if (conn.State == ConnectionState.Closed)
		//				conn.Open();

		//			using (var multi = await conn.QueryMultipleAsync(
		//				"dbo.USP_GetVisitorsByLoggedInUser",
		//				parameters,
		//				commandType: CommandType.StoredProcedure))
		//			{
		//				// Result set 1 → summary counts
		//				var summary = await multi.ReadFirstOrDefaultAsync<UserVisitorSummaryViewModel>();

		//				// Result set 2 → visitor list
		//				var visitors = (await multi.ReadAsync<UserVisitorListViewModel>()).ToList();

		//				return new UserVisitorResponseViewModel
		//				{
		//					Summary = summary,
		//					Visitors = visitors
		//				};
		//			}
		//		}
		//	}
		//	catch
		//	{
		//		throw;
		//	}
		//}

		public async Task<IList<UserVisitorListViewModel>> GetVisitorsByLoggedInUser(int LoggedInUserID,int PageNumber,int PageSize)
		{
			try
			{
				var parameters = new DynamicParameters();
				parameters.Add("@LoggedInUserID", LoggedInUserID, DbType.Int32);
				parameters.Add("@PageNumber", PageNumber, DbType.Int32);
				parameters.Add("@PageSize", PageSize, DbType.Int32);

				using (var conn = new SqlConnection(_connectionString))
				{
					if (conn.State == ConnectionState.Closed)
						conn.Open();

					// ONE result set now — use QueryAsync NOT QueryMultipleAsync ✅
					var result = await conn.QueryAsync<UserVisitorListViewModel>(
						"dbo.USP_GetVisitorsByLoggedInUser",
						parameters,
						commandType: CommandType.StoredProcedure);

					return result.ToList();
				}
			}
			catch
			{
				throw;
			}
		}


		public async Task<IEnumerable<UserViewModels>> Get_UserValidate( string UserName, string Password)
		{
			using (IDbConnection db = new SqlConnection(_connectionString))
			{
				DynamicParameters parameters = new DynamicParameters();

				//parameters.Add("@UNITID", UNITID, DbType.Int32);
				parameters.Add("@UserName", UserName, DbType.String);
				parameters.Add("@Password", Password, DbType.String);
				var result = await db.QueryAsync<UserViewModels>("USP_UserValidate", parameters, commandType: CommandType.StoredProcedure);

				return result;
			}
		}

		public async Task<IEnumerable<UserViewModels>> ForgotPassword(int UNITID, string UserName)
		{
			using (IDbConnection db = new SqlConnection(_connectionString))
			{
				DynamicParameters parameters = new DynamicParameters();

				parameters.Add("@UNITID", UNITID, DbType.Int32);
				parameters.Add("@UserName", UserName, DbType.String);
				
				var result = await db.QueryAsync<UserViewModels>("USP_Forgotpassword", parameters, commandType: CommandType.StoredProcedure);

				return result;
			}
		}

		public async Task<IEnumerable<UserViewModels>> Get_SecurityValidate(string UserName, string Password)
		{
			using (IDbConnection db = new SqlConnection(_connectionString))
			{
				DynamicParameters parameters = new DynamicParameters();

				parameters.Add("@UserName", UserName, DbType.String);
				parameters.Add("@Password", Password, DbType.String);
				var result = await db.QueryAsync<UserViewModels>("USP_SecurityValidate", parameters, commandType: CommandType.StoredProcedure);

				return result;
			}
		}

		#endregion User Master

		#region Role

		public async Task<RoleViewModel> AddUpdateRole(RoleViewModel Role)
		{
			using (var conn = new SqlConnection(_connectionString))
			{
				try
				{
					var parameters = new DynamicParameters();

					parameters.Add("@Roleid", Role.RoleID, DbType.Int32);
					parameters.Add("@RoleName", Role.RoleName, DbType.String);
					parameters.Add("@UserAccessId", Role.User_AccessID, DbType.Int32);
					parameters.Add("@UserId", Role.UserId, DbType.Int32);
					parameters.Add("@Unitid", Role.UnitID, DbType.Int32);

					var result = await conn.QueryFirstOrDefaultAsync<RoleViewModel>(
						"dbo.Usp_AddUpdateRole",parameters,
						commandType: CommandType.StoredProcedure);

					return result;
				}
				catch (Exception)
				{
					throw;
				}
			}
		}

		public async Task<IList<RoleViewModel>> GetRoleList()
		{
			try
			{
				using (var conn = new SqlConnection(_connectionString))
				{
					if (conn.State == ConnectionState.Closed)
						conn.Open();

					return (IList<RoleViewModel>)await conn.QueryAsync<RoleViewModel>
						("dbo.USP_GetRoleList", commandType: CommandType.StoredProcedure);
				}
			}
			catch
			{
				throw;
			}
		}

		public async Task<RoleViewModel> GetRolebyID(int Roleid)
		{
			try
			{
				var parameters = new DynamicParameters();
				parameters.Add("Roleid", Roleid, DbType.Int32);
				using (var conn = new SqlConnection(_connectionString))
				{
					if (conn.State == ConnectionState.Closed)
						conn.Open();

					return (RoleViewModel)await conn.QueryFirstOrDefaultAsync<RoleViewModel>
						("dbo.USP_GetRolebyID", parameters, commandType: CommandType.StoredProcedure);
				}
			}
			catch
			{
				throw;
			}
		}

		public async Task<bool> DeleteRole(int RoleID, int UserId)
		{
			var parameters = new DynamicParameters();
			parameters.Add("RoleID", RoleID, DbType.Int32);
			parameters.Add("UserId", UserId, DbType.Int32);
			using (var conn = new SqlConnection(_connectionString))
			{
				if (conn.State == ConnectionState.Closed)
					conn.Open();

				try
				{
					await conn.ExecuteAsync("dbo.USP_DeleteRole", parameters, commandType: CommandType.StoredProcedure);
				}
				catch (Exception)
				{
					throw;
				}
				finally
				{
					if (conn.State == ConnectionState.Open)
						conn.Close();
				}
			}
			return true;
		}


		#endregion Role

		#region Unit
		public async Task<IList<UnitViewModel>> GetUnit()
		{
			try
			{
				using (var conn = new SqlConnection(_connectionString))
				{
					if (conn.State == ConnectionState.Closed)
						conn.Open();

					return (IList<UnitViewModel>)await conn.QueryAsync<UnitViewModel>("dbo.USP_GetUnit", commandType: CommandType.StoredProcedure);
				}
			}
			catch
			{
				throw;
			}
		}

	
		#endregion Unit
	}
}
