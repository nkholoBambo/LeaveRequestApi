using LeaveRequestApi.Controllers;
using LeaveRequestApi.Dtos;
using LeaveRequestApi.Models;
using LeaveRequestApi.Tests.Fakes;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using LeaveRequestEntity = LeaveRequestApi.Models.LeaveRequest;

namespace LeaveRequestApi.Tests.Controllers;

public class LeaveRequestsControllerTests
{
    private static (LeaveRequestsController controller, FakeLeaveRepository fakeRepo, LeaveRequestEntity request) CreateScenario(
        int balance = 5,
        LeaveStatus status = LeaveStatus.Pending,
        int requestId = 10,
        int employeeId = 1)
    {
        var fakeRepo = new FakeLeaveRepository();
        fakeRepo.ExistingEmployeeIds.Add(employeeId);
        fakeRepo.Balances.Add(new LeaveBalance
        {
            EmployeeId = employeeId,
            RemainingLeaveDays = balance
        });

        var request = new LeaveRequestEntity
        {
            LeaveRequestId = requestId,
            EmployeeId = employeeId,
            StartDate = new DateOnly(2026, 12, 1),
            EndDate = new DateOnly(2026, 12, 3),
            Status = status
        };

        fakeRepo.Requests.Add(request);
        var controller = new LeaveRequestsController(fakeRepo);
        return (controller, fakeRepo, request);
    }

    private static (LeaveRequestsController controller, FakeLeaveRepository fakeRepo) CreateListScenario()
    {
        var fakeRepo = new FakeLeaveRepository();

        var request1 = new LeaveRequestEntity
        {
            LeaveRequestId = 1,
            EmployeeId = 1,
            StartDate = new DateOnly(2026, 12, 1),
            EndDate = new DateOnly(2026, 12, 3),
            Status = LeaveStatus.Pending
        };
        var request2 = new LeaveRequestEntity
        {
            LeaveRequestId = 2,
            EmployeeId = 1,
            StartDate = new DateOnly(2026, 12, 5),
            EndDate = new DateOnly(2026, 12, 7),
            Status = LeaveStatus.Approved
        };
        var request3 = new LeaveRequestEntity
        {
            LeaveRequestId = 3,
            EmployeeId = 1,
            StartDate = new DateOnly(2026, 12, 10),
            EndDate = new DateOnly(2026, 12, 12),
            Status = LeaveStatus.Rejected
        };
        var request4 = new LeaveRequestEntity
        {
            LeaveRequestId = 4,
            EmployeeId = 2,
            StartDate = new DateOnly(2026, 12, 1),
            EndDate = new DateOnly(2026, 12, 3),
            Status = LeaveStatus.Pending
        };
        var request5 = new LeaveRequestEntity
        {
            LeaveRequestId = 5,
            EmployeeId = 2,
            StartDate = new DateOnly(2026, 12, 5),
            EndDate = new DateOnly(2026, 12, 7),
            Status = LeaveStatus.Approved
        };
        fakeRepo.Requests.Add(request1);
        fakeRepo.Requests.Add(request2);
        fakeRepo.Requests.Add(request3);
        fakeRepo.Requests.Add(request4);
        fakeRepo.Requests.Add(request5);
        return (new LeaveRequestsController(fakeRepo), fakeRepo);
    }

    private static int GetBalance(FakeLeaveRepository fakeRepo, int employeeId = 1) =>
        fakeRepo.Balances.Single(b => b.EmployeeId == employeeId).RemainingLeaveDays;

    [Fact]
    public async Task Create_Returns400_WhenEndDateIsEarlierThanStartDate()
    {
        var fakeRepo = new FakeLeaveRepository();
        var controller = new LeaveRequestsController(fakeRepo);
        var dto = new CreateLeaveRequestDto
        {
            EmployeeId = 1,
            StartDate = new DateOnly(2026, 12, 5),
            EndDate = new DateOnly(2026, 12, 3)
        };

        var actionResult = await controller.Create(dto);

        Assert.IsType<BadRequestObjectResult>(actionResult.Result);
        Assert.Empty(fakeRepo.SavedRequests);
    }

