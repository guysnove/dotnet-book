List<string> q = new List<string> { "Ana", "Ben" };
q.Add("Carla");
q.Insert(1, "Dave");
q.Remove("Ana");
q.Add("Ben");
Console.WriteLine($"{q.Count}: {string.Join(", ", q)}");
Console.WriteLine($"q[1] = {q[1]}, IndexOf(\"Ben\") = {q.IndexOf("Ben")}");
