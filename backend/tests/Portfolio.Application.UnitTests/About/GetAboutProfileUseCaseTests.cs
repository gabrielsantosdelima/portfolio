using Portfolio.Application.About;
using Portfolio.Application.Common;
using Portfolio.Domain.About;

namespace Portfolio.Application.UnitTests.About;

public sealed class GetAboutProfileUseCaseTests
{
    private readonly IAboutProfileCatalog aboutProfileCatalog = Substitute.For<IAboutProfileCatalog>();

    [Fact]
    public async Task ExecuteAsync_MapsEveryProfileFieldToDto()
    {
        aboutProfileCatalog.GetProfileAsync(Arg.Any<CancellationToken>()).Returns(Result<AboutProfile>.Success(new AboutProfile(
            "Gabriel Lima",
            "Developer",
            "Lisbon",
            ["First paragraph", "Second paragraph"],
            "/images/me.jpg",
            "Gabriel smiling")));

        var getProfileResult = await new GetAboutProfileUseCase(aboutProfileCatalog, Substitute.For<IProfilePhotoStorage>()).ExecuteAsync(TestContext.Current.CancellationToken);

        var profile = getProfileResult.Value;
        profile.Name.ShouldBe("Gabriel Lima");
        profile.Headline.ShouldBe("Developer");
        profile.Location.ShouldBe("Lisbon");
        profile.BioParagraphs.ShouldBe(["First paragraph", "Second paragraph"]);
        profile.PhotoPath.ShouldBe("/images/me.jpg");
        profile.PhotoAltText.ShouldBe("Gabriel smiling");
    }

    [Fact]
    public async Task ExecuteAsync_WhenCatalogFails_ReturnsSameFailure()
    {
        aboutProfileCatalog.GetProfileAsync(Arg.Any<CancellationToken>())
            .Returns(Result<AboutProfile>.Failure(AboutErrors.AboutDataUnavailable));

        var getProfileResult = await new GetAboutProfileUseCase(aboutProfileCatalog, Substitute.For<IProfilePhotoStorage>()).ExecuteAsync(TestContext.Current.CancellationToken);

        getProfileResult.Error.ShouldBe(AboutErrors.AboutDataUnavailable);
    }
}
