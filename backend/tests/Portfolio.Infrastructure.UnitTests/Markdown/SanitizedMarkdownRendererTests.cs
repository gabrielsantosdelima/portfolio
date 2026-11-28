using Portfolio.Infrastructure.Markdown;

namespace Portfolio.Infrastructure.UnitTests.Markdown;

public sealed class SanitizedMarkdownRendererTests
{
    private readonly SanitizedMarkdownRenderer renderer = new();

    [Fact]
    public void RenderToSanitizedHtml_RendersCommonMarkdown()
    {
        var html = renderer.RenderToSanitizedHtml("# Title\n\nSome **bold** text and `code`.\n\n- one\n- two");

        html.ShouldContain("<h1");
        html.ShouldContain("<strong>bold</strong>");
        html.ShouldContain("<code>code</code>");
        html.ShouldContain("<li>one</li>");
    }

    [Fact]
    public void RenderToSanitizedHtml_StripsScriptElements()
    {
        var html = renderer.RenderToSanitizedHtml("Hello\n\n<script>alert('xss')</script>");

        html.ShouldNotContain("<script", Case.Insensitive);
        html.ShouldNotContain("alert(", Case.Insensitive);
    }

    [Fact]
    public void RenderToSanitizedHtml_StripsEventHandlerAttributes()
    {
        var html = renderer.RenderToSanitizedHtml("<img src=\"https://example.com/a.png\" onerror=\"alert(1)\" onload=\"alert(2)\">");

        html.ShouldNotContain("onerror", Case.Insensitive);
        html.ShouldNotContain("onload", Case.Insensitive);
        html.ShouldContain("<img");
    }

    [Theory]
    [InlineData("[click](javascript:alert(1))")]
    [InlineData("<a href=\"JaVaScRiPt:alert(1)\">click</a>")]
    [InlineData("<a href=\"data:text/html;base64,PHNjcmlwdD5hbGVydCgxKTwvc2NyaXB0Pg==\">click</a>")]
    [InlineData("<a href=\"vbscript:msgbox(1)\">click</a>")]
    public void RenderToSanitizedHtml_StripsUnsafeUrlSchemes(string maliciousMarkdown)
    {
        var html = renderer.RenderToSanitizedHtml(maliciousMarkdown);

        html.ShouldNotContain("javascript:", Case.Insensitive);
        html.ShouldNotContain("data:text", Case.Insensitive);
        html.ShouldNotContain("vbscript:", Case.Insensitive);
    }

    [Theory]
    [InlineData("<iframe src=\"https://evil.example\"></iframe>", "<iframe")]
    [InlineData("<object data=\"https://evil.example\"></object>", "<object")]
    [InlineData("<form action=\"https://evil.example\"><input></form>", "<form")]
    [InlineData("<style>body{display:none}</style>", "<style")]
    [InlineData("<svg onload=\"alert(1)\"></svg>", "onload")]
    public void RenderToSanitizedHtml_StripsDangerousElements(string maliciousMarkdown, string forbiddenFragment)
    {
        var html = renderer.RenderToSanitizedHtml(maliciousMarkdown);

        html.ShouldNotContain(forbiddenFragment, Case.Insensitive);
    }

    [Fact]
    public void RenderToSanitizedHtml_OpensLinksInNewTabWithNoopener()
    {
        var html = renderer.RenderToSanitizedHtml("[site](https://example.com)");

        html.ShouldContain("href=\"https://example.com\"");
        html.ShouldContain("target=\"_blank\"");
        html.ShouldContain("rel=\"noopener noreferrer\"");
    }

    [Fact]
    public void RenderToSanitizedHtml_KeepsMailtoLinks()
    {
        var html = renderer.RenderToSanitizedHtml("[mail](mailto:someone@example.com)");

        html.ShouldContain("mailto:someone@example.com");
    }
}
