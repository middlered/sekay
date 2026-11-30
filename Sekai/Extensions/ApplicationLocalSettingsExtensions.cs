// Sekai.Extensions.ApplicationLocalSettingsExtensions
namespace Sekai.Extensions;

class ApplicationLocalSettingsExtensions
{
    public static void SaveToStorage(ApplicationLocalSettings self)
    {
        TailCall(Sekai.ApplicationLocalSettings.SaveToStorage);
    }

}
