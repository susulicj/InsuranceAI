using InsuranceAI.Application.Interfaces;
using InsuranceAI.Application.Services;
using InsuranceAI.Domain.Entities;
using Moq;
using InsuranceAI.Application.DTOs.InsurancePolicy;

namespace InsuranceAI.Tests.Services;

public class PolicyServiceTests
{
    private readonly Mock<IPolicyRepository> _policyRepositoryMock;
    private readonly PolicyService _policyService;

    public PolicyServiceTests()
    {
        _policyRepositoryMock = new Mock<IPolicyRepository>();

        _policyService = new PolicyService(
            _policyRepositoryMock.Object);
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnUserPolicies()
    {
        // Arrange
        var userId = Guid.NewGuid();

        var policies = new List<InsurancePolicy>
        {
            new()
            {
                Id = Guid.NewGuid(),
                FileName = "policy1.pdf",
                FilePath = "uploads/policy1.pdf",
                ContentType = "application/pdf",
                UserId = userId
            },
            new()
            {
                Id = Guid.NewGuid(),
                FileName = "policy2.pdf",
                FilePath = "uploads/policy2.pdf",
                ContentType = "application/pdf",
                UserId = userId
            }
        };

        _policyRepositoryMock
            .Setup(repo => repo.GetAllAsync(userId))
            .ReturnsAsync(policies);

        // Act
        var result = await _policyService.GetAllAsync(userId);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(2, result.Count());

        _policyRepositoryMock.Verify(
            repo => repo.GetAllAsync(userId),
            Times.Once);
    }
    [Fact]
    public async Task GetAllAsync_WhenUserHasNoPolicies_ShouldReturnEmptyList()
    {
        // Arrange
        var userId = Guid.NewGuid();

        _policyRepositoryMock
            .Setup(repo => repo.GetAllAsync(userId))
            .ReturnsAsync(new List<InsurancePolicy>());

        // Act
        var result = await _policyService.GetAllAsync(userId);

        // Assert
        Assert.NotNull(result);
        Assert.Empty(result);
    }

    [Fact]
    public async Task GetByIdAsync_WhenPolicyExists_ShouldReturnPolicy()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var policyId = Guid.NewGuid();

        var policy = new InsurancePolicy
        {
            Id = policyId,
            FileName = "test-policy.pdf",
            FilePath = "uploads/test-policy.pdf",
            ContentType = "application/pdf",
            UserId = userId
        };

        _policyRepositoryMock
            .Setup(repo => repo.GetByIdAsync(policyId, userId))
            .ReturnsAsync(policy);

        // Act
        var result = await _policyService.GetByIdAsync(policyId, userId);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(policyId, result.Id);
        Assert.Equal("test-policy.pdf", result.FileName);
        Assert.Equal(userId, result.UserId);
    }
    [Fact]
    public async Task CreateAsync_ShouldCreatePolicyForCurrentUser()
    {
        // Arrange
        var userId = Guid.NewGuid();

        var dto = new CreateInsurancePolicyDto
        {
            FileName = "new-policy.pdf",
            FilePath = "uploads/new-policy.pdf",
            ContentType = "application/pdf"
        };

        _policyRepositoryMock
            .Setup(repo => repo.CreateAsync(It.IsAny<InsurancePolicy>()))
            .ReturnsAsync((InsurancePolicy policy) => policy);

        // Act
        var result = await _policyService.CreateAsync(dto, userId);

        // Assert
        Assert.NotNull(result);
        Assert.NotEqual(Guid.Empty, result.Id);
        Assert.Equal("new-policy.pdf", result.FileName);
        Assert.Equal(userId, result.UserId);

        _policyRepositoryMock.Verify(
            repo => repo.CreateAsync(It.Is<InsurancePolicy>(
                p => p.UserId == userId &&
                    p.FileName == "new-policy.pdf")),
            Times.Once);
    }
    [Fact]
    public async Task DeleteAsync_ShouldCallRepositoryWithCorrectIds()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var policyId = Guid.NewGuid();

        _policyRepositoryMock
            .Setup(repo => repo.DeleteAsync(policyId, userId))
            .ReturnsAsync(true);

        // Act
        var result = await _policyService.DeleteAsync(policyId, userId);

        // Assert
        Assert.True(result);

        _policyRepositoryMock.Verify(
            repo => repo.DeleteAsync(policyId, userId),
            Times.Once);
    }
    [Fact]
    public async Task UpdateAsync_WhenPolicyExists_ShouldReturnUpdatedPolicy()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var policyId = Guid.NewGuid();

        var dto = new UpdateInsurancePolicyDto
        {
            FileName = "updated-policy.pdf",
            FilePath = "uploads/updated-policy.pdf",
            ContentType = "application/pdf"
        };

        _policyRepositoryMock
            .Setup(repo => repo.UpdateAsync(It.IsAny<InsurancePolicy>()))
            .ReturnsAsync((InsurancePolicy policy) => policy);

        // Act
        var result = await _policyService.UpdateAsync(policyId, userId, dto);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(policyId, result.Id);
        Assert.Equal(userId, result.UserId);
        Assert.Equal("updated-policy.pdf", result.FileName);

        _policyRepositoryMock.Verify(
            repo => repo.UpdateAsync(It.Is<InsurancePolicy>(
                p => p.Id == policyId && p.UserId == userId)),
            Times.Once);
    }
    [Fact]
    public async Task UpdateAsync_WhenPolicyDoesNotExist_ShouldReturnNull()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var policyId = Guid.NewGuid();

        var dto = new UpdateInsurancePolicyDto
        {
            FileName = "updated-policy.pdf",
            FilePath = "uploads/updated-policy.pdf",
            ContentType = "application/pdf"
        };

        _policyRepositoryMock
            .Setup(repo => repo.UpdateAsync(It.IsAny<InsurancePolicy>()))
            .ReturnsAsync((InsurancePolicy?)null);

        // Act
        var result = await _policyService.UpdateAsync(policyId, userId, dto);

        // Assert
        Assert.Null(result);
    }
}