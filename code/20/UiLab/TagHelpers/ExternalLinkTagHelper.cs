using Microsoft.AspNetCore.Razor.TagHelpers;

namespace UiLab.TagHelpers;

// Changes an existing element: any <a external> opens in a new tab, safely.
[HtmlTargetElement("a", Attributes = "external")]
public class ExternalLinkTagHelper : TagHelper
{
    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        output.Attributes.RemoveAll("external");
        output.Attributes.SetAttribute("target", "_blank");
        output.Attributes.SetAttribute("rel", "noopener noreferrer");
        output.PostContent.AppendHtml("<span class=\"visually-hidden\"> (opens in a new tab)</span>");
    }
}
