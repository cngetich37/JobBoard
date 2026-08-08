using JobBoard.Domain.Entities;
using JobBoard.Domain.Enums;
using Xunit;

namespace JobBoard.Domain.UnitTests;

/// <summary>
/// Tests for domain entity defaults and initialization.
/// </summary>
public class EntityDefaultsTests
{
    [Fact]
    public void JobPost_Constructor_ShouldInitializeWithDefaults()
    {
        // Arrange & Act
        var jobPost = new JobPost();

        // Assert
        Assert.NotEqual(Guid.Empty, jobPost.Id);
        Assert.Equal(JobStatus.Draft, jobPost.Status);
        Assert.Empty(jobPost.Applications);
        Assert.Equal("USD", jobPost.SalaryCurrency);
    }

    [Fact]
    public void AuditableEntity_Constructor_ShouldInitializeWithNewGuid()
    {
        // Arrange & Act
        var jobPost = new JobPost();
        var employerProfile = new EmployerProfile();

        // Assert
        Assert.NotEqual(Guid.Empty, jobPost.Id);
        Assert.NotEqual(Guid.Empty, employerProfile.Id);
        Assert.NotEqual(jobPost.Id, employerProfile.Id);
    }

    [Fact]
    public void JobSeekerProfile_Constructor_ShouldInitializeCollections()
    {
        // Arrange & Act
        var profile = new JobSeekerProfile();

        // Assert
        Assert.NotNull(profile.Resumes);
        Assert.NotNull(profile.Applications);
        Assert.Empty(profile.Resumes);
        Assert.Empty(profile.Applications);
    }

    [Fact]
    public void EmployerProfile_Constructor_ShouldInitializeCollections()
    {
        // Arrange & Act
        var profile = new EmployerProfile();

        // Assert
        Assert.NotNull(profile.JobPosts);
        Assert.Empty(profile.JobPosts);
    }

    [Fact]
    public void Resume_Constructor_ShouldInitialize()
    {
        // Arrange & Act
        var resume = new Resume();

        // Assert
        Assert.NotEqual(Guid.Empty, resume.Id);
        Assert.NotEqual(Guid.Empty, resume.JobSeekerProfileId);
    }

    [Fact]
    public void Category_Constructor_ShouldInitializeCollections()
    {
        // Arrange & Act
        var category = new Category();

        // Assert
        Assert.NotNull(category.SubCategories);
        Assert.Empty(category.SubCategories);
    }

    [Fact]
    public void JobApplication_Constructor_ShouldInitializeWithDefaults()
    {
        // Arrange & Act
        var application = new JobApplication();

        // Assert
        Assert.NotEqual(Guid.Empty, application.Id);
        Assert.Equal(ApplicationStatus.Submitted, application.Status);
        Assert.NotNull(application.StatusHistory);
        Assert.Empty(application.StatusHistory);
    }

    [Fact]
    public void ApplicationStatusLog_Constructor_ShouldInitialize()
    {
        // Arrange & Act
        var log = new ApplicationStatusLog();

        // Assert
        Assert.NotEqual(Guid.Empty, log.Id);
        Assert.NotEqual(Guid.Empty, log.JobApplicationId);
    }

    [Fact]
    public void SiteSetting_CanBeInitialized()
    {
        // Arrange
        var key = "test_key";
        var value = "test_value";

        // Act
        var setting = new SiteSetting { Key = key, Value = value };

        // Assert
        Assert.Equal(key, setting.Key);
        Assert.Equal(value, setting.Value);
    }
}
