using System.Diagnostics;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Identity;

// Usage: dotnet run -- <experiment>
string experiment = args.Length > 0 ? args[0] : "plain";
var hasher = new PasswordHasher<object>();     // the user object isn't used by the default hasher
object user = new();

switch (experiment)
{
    case "plain":
        // What a leaked table looks like if passwords are stored as they are typed.
        Console.WriteLine("Email            | Password");
        Console.WriteLine("ana@example.com  | sunflower2026");
        Console.WriteLine("ben@example.com  | password123");
        Console.WriteLine("cleo@example.com | password123");
        break;

    case "sha256":
        // A plain, fast hash: the same password always gives the same result.
        foreach (var pw in new[] { "password123", "password123", "password124" })
        {
            Console.WriteLine($"{pw,-12} -> {Sha256(pw)}");
        }
        break;

    case "hash-twice":
        // ASP.NET Core's PasswordHasher: a new random salt every time.
        Console.WriteLine(hasher.HashPassword(user, "password123"));
        Console.WriteLine(hasher.HashPassword(user, "password123"));
        break;

    case "verify":
        string stored = hasher.HashPassword(user, "sunflower2026");
        Console.WriteLine($"right password: {hasher.VerifyHashedPassword(user, stored, "sunflower2026")}");
        Console.WriteLine($"wrong password: {hasher.VerifyHashedPassword(user, stored, "Sunflower2026")}");
        break;

    case "inside":
        // The stored text is Base64. Decoded, it holds the method, the settings, the salt and the result.
        byte[] bytes = Convert.FromBase64String(hasher.HashPassword(user, "sunflower2026"));
        Console.WriteLine($"total bytes:     {bytes.Length}");
        Console.WriteLine($"format marker:   {bytes[0]}   (1 = version 3 format)");
        Console.WriteLine($"PRF:             {ReadUInt(bytes, 1)}   (0 = SHA1, 1 = SHA256, 2 = SHA512)");
        Console.WriteLine($"iterations:      {ReadUInt(bytes, 5):N0}");
        uint saltLength = ReadUInt(bytes, 9);
        Console.WriteLine($"salt length:     {saltLength} bytes");
        Console.WriteLine($"salt:            {Convert.ToHexString(bytes, 13, (int)saltLength)}");
        Console.WriteLine($"derived key:     {bytes.Length - 13 - saltLength} bytes");
        break;

    case "speed":
        // How long does one check take? An attacker pays this for every guess.
        var sw = Stopwatch.StartNew();
        for (int i = 0; i < 1_000_000; i++) Sha256("guess" + i);
        sw.Stop();
        Console.WriteLine($"SHA-256:        1,000,000 guesses in {sw.ElapsedMilliseconds:N0} ms");
        string target = hasher.HashPassword(user, "sunflower2026");
        sw.Restart();
        for (int i = 0; i < 20; i++) hasher.VerifyHashedPassword(user, target, "guess" + i);
        sw.Stop();
        Console.WriteLine($"PasswordHasher: 20 guesses in {sw.ElapsedMilliseconds:N0} ms "
                          + $"(about {sw.ElapsedMilliseconds / 20.0:N1} ms each)");
        break;

    case "lookup":
        // Why identical hashes are dangerous: a table of common passwords, hashed once, cracks them all.
        string[] common = { "123456", "password", "password123", "qwerty", "letmein" };
        var table = common.ToDictionary(Sha256, pw => pw);
        string[] leaked = { Sha256("password123"), Sha256("sunflower2026"), Sha256("letmein") };
        foreach (var h in leaked)
        {
            Console.WriteLine($"{h[..16]}… -> {(table.TryGetValue(h, out var found) ? found : "(not in the table)")}");
        }
        break;
}

static string Sha256(string text) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(text)));

// The numbers inside the hash are stored "big-endian": most significant byte first.
static uint ReadUInt(byte[] b, int at) =>
    (uint)(b[at] << 24 | b[at + 1] << 16 | b[at + 2] << 8 | b[at + 3]);
