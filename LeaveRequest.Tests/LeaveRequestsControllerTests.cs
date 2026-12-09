using LeaveRequestApi.Controllers;
using LeaveRequestApi.Dtos;
using LeaveRequestApi.Models;
using LeaveRequestApi.Repositories;
using LeaveRequestApi.Tests.Fakes;
using Microsoft.AspNetCore.Mvc;

namespace LeaveRequestApi.Tests.Controllers
{
    public class LeaveRequestsControllerTests
    {
        [Fact]
        public async Task Create_Returns201_WhenRequestIsValidAndBalanceIsSufficient()
        {
            // Arrange
            var fakeRepo = new FakeLeaveRepository();
            fakeRepo.ExistingEmployeeIds.Add(1);
            fakeRepo.Balances.Add(new LeaveBalance
            {
                EmployeeId = 1,
                RemainingLeaveDays = 5
            });

            var controller = new LeaveRequestsController(fakeRepo);
            var request = new CreateLeaveRequestDto
            {
                EmployeeId = 1,
                StartDate = new DateOnly(2026, 12, 1),
                EndDate = new DateOnly(2026, 12, 3)
            };

            // Act
            var result = await controller.Create(request);

            // Assert
            var objectResult = Assert.IsType<ObjectResult>(result.Result);
            Assert.Equal(201, objectResult.StatusCode);

            var response = Assert.IsType<LeaveRequestResponse>(objectResult.Value);
            Assert.Equal("Pending", response.Status);
            Assert.Equal(request.EmployeeId, response.EmployeeId);
            Assert.Equal(request.StartDate, response.StartDate);
            Assert.Equal(request.EndDate, response.EndDate);

            var saved = Assert.Single(fakeRepo.SavedRequests);
            Assert.Equal(LeaveStatus.Pending, saved.Status);
            Assert.Equal(request.EmployeeId, saved.EmployeeId);
            Assert.Equal(request.StartDate, saved.StartDate);
            Assert.Equal(request.EndDate, saved.EndDate);
            Assert.Equal(5, fakeRepo.Balances.Single(b => b.EmployeeId == 1).RemainingLeaveDays);
        }

        [Fact]
        public async Task Create_Returns400_WhenEndDateIsBeforeStartDate()
        {
            // Arrange
            var fakeRepo = new FakeLeaveRepository();
            fakeRepo.ExistingEmployeeIds.Add(1);

            var controller = new LeaveRequestsController(fakeRepo);
            var request = new CreateLeaveRequestDto
            {
                EmployeeId = 1,
                StartDate = new DateOnly(2026, 12, 3),
                EndDate = new DateOnly(2026, 12, 1)
            };

            // Act
            var result = await controller.Create(request);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result.Result);
            Assert.Empty(fakeRepo.SavedRequests);
        }

        [Fact]
        public async Task Create_Returns404_WhenEmployeeDoesNotExist()
        {
            // Arrange
            var fakeRepo = new FakeLeaveRepository();

            var controller = new LeaveRequestsController(fakeRepo);
            var request = new CreateLeaveRequestDto
            {
                EmployeeId = 999,
                StartDate = new DateOnly(2026, 12, 1),
                EndDate = new DateOnly(2026, 12, 3)
            };

            // Act
            var result = await controller.Create(request);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result.Result);
            Assert.Empty(fakeRepo.SavedRequests);
        }

        [Fact]
        public async Task Create_Returns400_WhenLeaveBalanceIsInsufficient()
        {
            // Arrange
            var fakeRepo = new FakeLeaveRepository();
            fakeRepo.ExistingEmployeeIds.Add(1);
            fakeRepo.Balances.Add(new LeaveBalance
            {
                EmployeeId = 1,
                RemainingLeaveDays = 2
            });

            var controller = new LeaveRequestsController(fakeRepo);
            var request = new CreateLeaveRequestDto
            {
                EmployeeId = 1,
                StartDate = new DateOnly(2026, 12, 1),
                EndDate = new DateOnly(2026, 12, 3)
            };

            // Act
            var result = await controller.Create(request);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result.Result);
            Assert.Empty(fakeRepo.SavedRequests);
        }

        [Fact]
        public async Task Create_Returns201_WhenLeaveBalanceIsExactlySufficient()
        {
            // Arrange
            var fakeRepo = new FakeLeaveRepository();
            fakeRepo.ExistingEmployeeIds.Add(1);
            fakeRepo.Balances.Add(new LeaveBalance
            {
                EmployeeId = 1,
                RemainingLeaveDays = 3
            });

            var controller = new LeaveRequestsController(fakeRepo);
            var request = new CreateLeaveRequestDto
            {
                EmployeeId = 1,
                StartDate = new DateOnly(2026, 12, 1),
                EndDate = new DateOnly(2026, 12, 3)
            };

            // Act
            var result = await controller.Create(request);

            // Assert
            var objectResult = Assert.IsType<ObjectResult>(result.Result);
            Assert.Equal(201, objectResult.StatusCode);

            var response = Assert.IsType<LeaveRequestResponse>(objectResult.Value);
            Assert.Equal("Pending", response.Status);
            Assert.Equal(request.EmployeeId, response.EmployeeId);
            Assert.Equal(request.StartDate, response.StartDate);
            Assert.Equal(request.EndDate, response.EndDate);

            var saved = Assert.Single(fakeRepo.SavedRequests);
            Assert.Equal(LeaveStatus.Pending, saved.Status);
            Assert.Equal(request.EmployeeId, saved.EmployeeId);
            Assert.Equal(request.StartDate, saved.StartDate);
            Assert.Equal(request.EndDate, saved.EndDate);
            Assert.Equal(3, fakeRepo.Balances.Single(b => b.EmployeeId == 1).RemainingLeaveDays);
        }

        [Fact]
        public async Task Create_Returns400_WhenEmployeeHasNoLeaveBalance()
        {
            // Arrange
            var fakeRepo = new FakeLeaveRepository();
            fakeRepo.ExistingEmployeeIds.Add(1);

            var controller = new LeaveRequestsController(fakeRepo);
            var request = new CreateLeaveRequestDto
            {
                EmployeeId = 1,
                StartDate = new DateOnly(2026, 12, 1),
                EndDate = new DateOnly(2026, 12, 3)
            };

            // Act
            var result = await controller.Create(request);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result.Result);
            Assert.Empty(fakeRepo.SavedRequests);
        }

        [Fact]
        public async Task Create_Returns400_WhenEmployeeMissingAndDatesAreReversed()
        {
            // Arrange
            var fakeRepo = new FakeLeaveRepository();

            var controller = new LeaveRequestsController(fakeRepo);
            var request = new CreateLeaveRequestDto
            {
                EmployeeId = 999,
                StartDate = new DateOnly(2026, 12, 3),
                EndDate = new DateOnly(2026, 12, 1)
            };

            // Act
            var result = await controller.Create(request);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result.Result);
            Assert.Empty(fakeRepo.SavedRequests);
        }
    }
}