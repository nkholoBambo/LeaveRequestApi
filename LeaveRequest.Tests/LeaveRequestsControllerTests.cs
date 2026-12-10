using LeaveRequestApi.Controllers;
using LeaveRequestApi.Dtos;
using LeaveRequestApi.Models;
using LeaveRequestApi.Tests.Fakes;
using Microsoft.AspNetCore.Mvc;
using LeaveRequestEntity = LeaveRequestApi.Models.LeaveRequest;

namespace LeaveRequestApi.Tests.Controllers;

public class LeaveRequestsControllerTests
{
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

        Assert.IsType<NotFoundObjectResult>(actionResult.Result);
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

        Assert.IsType<BadRequestObjectResult>(actionResult.Result);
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
        var dto = new CreateLeaveRequestDto
        {
            EmployeeId = 1,
            StartDate = new DateOnly(2026, 12, 1),
            EndDate = new DateOnly(2026, 12, 3)
        };

        var actionResult = await controller.Create(dto);

        var objectResult = Assert.IsType<ObjectResult>(actionResult.Result);
        Assert.Equal(201, objectResult.StatusCode);

        var response = Assert.IsType<LeaveRequestResponse>(objectResult.Value);
        Assert.Equal("Pending", response.Status);

        var saved = Assert.Single(fakeRepo.SavedRequests);
        Assert.Equal(1, saved.EmployeeId);
        Assert.Equal(new DateOnly(2026, 12, 1), saved.StartDate);
        Assert.Equal(new DateOnly(2026, 12, 3), saved.EndDate);
        Assert.Equal(LeaveStatus.Pending, saved.Status);
        Assert.Equal(5, fakeRepo.Balances.Single(b => b.EmployeeId == 1).RemainingLeaveDays);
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
        Assert.Equal(5, fakeRepo.Balances.Single(b => b.EmployeeId == 1).RemainingLeaveDays);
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
    public async Task Create_Returns201_AndSavesRequest_WhenRequestIsValid()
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

        Assert.Single(fakeRepo.SavedRequests);
    }
}