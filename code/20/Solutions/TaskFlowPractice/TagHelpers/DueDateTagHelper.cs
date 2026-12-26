using Microsoft.AspNetCore.Razor.TagHelpers;

namespace TaskFlow.TagHelpers;

// Practice B: <due-date value="@task.Due" />  writes "Thu 5 Nov", "today", "tomorrow" or "—".
public class DueDateTagHelper : TagHelper
{
    public DateOnly? Value { get; set; }

    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        output.TagName = "time";
        output.TagMode = TagMode.StartTagAndEndTag;
        if (Value is not DateOnly due)
        {
            output.TagName = "span";
            output.Content.SetContent("—");
            return;
        }
        var today = DateOnly.FromDateTime(DateTime.Today);
        string text = due == today ? "today"
                    : due == today.AddDays(1) ? "tomorrow"
                    : due.ToString("ddd d MMM");
        output.Attributes.SetAttribute("datetime", due.ToString("yyyy-MM-dd"));
        output.Content.SetContent(text);
    }
}
