using System.ComponentModel.DataAnnotations;

namespace ArchLab.Services;

// Settings from the "Cafe" section of the configuration.
public class CafeOptions
{
    [Required]
    public string Name { get; set; } = "";

    [Range(1, 50)]
    public int MaxQueue { get; set; }

    public string? ApiKey { get; set; }      // a secret: never in appsettings.json
}
