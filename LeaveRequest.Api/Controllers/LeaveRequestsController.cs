using LeaveRequestApi.Dtos;
using LeaveRequestApi.Models;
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
            return BadRequestProblem("End date cannot be earlier than start date.");
        }

        if (!await _leaveRepository.EmployeeExistsAsync(request.EmployeeId))
        {
            return NotFoundProblem($"Employee {request.EmployeeId} was not found.");
        }

        var balance = await _leaveRepository.GetBalanceAsync(request.EmployeeId);
        if (balance is null)
        {
            return BadRequestProblem("Employee does not have a leave balance record.");
        }

        if (!LeaveRules.HasEnoughBalance(balance.RemainingLeaveDays, request.StartDate, request.EndDate))
        {
            return BadRequestProblem("Insufficient leave balance.");
        }

        var existingRequests = await _leaveRepository.GetRequestsByEmployeeAsync(request.EmployeeId);
        if (LeaveRules.HasOverlap(existingRequests, request.StartDate, request.EndDate))
        {
            return ConflictProblem("Leave request overlaps with an existing pending or approved request.");
        }

        var leaveRequest = new LeaveRequestEntity
        {
            EmployeeId = request.EmployeeId,
            StartDate = request.StartDate,
            EndDate = request.EndDate
        };

        await _leaveRepository.AddRequestAsync(leaveRequest);

        var response = MapToResponse(leaveRequest);

        return StatusCode(201, response);
    }

    [HttpPost("{id:int}/approve")]
    public async Task<ActionResult<LeaveRequestResponse>> Approve(int id)
    {
        var leaveRequest = await _leaveRepository.GetRequestByIdAsync(id);
        if (leaveRequest is null)
        {
            return NotFoundProblem($"Leave request with ID {id} was not found.");
        }

        if (!LeaveRules.CanBeDecided(leaveRequest.Status))
        {
            return ConflictProblem("Leave request has already been decided.");
        }

        var balance = await _leaveRepository.GetBalanceAsync(leaveRequest.EmployeeId);
        if (balance is null)
        {
            return ConflictProblem("Employee has no leave balance record.");
        }

        if (!LeaveRules.HasEnoughBalance(balance.RemainingLeaveDays, leaveRequest.StartDate, leaveRequest.EndDate))
        {
            return ConflictProblem("Leave balance no longer covers this leave request.");
        }

        var days = LeaveRules.CountDays(leaveRequest.StartDate, leaveRequest.EndDate);
        leaveRequest.Status = LeaveStatus.Approved;
        balance.RemainingLeaveDays -= days;

        await _leaveRepository.SaveChangesAsync();

        var response = MapToResponse(leaveRequest);

        return Ok(response);
    }

    [HttpPost("{id:int}/reject")]
    public async Task<ActionResult<LeaveRequestResponse>> Reject(int id)
    {
        var leaveRequest = await _leaveRepository.GetRequestByIdAsync(id);
        if (leaveRequest is null)
        {
            return NotFoundProblem($"Leave request with ID {id} was not found.");
        }

        if (!LeaveRules.CanBeDecided(leaveRequest.Status))
        {
            return ConflictProblem("Leave request has already been decided.");
        }

        leaveRequest.Status = LeaveStatus.Rejected;
        await _leaveRepository.SaveChangesAsync();

        var response = MapToResponse(leaveRequest);

        return Ok(response);
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<LeaveRequestResponse>>> GetAll(int? employeeId, LeaveStatus? status)
    {
        var leaveRequests = await _leaveRepository.GetRequestsAsync(employeeId, status);

        var response = leaveRequests.Select(MapToResponse);

        return Ok(response);
    }

    private BadRequestObjectResult BadRequestProblem(string detail) =>
        BadRequest(new ProblemDetails
        {
            Status = StatusCodes.Status400BadRequest,
            Title = "Bad Request",
            Detail = detail
        });

    private NotFoundObjectResult NotFoundProblem(string detail) =>
        NotFound(new ProblemDetails
        {
            Status = StatusCodes.Status404NotFound,
            Title = "Not Found",
            Detail = detail
        });

    private ConflictObjectResult ConflictProblem(string detail) =>
        Conflict(new ProblemDetails
        {
            Status = StatusCodes.Status409Conflict,
            Title = "Conflict",
            Detail = detail
        });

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