// Sekai.PlatformAuth.PlatformAccountAuthResult
namespace Sekai.PlatformAuth;

class PlatformAccountAuthResult
{
    public PlatformAccountAuthResult(string idToken)
    {
        TailCall(Unresolved);
    }

    public string get_IdToken()
    {
        return Result();
    }

    public bool get_IsSucceeded()
    {
        System.String.IsNullOrEmpty(/* … */);
        return Result();
    }

}