    [Fact]
    public async Task Create_Returns404_WhenEmployeeDoesNotExist()
    {
        var fakeRepo = new FakeLeaveRepository();
        var controller = new LeaveRequestsController(fakeRepo);
        var dto = new CreateLeaveRequestDto
        {
            EmployeeId = 999,
            StartDate = new DateOnly(2026, 12, 1),
            EndDate = new DateOnly(2026, 12, 3)
        };

        var actionResult = await controller.Create(dto);

        var notFoundResult = Assert.IsType<NotFoundObjectResult>(actionResult.Result);
        var problem = Assert.IsType<ProblemDetails>(notFoundResult.Value);
        Assert.Equal(StatusCodes.Status404NotFound, problem.Status);
        Assert.Empty(fakeRepo.SavedRequests);
    }

    [Fact]
    public async Task Create_Returns400_WhenEmployeeHasNoBalanceRecord()
    {
        var fakeRepo = new FakeLeaveRepository();
        fakeRepo.ExistingEmployeeIds.Add(1);
        var controller = new LeaveRequestsController(fakeRepo);
        var dto = new CreateLeaveRequestDto
        {
            EmployeeId = 1,
            StartDate = new DateOnly(2026, 12, 1),
            EndDate = new DateOnly(2026, 12, 3)
        };

        var actionResult = await controller.Create(dto);

        Assert.IsType<BadRequestObjectResult>(actionResult.Result);
        Assert.Empty(fakeRepo.SavedRequests);
    }

    [Fact]
    public async Task Create_Returns400_WhenBalanceIsInsufficient()
    {
        var fakeRepo = new FakeLeaveRepository();
        fakeRepo.ExistingEmployeeIds.Add(1);
        fakeRepo.Balances.Add(new LeaveBalance
        {
            EmployeeId = 1,
            RemainingLeaveDays = 2
        });

        var controller = new LeaveRequestsController(fakeRepo);
        var dto = new CreateLeaveRequestDto
        {
            EmployeeId = 1,
            StartDate = new DateOnly(2026, 12, 1),
            EndDate = new DateOnly(2026, 12, 3)
        };

        var actionResult = await controller.Create(dto);

        var badRequestResult = Assert.IsType<BadRequestObjectResult>(actionResult.Result);
        var problem = Assert.IsType<ProblemDetails>(badRequestResult.Value);
        Assert.Equal(StatusCodes.Status400BadRequest, problem.Status);
        Assert.Empty(fakeRepo.SavedRequests);
    }

    [Fact]
    public async Task Create_Returns201_WhenRequestIsValidAndBalanceIsSufficient()
    {
        var fakeRepo = new FakeLeaveRepository();
        fakeRepo.ExistingEmployeeIds.Add(1);
        fakeRepo.Balances.Add(new LeaveBalance
        {
            EmployeeId = 1,
            RemainingLeaveDays = 5
        });

        var controller = new LeaveRequestsController(fakeRepo);
        var employeeId = 1;
        var startDate = new DateOnly(2026, 12, 1);
        var endDate = new DateOnly(2026, 12, 3);
        var dto = new CreateLeaveRequestDto
        {
            EmployeeId = employeeId,
            StartDate = startDate,
            EndDate = endDate
        };

        var actionResult = await controller.Create(dto);

        var objectResult = Assert.IsType<ObjectResult>(actionResult.Result);
        Assert.Equal(201, objectResult.StatusCode);

        var response = Assert.IsType<LeaveRequestResponse>(objectResult.Value);
        Assert.Equal(employeeId, response.EmployeeId);
        Assert.Equal(startDate, response.StartDate);
        Assert.Equal(endDate, response.EndDate);
        Assert.Equal("Pending", response.Status);

        var saved = Assert.Single(fakeRepo.SavedRequests);
        Assert.Equal(employeeId, saved.EmployeeId);
        Assert.Equal(startDate, saved.StartDate);
        Assert.Equal(endDate, saved.EndDate);
        Assert.Equal(LeaveStatus.Pending, saved.Status);
        Assert.Equal(5, GetBalance(fakeRepo, employeeId));
    }

