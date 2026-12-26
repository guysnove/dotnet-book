using Microsoft.AspNetCore.Razor.TagHelpers;

namespace UiLab.TagHelpers;

// Wraps whatever is inside it: <card title="…">any HTML</card>
public class CardTagHelper : TagHelper
{
    public string Title { get; set; } = "";

    public override async Task ProcessAsync(TagHelperContext context, TagHelperOutput output)
    {
        var inner = await output.GetChildContentAsync();   // the HTML between <card> and </card>
        output.TagName = "section";
        output.Attributes.SetAttribute("class", "card mb-3");
        output.Content.SetHtmlContent(
            $"<div class=\"card-body\"><h2 class=\"card-title h5\">{System.Net.WebUtility.HtmlEncode(Title)}</h2>{inner.GetContent()}</div>");
    }
}
