using System.Reflection;
using NUnit.Framework;

namespace ThunderKitTests
{
    [TestFixture]
    public class SolutionPostProcessorTests
    {
        [Test]
        public void ProjectGenerationCanRunBeforeTheSolutionCallback()
        {
            // A previous solution generation in the same editor may have populated the cache.
            var cache = typeof(SolutionPostProcessor).GetField("settings", BindingFlags.NonPublic | BindingFlags.Static);
            var previous = cache.GetValue(null);
            try
            {
                cache.SetValue(null, null);
                const string project = "<Project />";
                var result = SolutionPostProcessor.OnGeneratedCSProject("UnrelatedProject.csproj", project);
                Assert.That(result, Is.EqualTo(project));
            }
            finally
            {
                cache.SetValue(null, previous);
            }
        }
    }
}
