// SwitchWarning: the compiler notices a switch that forgets a value.
Priority p = Priority.High;
string colour = p switch
{
    Priority.Low => "grey",
    Priority.Medium => "orange"
};
Console.WriteLine(colour);

enum Priority { Low = 1, Medium = 2, High = 3 }
