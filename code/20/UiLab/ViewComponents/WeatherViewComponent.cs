using Microsoft.AspNetCore.Mvc;

namespace UiLab.ViewComponents;

// A component with a parameter, also returned on its own by LabController.Weather.
public class WeatherViewComponent : ViewComponent
{
    public IViewComponentResult Invoke(string town)
    {
        // Made-up data for the lab: a real app would ask a weather service.
        string[] skies = ["sunny", "cloudy", "rainy"];
        string sky = skies[town.Length % skies.Length];
        return View((Town: town, Sky: sky));
    }
}

// A mistake on purpose: this component's view doesn't exist.
public class ForgottenViewComponent : ViewComponent
{
    public IViewComponentResult Invoke() => View();
}
