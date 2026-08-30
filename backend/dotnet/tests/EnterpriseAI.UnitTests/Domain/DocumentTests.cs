using EnterpriseAI.Domain.Entities;
using EnterpriseAI.Domain.Enums;

namespace EnterpriseAI.UnitTests.Domain;

public class DocumentTests
{
    [Fact]
    public void Create_ShouldStartAsPending()
    {
        var document = Document.Create(
            Guid.NewGuid(),
            "policy.pdf",
            "application/pdf",
            1024);

        Assert.Equal(
            DocumentStatus.Pending,
            document.Status);
    }

    [Fact]
    public void Document_ShouldFollowProcessingLifecycle()
    {
        var document = Document.Create(
            Guid.NewGuid(),
            "policy.pdf",
            "application/pdf",
            1024);

        document.StartProcessing();

        Assert.Equal(
            DocumentStatus.Processing,
            document.Status);

        document.MarkReady();

        Assert.Equal(
            DocumentStatus.Ready,
            document.Status);

        document.Archive();

        Assert.Equal(
            DocumentStatus.Archived,
            document.Status);
    }

    [Fact]
    public void MarkReady_ShouldRejectPendingDocument()
    {
        var document = Document.Create(
            Guid.NewGuid(),
            "policy.pdf",
            "application/pdf",
            1024);

        Assert.Throws<InvalidOperationException>(
            document.MarkReady);
    }
}