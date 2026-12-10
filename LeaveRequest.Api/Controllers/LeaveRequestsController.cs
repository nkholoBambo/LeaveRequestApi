using LeaveRequestApi.Dtos;
using LeaveRequestApi.Repositories;
using LeaveRequestApi.Services;
using Microsoft.AspNetCore.Mvc;
using LeaveRequestEntity = LeaveRequestApi.Models.LeaveRequest;

namespace LeaveRequestApi.Controllers;

[ApiController]
[Route("api/leave-requests")]
public class LeaveRequestsController : ControllerBase
{
    private readonly ILeaveRepository _leaveRepository;

    public LeaveRequestsController(ILeaveRepository leaveRepository)
    {
        _leaveRepository = leaveRepository;
    }

    [HttpPost]
    public async Task<ActionResult<LeaveRequestResponse>> Create(CreateLeaveRequestDto request)
    {
        if (request.EndDate < request.StartDate)
        {
            return BadRequest("End date cannot be earlier than start date.");
        }

        if (!await _leaveRepository.EmployeeExistsAsync(request.EmployeeId))
        {
            return NotFound($"Employee {request.EmployeeId} was not found.");
        }

        var balance = await _leaveRepository.GetBalanceAsync(request.EmployeeId);
        if (balance is null)
        {
            return BadRequest("Employee does not have a leave balance record.");
        }

        if (!LeaveRules.HasEnoughBalance(balance.RemainingLeaveDays, request.StartDate, request.EndDate))
        {
            return BadRequest("Insufficient leave balance.");
        }

        var existingRequests = await _leaveRepository.GetRequestsByEmployeeAsync(request.EmployeeId);
        if (LeaveRules.HasOverlap(existingRequests, request.StartDate, request.EndDate))
        {
            return Conflict("Leave request overlaps with an existing pending or approved request.");
        }

        var leaveRequest = new LeaveRequestEntity
        {
            EmployeeId = request.EmployeeId,
            StartDate = request.StartDate,
            EndDate = request.EndDate
        };

        await _leaveRepository.AddRequestAsync(leaveRequest);

        var response = new LeaveRequestResponse
        {
            LeaveRequestId = leaveRequest.LeaveRequestId,
            EmployeeId = leaveRequest.EmployeeId,
            StartDate = leaveRequest.StartDate,
            EndDate = leaveRequest.EndDate,
            Status = leaveRequest.Status.ToString()
        };

        return StatusCode(201, response);
    }
}
