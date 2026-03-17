using PhyrosClassroom.Content.Infrastructure.Persistence;
using PhyrosClassroom.Content.Models;

namespace PhyrosClassroom.Content.Orchestration.Default;

public sealed class ReviewSitePageContentUseCase(ISitePageContentStore store) : IReviewSitePageContentUseCase
{
    public async Task<SitePageContentReadModel> ExecuteAsync(ReviewSitePageContentRequest request, CancellationToken cancellationToken = default)
    {
        var normalizedPageKey = (request.PageKey ?? string.Empty).Trim().ToLowerInvariant();
        var existing = await store.GetByPageKeyAsync(normalizedPageKey, cancellationToken)
            ?? throw new InvalidOperationException("Site page was not found.");

        var decision = NormalizeDecision(request.Decision);
        var reviewedByUserId = string.IsNullOrWhiteSpace(request.ReviewedByUserId) ? "unknown" : request.ReviewedByUserId.Trim();
        var reviewNotes = string.IsNullOrWhiteSpace(request.ReviewNotes) ? existing.ReviewNotes : request.ReviewNotes.Trim();
        var now = DateTimeOffset.UtcNow;

        var page = decision switch
        {
            "Approved" => existing with
            {
                Published = true,
                PublishedAtUtc = existing.PublishedAtUtc ?? now,
                PublishedByUserId = existing.PublishedByUserId ?? reviewedByUserId,
                RequiresReview = false,
                ReviewNotes = reviewNotes,
                UpdatedAtUtc = now,
                UpdatedByUserId = reviewedByUserId,
            },
            _ => existing with
            {
                Published = false,
                RequiresReview = true,
                ReviewNotes = reviewNotes,
                UpdatedAtUtc = now,
                UpdatedByUserId = reviewedByUserId,
            },
        };

        return await store.SaveAsync(page, cancellationToken);
    }

    private static string NormalizeDecision(string? decision) =>
        string.Equals(decision?.Trim(), "Approved", StringComparison.OrdinalIgnoreCase)
            ? "Approved"
            : "ChangesRequested";
}
