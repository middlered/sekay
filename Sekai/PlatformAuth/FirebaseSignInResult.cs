// Sekai.PlatformAuth.FirebaseSignInResult
namespace Sekai.PlatformAuth;

class FirebaseSignInResult
{
    public FirebaseSignInResult(bool isSucceeded, bool isCanceled, string errorMessage)
    {
        TailCall(Unresolved);
    }

    public string get_ErrorMessage()
    {
        return Result();
    }

    public bool get_IsCanceled()
    {
        return Result();
    }

    public bool get_IsSucceeded()
    {
        return Result();
    }

}
