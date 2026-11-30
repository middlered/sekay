// Sekai.PlatformAuth.FirebaseGetTokenResult
namespace Sekai.PlatformAuth;

class FirebaseGetTokenResult
{
    public FirebaseGetTokenResult(string idToken, bool isCanceled, string errorMessage)
    {
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public string get_ErrorMessage()
    {
        return Result();
    }

    public string get_IdToken()
    {
        return Result();
    }

    public bool get_IsCanceled()
    {
        return Result();
    }

    public bool get_IsSucceeded()
    {
        System.String.IsNullOrEmpty(/* … */);
        return Result();
    }

}