    [Fact]
    public async Task Create_Returns400_WhenEndDateIsBeforeStartDate_EvenIfEmployeeDoesNotExist()
    {
        var fakeRepo = new FakeLeaveRepository();
        var controller = new LeaveRequestsController(fakeRepo);
        var dto = new CreateLeaveRequestDto
        {
            EmployeeId = 99,
            StartDate = new DateOnly(2026, 12, 3),
            EndDate = new DateOnly(2026, 12, 1)
        };

        var actionResult = await controller.Create(dto);

        Assert.IsType<BadRequestObjectResult>(actionResult.Result);
        Assert.Empty(fakeRepo.SavedRequests);
    }

    [Fact]
    public async Task Create_Returns409_WhenRequestOverlapsActivePendingRequest()
    {
        var fakeRepo = new FakeLeaveRepository();
        fakeRepo.ExistingEmployeeIds.Add(1);
        fakeRepo.Balances.Add(new LeaveBalance
        {
            EmployeeId = 1,
            RemainingLeaveDays = 5
        });
        fakeRepo.Requests.Add(new LeaveRequestEntity
        {
            LeaveRequestId = 10,
            EmployeeId = 1,
            StartDate = new DateOnly(2026, 12, 1),
            EndDate = new DateOnly(2026, 12, 3),
            Status = LeaveStatus.Pending
        });

        var controller = new LeaveRequestsController(fakeRepo);
        var dto = new CreateLeaveRequestDto
        {
            EmployeeId = 1,
            StartDate = new DateOnly(2026, 12, 2),
            EndDate = new DateOnly(2026, 12, 4)
        };

        var actionResult = await controller.Create(dto);

        var conflictResult = Assert.IsType<ConflictObjectResult>(actionResult.Result);
        Assert.Equal(409, conflictResult.StatusCode);
        Assert.Empty(fakeRepo.SavedRequests);
    }

    [Fact]
    public async Task Create_Returns201_WhenOverlappingRequestIsRejected()
    {
        var fakeRepo = new FakeLeaveRepository();
        fakeRepo.ExistingEmployeeIds.Add(1);
        fakeRepo.Balances.Add(new LeaveBalance
        {
            EmployeeId = 1,
            RemainingLeaveDays = 5
        });
        fakeRepo.Requests.Add(new LeaveRequestEntity
        {
            LeaveRequestId = 11,
            EmployeeId = 1,
            StartDate = new DateOnly(2026, 12, 1),
            EndDate = new DateOnly(2026, 12, 3),
            Status = LeaveStatus.Rejected
        });

        var controller = new LeaveRequestsController(fakeRepo);
        var dto = new CreateLeaveRequestDto
        {
            EmployeeId = 1,
            StartDate = new DateOnly(2026, 12, 2),
            EndDate = new DateOnly(2026, 12, 4)
        };

        var actionResult = await controller.Create(dto);

        var objectResult = Assert.IsType<ObjectResult>(actionResult.Result);
        Assert.Equal(201, objectResult.StatusCode);

        var response = Assert.IsType<LeaveRequestResponse>(objectResult.Value);
        Assert.Equal("Pending", response.Status);

        var saved = Assert.Single(fakeRepo.SavedRequests);
        Assert.Equal(1, saved.EmployeeId);
        Assert.Equal(new DateOnly(2026, 12, 2), saved.StartDate);
        Assert.Equal(new DateOnly(2026, 12, 4), saved.EndDate);
        Assert.Equal(LeaveStatus.Pending, saved.Status);
        Assert.Equal(5, GetBalance(fakeRepo));
    }

