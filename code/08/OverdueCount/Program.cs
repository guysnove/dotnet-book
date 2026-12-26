// OverdueCount: a TaskFlow preview - counting overdue tasks.
DateTime today = new DateTime(2026, 11, 4);
DateTime[] dueDates =
{
    new DateTime(2026, 11, 1),
    new DateTime(2026, 11, 4),
    new DateTime(2026, 11, 10),
    new DateTime(2026, 10, 28),
    new DateTime(2026, 12, 1)
};

int overdue = 0;
int maxDaysLate = 0;
foreach (DateTime due in dueDates)
{
    if (due < today)
    {
        overdue++;
        int daysLate = (today - due).Days;
        if (daysLate > maxDaysLate) { maxDaysLate = daysLate; }
    }
}

Console.WriteLine($"{overdue} of {dueDates.Length} tasks are overdue.");
Console.WriteLine($"The latest one is {maxDaysLate} days late.");
