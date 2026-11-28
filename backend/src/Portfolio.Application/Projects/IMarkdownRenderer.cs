namespace Portfolio.Application.Projects;

public interface IMarkdownRenderer
{
    string RenderToSanitizedHtml(string markdown);
}