    [Fact]
    public async Task Create_Returns400_WhenBalanceIsInsufficientEvenIfRequestOverlaps()
    {
        var fakeRepo = new FakeLeaveRepository();
        fakeRepo.ExistingEmployeeIds.Add(1);
        fakeRepo.Balances.Add(new LeaveBalance
        {
            EmployeeId = 1,
            RemainingLeaveDays = 2
        });
        fakeRepo.Requests.Add(new LeaveRequestEntity
        {
            LeaveRequestId = 12,
            EmployeeId = 1,
            StartDate = new DateOnly(2026, 12, 1),
            EndDate = new DateOnly(2026, 12, 3),
            Status = LeaveStatus.Pending
        });

        var controller = new LeaveRequestsController(fakeRepo);
        var dto = new CreateLeaveRequestDto
        {
            EmployeeId = 1,
            StartDate = new DateOnly(2026, 12, 2),
            EndDate = new DateOnly(2026, 12, 4)
        };

        var actionResult = await controller.Create(dto);

        Assert.IsType<BadRequestObjectResult>(actionResult.Result);
        Assert.Empty(fakeRepo.SavedRequests);
    }

    [Fact]
    public async Task Create_Returns201_WhenBalanceExactlyCoversRequest()
    {
        var fakeRepo = new FakeLeaveRepository();
        fakeRepo.ExistingEmployeeIds.Add(1);
        fakeRepo.Balances.Add(new LeaveBalance
        {
            EmployeeId = 1,
            RemainingLeaveDays = 3
        });

        var controller = new LeaveRequestsController(fakeRepo);
        var employeeId = 1;
        var startDate = new DateOnly(2026, 12, 1);
        var endDate = new DateOnly(2026, 12, 3);

        var request = new CreateLeaveRequestDto
        {
            EmployeeId = employeeId,
            StartDate = startDate,
            EndDate = endDate
        };

        var actionResult = await controller.Create(request);

        var objectResult = Assert.IsType<ObjectResult>(actionResult.Result);
        Assert.Equal(201, objectResult.StatusCode);

        var response = Assert.IsType<LeaveRequestResponse>(objectResult.Value);
        Assert.Equal(employeeId, response.EmployeeId);
        Assert.Equal(startDate, response.StartDate);
        Assert.Equal(endDate, response.EndDate);
        Assert.Equal(LeaveStatus.Pending.ToString(), response.Status);

        var saved = Assert.Single(fakeRepo.SavedRequests);
        Assert.Equal(employeeId, saved.EmployeeId);
        Assert.Equal(startDate, saved.StartDate);
        Assert.Equal(endDate, saved.EndDate);
        Assert.Equal(LeaveStatus.Pending, saved.Status);
        Assert.Equal(3, GetBalance(fakeRepo, employeeId));
    }

    // Case 1: Approve Pending 3-day request, balance 5 -> 200 Ok, Approved, balance 2, SaveChanges = 1
    [Fact]
    public async Task Approve_PendingThreeDayRequest_WithBalanceFive_ReturnsOkAndDeductsBalance()
    {
        var (controller, fakeRepo, request) = CreateScenario(balance: 5, status: LeaveStatus.Pending);

        var actionResult = await controller.Approve(request.LeaveRequestId);

        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var response = Assert.IsType<LeaveRequestResponse>(okResult.Value);
        Assert.Equal("Approved", response.Status);
        Assert.Equal(LeaveStatus.Approved, request.Status);
        Assert.Equal(2, GetBalance(fakeRepo));
        Assert.Equal(1, fakeRepo.SaveChangesCallCount);
    }

    // Case 2: Reject Pending 3-day request, balance 5 -> 200 Ok, Rejected, balance 5, SaveChanges = 1
    [Fact]
    public async Task Reject_PendingThreeDayRequest_WithBalanceFive_ReturnsOkAndKeepsBalance()
    {
        var (controller, fakeRepo, request) = CreateScenario(balance: 5, status: LeaveStatus.Pending);

        var actionResult = await controller.Reject(request.LeaveRequestId);

        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var response = Assert.IsType<LeaveRequestResponse>(okResult.Value);
        Assert.Equal("Rejected", response.Status);
        Assert.Equal(LeaveStatus.Rejected, request.Status);
        Assert.Equal(5, GetBalance(fakeRepo));
        Assert.Equal(1, fakeRepo.SaveChangesCallCount);
    }

