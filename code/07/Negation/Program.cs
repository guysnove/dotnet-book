// Negation: two ways to say "not (A and B)".
bool hasTicket = true;
bool hasId = false;

bool canEnter = hasTicket && hasId;
Console.WriteLine($"canEnter: {canEnter}");
Console.WriteLine($"!(hasTicket && hasId): {!(hasTicket && hasId)}");
Console.WriteLine($"!hasTicket || !hasId:  {!hasTicket || !hasId}");

if (!hasTicket || !hasId)
{
    Console.WriteLine("Sorry, you need both a ticket and an ID.");
}
