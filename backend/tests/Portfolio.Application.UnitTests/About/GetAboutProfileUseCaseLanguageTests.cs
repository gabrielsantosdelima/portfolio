using Portfolio.Application.About;
using Portfolio.Application.Common;
using Portfolio.Domain.About;

namespace Portfolio.Application.UnitTests.About;

public sealed class GetAboutProfileUseCaseLanguageTests
{
    [Fact]
    public async Task ExecuteAsync_ForwardsTheRequestedLanguageToTheCatalog()
    {
        var aboutProfileCatalog = Substitute.For<IAboutProfileCatalog>();
        aboutProfileCatalog.GetProfileAsync(Arg.Any<CancellationToken>(), ContentLanguage.Portuguese)
            .Returns(Result<AboutProfile>.Success(new AboutProfile("Gabriel Lima", "Desenvolvedor", null, ["Olá"], "/images/me.jpg", "Foto")));

        var getProfileResult = await new GetAboutProfileUseCase(aboutProfileCatalog, Substitute.For<IProfilePhotoStorage>())
            .ExecuteAsync(TestContext.Current.CancellationToken, ContentLanguage.Portuguese);

        getProfileResult.Value.Headline.ShouldBe("Desenvolvedor");
    }
}