    // Cases 3 & 5: Approve already-decided request (Approved or Rejected) -> 409 Conflict, status unchanged, balance 5, SaveChanges = 0
    [Theory]
    [InlineData(LeaveStatus.Approved)]
    [InlineData(LeaveStatus.Rejected)]
    public async Task Approve_AlreadyDecidedRequest_ReturnsConflictWithoutChangingState(LeaveStatus decidedStatus)
    {
        var (controller, fakeRepo, request) = CreateScenario(balance: 5, status: decidedStatus);

        var actionResult = await controller.Approve(request.LeaveRequestId);

        var conflictResult = Assert.IsType<ConflictObjectResult>(actionResult.Result);
        var problem = Assert.IsType<ProblemDetails>(conflictResult.Value);
        Assert.Equal(StatusCodes.Status409Conflict, problem.Status);
        Assert.Equal(decidedStatus, request.Status);
        Assert.Equal(5, GetBalance(fakeRepo));
        Assert.Equal(0, fakeRepo.SaveChangesCallCount);
    }

    // Cases 4 & 6: Reject already-decided request (Approved or Rejected) -> 409 Conflict, status unchanged, balance 5, SaveChanges = 0
    [Theory]
    [InlineData(LeaveStatus.Approved)]
    [InlineData(LeaveStatus.Rejected)]
    public async Task Reject_AlreadyDecidedRequest_ReturnsConflictWithoutChangingState(LeaveStatus decidedStatus)
    {
        var (controller, fakeRepo, request) = CreateScenario(balance: 5, status: decidedStatus);

        var actionResult = await controller.Reject(request.LeaveRequestId);

        Assert.IsType<ConflictObjectResult>(actionResult.Result);
        Assert.Equal(decidedStatus, request.Status);
        Assert.Equal(5, GetBalance(fakeRepo));
        Assert.Equal(0, fakeRepo.SaveChangesCallCount);
    }

    // Case 7: Approve non-existent id 999 with employee balance 5 -> 404 NotFound, balance stays 5, SaveChanges = 0
    [Fact]
    public async Task Approve_NonExistentRequestId_ReturnsNotFoundAndLeavesBalanceUnchanged()
    {
        var (controller, fakeRepo, _) = CreateScenario(balance: 5, status: LeaveStatus.Pending);

        var actionResult = await controller.Approve(999);

        Assert.IsType<NotFoundObjectResult>(actionResult.Result);
        Assert.Equal(5, GetBalance(fakeRepo));
        Assert.Equal(0, fakeRepo.SaveChangesCallCount);
    }

    // Case 8: Reject non-existent id 999 with employee balance 5 -> 404 NotFound, balance stays 5, SaveChanges = 0
    [Fact]
    public async Task Reject_NonExistentRequestId_ReturnsNotFoundAndLeavesBalanceUnchanged()
    {
        var (controller, fakeRepo, _) = CreateScenario(balance: 5, status: LeaveStatus.Pending);

        var actionResult = await controller.Reject(999);

        Assert.IsType<NotFoundObjectResult>(actionResult.Result);
        Assert.Equal(5, GetBalance(fakeRepo));
        Assert.Equal(0, fakeRepo.SaveChangesCallCount);
    }

    // Case 9: Approve Pending 3-day request when balance is 2 -> 409 Conflict, stays Pending, balance stays 2, SaveChanges = 0
    [Fact]
    public async Task Approve_PendingThreeDayRequest_WithInsufficientBalanceTwo_ReturnsConflictAndKeepsPending()
    {
        var (controller, fakeRepo, request) = CreateScenario(balance: 2, status: LeaveStatus.Pending);

        var actionResult = await controller.Approve(request.LeaveRequestId);

        Assert.IsType<ConflictObjectResult>(actionResult.Result);
        Assert.Equal(LeaveStatus.Pending, request.Status);
        Assert.Equal(2, GetBalance(fakeRepo));
        Assert.Equal(0, fakeRepo.SaveChangesCallCount);
    }

