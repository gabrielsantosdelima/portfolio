using AngleSharp.Html.Dom;
using Ganss.Xss;
using Markdig;
using Portfolio.Application.Projects;

namespace Portfolio.Infrastructure.Markdown;

public sealed class SanitizedMarkdownRenderer : IMarkdownRenderer
{
    private const string ExternalLinkTarget = "_blank";
    private const string ExternalLinkRelationship = "noopener noreferrer";

    private static readonly string[] InteractiveFormTags = ["form", "button", "select", "option", "optgroup", "textarea", "fieldset", "legend"];

    private readonly MarkdownPipeline markdownPipeline = new MarkdownPipelineBuilder()
        .UseAdvancedExtensions()
        .Build();

    public string RenderToSanitizedHtml(string markdown)
    {
        var unsafeHtml = Markdig.Markdown.ToHtml(markdown, markdownPipeline);

        return CreateSanitizer().Sanitize(unsafeHtml);
    }

    private static HtmlSanitizer CreateSanitizer()
    {
        var sanitizer = new HtmlSanitizer();
        sanitizer.AllowedSchemes.Add("mailto");
        foreach (var interactiveFormTag in InteractiveFormTags)
        {
            sanitizer.AllowedTags.Remove(interactiveFormTag);
        }

        sanitizer.PostProcessNode += (_, postProcessNodeEventArgs) =>
        {
            if (postProcessNodeEventArgs.Node is IHtmlAnchorElement anchorElement && anchorElement.HasAttribute("href"))
            {
                anchorElement.SetAttribute("target", ExternalLinkTarget);
                anchorElement.SetAttribute("rel", ExternalLinkRelationship);
            }
        };

        return sanitizer;
    }
}
