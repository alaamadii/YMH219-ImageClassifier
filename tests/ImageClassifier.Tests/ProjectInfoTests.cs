using ImageClassifier.Core;

namespace ImageClassifier.Tests;

public sealed class ProjectInfoTests
{
    [Fact]
    public void PlannedCategories_ContainsFourUniqueNonEmptyValues()
    {
        Assert.Equal(4, ProjectInfo.PlannedCategories.Count);
        Assert.Equal(
            ProjectInfo.PlannedCategories.Count,
            ProjectInfo.PlannedCategories.Distinct(StringComparer.OrdinalIgnoreCase).Count());
        Assert.All(ProjectInfo.PlannedCategories, category => Assert.False(string.IsNullOrWhiteSpace(category)));
    }
}
