// TaskStatus: the kind of decision TaskFlow makes for every task.
DateTime today = new DateTime(2026, 11, 4);
DateTime? due = new DateTime(2026, 11, 2);
bool isDone = false;

string status;
if (isDone)
{
    status = "Done";
}
else if (due is null)
{
    status = "No deadline";
}
else if (due < today)
{
    status = $"OVERDUE by {(today - due.Value).Days} day(s)";
}
else if (due == today)
{
    status = "Due today";
}
else
{
    status = $"Due in {(due.Value - today).Days} day(s)";
}

Console.WriteLine(status);
