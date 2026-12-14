using LeaveRequestApi.Dtos;
using LeaveRequestApi.Repositories;
using LeaveRequestApi.Services;
using Microsoft.AspNetCore.Mvc;
using LeaveRequestEntity = LeaveRequestApi.Models.LeaveRequest;
using LeaveRequestApi.Models;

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

    [HttpPost("{id:int}/approve")]
    public async Task<ActionResult<LeaveRequestResponse>> Approve(int id)
    {
        var leaveRequest = await _leaveRepository.GetRequestByIdAsync(id);
        if (leaveRequest is null)
        {
            return NotFound($"Leave request with ID {id} was not found.");
        }

        if (!LeaveRules.CanBeDecided(leaveRequest.Status))
        {
            return Conflict("Leave request has already been decided.");
        }

        var balance = await _leaveRepository.GetBalanceAsync(leaveRequest.EmployeeId);
        if (balance is null || !LeaveRules.HasEnoughBalance(balance.RemainingLeaveDays, leaveRequest.StartDate, leaveRequest.EndDate))
        {
            return Conflict("Leave balance no longer covers this leave request.");
        }

        var days = LeaveRules.CountDays(leaveRequest.StartDate, leaveRequest.EndDate);
        leaveRequest.Status = LeaveStatus.Approved;
        balance.RemainingLeaveDays -= days;

        await _leaveRepository.SaveChangesAsync();

        var response = new LeaveRequestResponse
        {
            LeaveRequestId = leaveRequest.LeaveRequestId,
            EmployeeId = leaveRequest.EmployeeId,
            StartDate = leaveRequest.StartDate,
            EndDate = leaveRequest.EndDate,
            Status = leaveRequest.Status.ToString()
        };

        return Ok(response);
    }

    [HttpPost("{id:int}/reject")]
    public async Task<ActionResult<LeaveRequestResponse>> Reject(int id)
    {
        var leaveRequest = await _leaveRepository.GetRequestByIdAsync(id);
        if (leaveRequest is null)
        {
            return NotFound($"Leave request with ID {id} was not found.");
        }

        if (!LeaveRules.CanBeDecided(leaveRequest.Status))
        {
            return Conflict("Leave request has already been decided.");
        }

        leaveRequest.Status = LeaveStatus.Rejected;
        await _leaveRepository.SaveChangesAsync();

        var response = new LeaveRequestResponse
        {
            LeaveRequestId = leaveRequest.LeaveRequestId,
            EmployeeId = leaveRequest.EmployeeId,
            StartDate = leaveRequest.StartDate,
            EndDate = leaveRequest.EndDate,
            Status = leaveRequest.Status.ToString()
        };

        return Ok(response);
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<LeaveRequestResponse>>> GetAll(int? employeeId, LeaveStatus? status)
    {
        var leaveRequests = await _leaveRepository.GetRequestsAsync(employeeId, status);

        var response = leaveRequests.Select(MapToResponse);



        return Ok(response);
    }

    private static LeaveRequestResponse MapToResponse(LeaveRequestEntity leaveRequest)
    {
        return new LeaveRequestResponse
        {
            LeaveRequestId = leaveRequest.LeaveRequestId,
            EmployeeId = leaveRequest.EmployeeId,
            StartDate = leaveRequest.StartDate,
            EndDate = leaveRequest.EndDate,
            Status = leaveRequest.Status.ToString()
        };
    }
}