    // Case 10: Approve Pending 3-day request when balance is exact 3 -> 200 Ok, Approved, balance becomes 0, SaveChanges = 1
    [Fact]
    public async Task Approve_PendingThreeDayRequest_WithExactBalanceThree_ReturnsOkAndLeavesZeroBalance()
    {
        var (controller, fakeRepo, request) = CreateScenario(balance: 3, status: LeaveStatus.Pending);

        var actionResult = await controller.Approve(request.LeaveRequestId);

        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var response = Assert.IsType<LeaveRequestResponse>(okResult.Value);
        Assert.Equal("Approved", response.Status);
        Assert.Equal(LeaveStatus.Approved, request.Status);
        Assert.Equal(0, GetBalance(fakeRepo));
        Assert.Equal(1, fakeRepo.SaveChangesCallCount);
    }

    [Theory]
    // Case 1: With no employeeId or status filter applied, all five stored requests match
    [InlineData(null, null, new[] { 1, 2, 3, 4, 5 })]
    // Case 2: Only requests belonging to Employee 1 match
    [InlineData(1, null, new[] { 1, 2, 3 })]
    // Case 3: Only requests belonging to Employee 2 match
    [InlineData(2, null, new[] { 4, 5 })]
    // Case 4: Pending requests for both Employee 1 and Employee 2 match
    [InlineData(null, LeaveStatus.Pending, new[] { 1, 4 })]
    // Case 5: Only the Approved request belonging to Employee 1 matches
    [InlineData(1, LeaveStatus.Approved, new[] { 2 })]
    // Case 6: Employee 2 has no Rejected requests, so an empty list is returned
    [InlineData(2, LeaveStatus.Rejected, new int[] { })]
    // Case 7: No requests match Employee 3, so an empty list is returned
    [InlineData(3, null, new int[] { })]
    public async Task GetAll_ReturnsExpectedRequestIds_ForFilterCombination(
        int? employeeId,
        LeaveStatus? status,
        int[] expectedIds)
    {
        var (controller, _) = CreateListScenario();

        var actionResult = await controller.GetAll(employeeId, status);

        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var items = Assert.IsAssignableFrom<IEnumerable<LeaveRequestResponse>>(okResult.Value);
        var actualIds = items.Select(r => r.LeaveRequestId);
        Assert.Equal(expectedIds, actualIds);
    }

    [Fact]
    public async Task GetAll_MapsLeaveRequestFieldsAccurately_WhenFilteredByEmployeeAndStatus()
    {
        var (controller, _) = CreateListScenario();

        var actionResult = await controller.GetAll(1, LeaveStatus.Approved);

        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var items = Assert.IsAssignableFrom<IEnumerable<LeaveRequestResponse>>(okResult.Value);
        var response = Assert.Single(items);

        Assert.Equal(2, response.LeaveRequestId);
        Assert.Equal(1, response.EmployeeId);
        Assert.Equal(new DateOnly(2026, 12, 5), response.StartDate);
        Assert.Equal(new DateOnly(2026, 12, 7), response.EndDate);
        Assert.Equal("Approved", response.Status);
    }

    [Fact]
    public async Task Approve_WhenBalanceRecordMissing_ReturnsConflictWithoutSaving()
    {
        var (controller, fakeRepo, request) = CreateScenario(1);
        fakeRepo.Balances.Clear();

        var result = await controller.Approve(request.LeaveRequestId);

        var conflict = Assert.IsType<ConflictObjectResult>(result.Result);
        var problem = Assert.IsType<ProblemDetails>(conflict.Value);
        Assert.Contains("no leave balance", problem.Detail, StringComparison.OrdinalIgnoreCase);

        var updated = await fakeRepo.GetRequestByIdAsync(request.LeaveRequestId);
        Assert.NotNull(updated);
        Assert.Equal(LeaveStatus.Pending, updated.Status);
        Assert.Equal(0, fakeRepo.SaveChangesCallCount);
    }
}