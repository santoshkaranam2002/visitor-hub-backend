using Dapper;
using Microsoft.AspNetCore.Mvc;
using System.Data;
using System.Data.SqlClient;
using Visitor_Pass_Api.View_Models;

namespace Visitor_Pass_Api.Services
{
	public class VisitorServices : IVisitorServices

	{


		private readonly IConfiguration _configuration;
		private readonly string _connectionString;
		public VisitorServices(IConfiguration configuratio)
		{
			_configuration = configuratio;
			_connectionString = _configuration.GetConnectionString("DefaultConnection");
		}


		#region Visitor


		public async Task<VisitorViewModel> AddUpdateVisitor(VisitorViewModel VisitorVm)
		{
			using (var conn = new SqlConnection(_connectionString))
			{
				try
				{
					var parameters = new DynamicParameters();

					// ADD HERE
					string teamMembersJson = string.IsNullOrWhiteSpace(VisitorVm.TeamMembersJson)
						? "[]"
						: VisitorVm.TeamMembersJson;

					string devicesJson = string.IsNullOrWhiteSpace(VisitorVm.DevicesJson)
						? "[]"
						: VisitorVm.DevicesJson;

					// NULL when new visitor, actual ID when existing
					parameters.Add("@VisitorID",
						VisitorVm.VisitorID == 0 ? (object)DBNull.Value : VisitorVm.VisitorID,
						DbType.Int32);

					parameters.Add("@FullName", VisitorVm.FullName, DbType.String);
					parameters.Add("@MobileNumber", VisitorVm.MobileNumber, DbType.String);
					parameters.Add("@Email", VisitorVm.Email, DbType.String);
					parameters.Add("@Company", VisitorVm.Company, DbType.String);
					parameters.Add("@Address", VisitorVm.Address, DbType.String);
					parameters.Add("@IDProofTypeID", VisitorVm.IDProofTypeID, DbType.Int32);
					parameters.Add("@IDNumber", VisitorVm.IDNumber, DbType.String);
					parameters.Add("@VehicleNumber", VisitorVm.VehicleNumber, DbType.String);
					parameters.Add("@PhotoPath", VisitorVm.PhotoPath, DbType.String);
					parameters.Add("@UnitID", VisitorVm.UnitID, DbType.Int32);
					parameters.Add("@DeptID", VisitorVm.DeptID, DbType.Int32);
					parameters.Add("@GateID", VisitorVm.GateID, DbType.Int32);
					parameters.Add("@PersonToMeetUserID", VisitorVm.PersonToMeetUserID, DbType.Int32);
					parameters.Add("@PersonToMeetName", VisitorVm.PersonToMeetName, DbType.String);
					parameters.Add("@PurposeOfVisit", VisitorVm.PurposeOfVisit, DbType.String);
					parameters.Add("@VisitType", VisitorVm.VisitType, DbType.String);
					parameters.Add("@EndDate", VisitorVm.EndDate, DbType.Date);

					// USE THESE ONLY ONCE
					parameters.Add("@TeamMembersJson", teamMembersJson, DbType.String);
					parameters.Add("@DevicesJson", devicesJson, DbType.String);

					parameters.Add("@CreatedByUserID", VisitorVm.CreatedByUserID, DbType.Int32);

					var result = await conn.QueryFirstOrDefaultAsync<VisitorViewModel>(
						"dbo.USP_AddUpdateVisitor",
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
		public async Task<IList<VisitorViewModel>> SearchVisitor(string SearchTerm)
		{
			try
			{
				var parameters = new DynamicParameters();
				parameters.Add("@SearchTerm", SearchTerm, DbType.String);

				using (var conn = new SqlConnection(_connectionString))
				{
					if (conn.State == ConnectionState.Closed)
						conn.Open();

					var result = await conn.QueryAsync<VisitorViewModel>(
						"dbo.USP_SearchVisitor",
						parameters,
						commandType: CommandType.StoredProcedure
					);

					return result.ToList();
				}
			}
			catch
			{
				throw;
			}
		}
		#endregion Visitor

		#region VisitTimeline
		//public async Task<VisitTimelineViewModel> AddCheckIn(VisitTimelineViewModel VisitTime)
		//{
		//	using (var conn = new SqlConnection(_connectionString))
		//	{
		//		conn.Open();
		//		var result = await conn.QueryFirstOrDefaultAsync<VisitTimelineViewModel>(
		//			"dbo.USP_CheckIn",
		//			new { VisitTime.VisitID, VisitTime.CheckInByUserID },
		//			commandType: CommandType.StoredProcedure
		//		);
		//		return result;
		//	}
		//}
		public async Task<VisitTimelineViewModel> AddCheckIn(CheckInRequest request)
		{
			using (var conn = new SqlConnection(_connectionString))
			{
				conn.Open();

				var result = await conn.QueryFirstOrDefaultAsync<VisitTimelineViewModel>(
					"dbo.USP_CheckIn",
					new
					{
						request.VisitID,
						request.CheckInByUserID
					},
					commandType: CommandType.StoredProcedure
				);

				return result;
			}
		}
		public async Task<VisitTimelineViewModel> AddCheckOut(CheckOutRequest request)
		{
			using (var conn = new SqlConnection(_connectionString))
			{
				if (conn.State == ConnectionState.Closed)
					conn.Open();

				var result = await conn.QueryFirstOrDefaultAsync<VisitTimelineViewModel>(
					"dbo.USP_CheckOut",
					new
					{
						request.VisitID,
						request.CheckOutByUserID
					},
					commandType: CommandType.StoredProcedure
				);

				return result;
			}
		}
		#endregion VisitTimeline

		#region Visit Request
		public async Task<IList<VisitRequestViewModel>> DepartmentVisitReport(int DeptID, DateTime StartDate, DateTime EndDate)
		{
			try
			{

				var parameters = new DynamicParameters();
				parameters.Add("@DeptID", DeptID, DbType.Int32);
				parameters.Add("@StartDate", StartDate, DbType.DateTime);
				parameters.Add("@EndDate", EndDate, DbType.DateTime);

				using (var conn = new SqlConnection(_connectionString))
				{
					if (conn.State == ConnectionState.Closed)
						conn.Open();

					var result = await conn.QueryAsync<VisitRequestViewModel>(
						"dbo.USP_DepartmentVisitReport",
						parameters,
						commandType: CommandType.StoredProcedure
					);

					return result.ToList();
				}
			}
			catch
			{
				throw;
			}
		}

		
		public async Task<VisitDetailResponse> GetVisitDetail(int VisitID)
		{
			var parameters = new DynamicParameters();
			parameters.Add("@VisitID", VisitID, DbType.Int32);

			using (var conn = new SqlConnection(_connectionString))
			{
				conn.Open();

				using (var multi = await conn.QueryMultipleAsync(
					"dbo.USP_GetVisitDetail",
					parameters,
					commandType: CommandType.StoredProcedure))
				{
					return new VisitDetailResponse
					{
						VisitInfo = (await multi.ReadAsync<VisitRequestViewModel>()).FirstOrDefault(),
						TeamMembers = (await multi.ReadAsync<VisitTeamMemberViewModel>()).ToList(),
						Devices = (await multi.ReadAsync<VisitDeviceViewModel>()).ToList(),
						Timeline = (await multi.ReadAsync<VisitTimelineViewModel>()).ToList()
					};
				}
			}
		}

		public async Task<IList<VisitRequestViewModel>> SendApprovalRequest(int VisitID, int SentBySecurityID, int IsEmergency, string EmergencyReason, int TokenValidMinutes)
		{
			try
			{

				var parameters = new DynamicParameters();
				parameters.Add("@VisitID", VisitID, DbType.Int32);
				parameters.Add("@SentBySecurityID", SentBySecurityID, DbType.Int32);
				parameters.Add("@IsEmergency", IsEmergency, DbType.Int32);
				parameters.Add("@EmergencyReason", EmergencyReason, DbType.String);
				parameters.Add("@TokenValidMinutes", TokenValidMinutes, DbType.Int32);

				using (var conn = new SqlConnection(_connectionString))
				{
					if (conn.State == ConnectionState.Closed)
						conn.Open();

					var result = await conn.QueryAsync<VisitRequestViewModel>("dbo.USP_SendApprovalRequest", parameters,
						commandType: CommandType.StoredProcedure);

					return result.ToList();
				}
			}
			catch
			{
				throw;
			}
		}
		//public async Task<IList<VisitRequestViewModel>> ProcessEmailApproval(string Token, string Decision, string RejectionReason)
		//{
		//	try
		//	{

		//		var parameters = new DynamicParameters();
		//		parameters.Add("@Token", Token, DbType.String);
		//		parameters.Add("@Decision", Decision, DbType.String);
		//		parameters.Add("@RejectionReason", RejectionReason, DbType.String);

		//		//parameters.Add("@Token", Token, DbType.Int32);
		//		//parameters.Add("@Decision", Decision, DbType.DateTime);
		//		//parameters.Add("@RejectionReason", RejectionReason, DbType.DateTime);

		//		using (var conn = new SqlConnection(_connectionString))
		//		{
		//			if (conn.State == ConnectionState.Closed)
		//				conn.Open();

		//			var result = await conn.QueryAsync<VisitRequestViewModel>(
		//				"dbo.USP_ProcessEmailApproval",
		//				parameters,
		//				commandType: CommandType.StoredProcedure
		//			);

		//			return result.ToList();
		//		}
		//	}
		//	catch
		//	{
		//		throw;
		//	}
		//}

		public async Task<IList<VisitRequestViewModel>> ProcessEmailApproval (string Token, string Decision, string RejectionReason)
		{
			try
			{
				var parameters = new DynamicParameters();

				parameters.Add("@Token", Token, DbType.String);
				parameters.Add("@Decision", Decision, DbType.String);
				parameters.Add("@RejectionReason", RejectionReason, DbType.String);

				using (var conn = new SqlConnection(_connectionString))
				{
					if (conn.State == ConnectionState.Closed)
						conn.Open();

					var result = await conn.QueryAsync<VisitRequestViewModel>
					(
						"dbo.USP_ProcessEmailApproval",
						parameters,
						commandType: CommandType.StoredProcedure
					);

					return result.ToList();
				}
			}
			catch
			{
				throw;
			}
		}

		public async Task<IList<VisitRequestViewModel>> HostRaisesEmergencyVisit(int VisitorID, [FromQuery] string FullName, [FromQuery] string MobileNumber, 
			string Email, string Company, int IDProofTypeID, 
			string IDNumber, string VehicleNumber, int UnitID, int DeptID, int GateID, string PurposeOfVisit, string EmergencyReason, int HostUserID)
		{

			try
			{

				var parameters = new DynamicParameters();
				parameters.Add("@VisitorID", VisitorID, DbType.Int32);
				parameters.Add("@FullName", FullName, DbType.String);
				parameters.Add("@MobileNumber", MobileNumber, DbType.String);
				parameters.Add("@Email", Email, DbType.String);
				parameters.Add("@Company", Company, DbType.String);
				parameters.Add("@IDProofTypeID", IDProofTypeID, DbType.Int32);
				parameters.Add("@IDNumber", IDNumber, DbType.String);
				parameters.Add("@VehicleNumber", VehicleNumber, DbType.String);
				parameters.Add("@UnitID", UnitID, DbType.Int32);
				parameters.Add("@DeptID", DeptID, DbType.Int32);
				parameters.Add("@GateID", GateID, DbType.Int32);
				parameters.Add("@PurposeOfVisit", PurposeOfVisit, DbType.String);
				parameters.Add("@EmergencyReason", EmergencyReason, DbType.String);
				parameters.Add("@HostUserID", HostUserID, DbType.Int32);

				using (var conn = new SqlConnection(_connectionString))
				{
					if (conn.State == ConnectionState.Closed)
						conn.Open();

					var result = await conn.QueryAsync<VisitRequestViewModel>(
						"dbo.USP_HostRaisesEmergencyVisit",
						parameters,
						commandType: CommandType.StoredProcedure
					);

					return result.ToList();
				}
			}
			catch
			{
				throw;
			}
		}

		//public async Task<IList<VisitorDashboardViewModel>> GetVisitorDashboard(int? Unitid,string? SearchText,string? StatusFilter,DateTime? FromDate,DateTime? ToDate,int PageNumber,int PageSize)
		//{
		//	try
		//	{
		//		var parameters = new DynamicParameters();

		//		parameters.Add("@UnitID", Unitid, DbType.Int32);
		//		parameters.Add("@SearchText", SearchText, DbType.String);
		//		parameters.Add("@StatusFilter", StatusFilter, DbType.String);
		//		parameters.Add("@FromDate", FromDate, DbType.Date);
		//		parameters.Add("@ToDate", ToDate, DbType.Date);
		//		parameters.Add("@PageNumber", PageNumber, DbType.Int32);
		//		parameters.Add("@PageSize", PageSize, DbType.Int32);

		//		using (var conn = new SqlConnection(_connectionString))
		//		{
		//			if (conn.State == ConnectionState.Closed)
		//				conn.Open();

		//			var result = await conn.QueryAsync<VisitorDashboardViewModel>("dbo.USP_GetVisitorDashboard",
		//				parameters,commandType: CommandType.StoredProcedure);

		//			return result.ToList();
		//		}
		//	}
		//	catch
		//	{
		//		throw;
		//	}
		//}

		public async Task<IEnumerable<VisitorDashboardViewModel>> GetVisitorDashboard(int? Unitid, string? SearchText, DateTime? FromDate,DateTime? ToDate)
		{
			using (var conn = new SqlConnection(_connectionString))
			{
				if (conn.State == ConnectionState.Closed)
					conn.Open();

				var result = await conn.QueryAsync<VisitorDashboardViewModel>(
					"USP_GetVisitorDashboard",
					new
					{
						UnitID = Unitid,
						SearchText = SearchText,
						FromDate = FromDate,
						ToDate = ToDate
					},
					commandType: CommandType.StoredProcedure
				);

				return result.ToList();
			}
		}
		
		public async Task<VisitorActionsViewModel> GetVisitorActions(int? VisitID)
		{
			try
			{
				var parameters = new DynamicParameters();
				parameters.Add("@VisitID", VisitID, DbType.Int32);

				using (var conn = new SqlConnection(_connectionString))
				{
					if (conn.State == ConnectionState.Closed)
						conn.Open();

					var result = await conn.QueryFirstOrDefaultAsync<VisitorActionsViewModel>(
						"dbo.USP_GetVisitorActions",
						parameters,
						commandType: CommandType.StoredProcedure);

					return result;
				}
			}
			catch
			{
				throw;
			}
		}
		#endregion Visit Request

		#region Gate
		public async Task<IList<DropdownVM>> GET_GateDD()
		{
			try
			{
				using (var conn = new SqlConnection(_connectionString))
				{
					if (conn.State == ConnectionState.Closed)
						conn.Open();

					return (IList<DropdownVM>)await conn.QueryAsync<DropdownVM>("dbo.USP_GateDD", commandType: CommandType.StoredProcedure);
				}
			}
			catch
			{
				throw;
			}
		}

		
		#endregion Gate



	}
}
