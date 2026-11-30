// Sekai.PlatformAuth.CredentialManagerSignInResult
namespace Sekai.PlatformAuth;

class CredentialManagerSignInResult
{
    public CredentialManagerSignInResult(string token)
    {
        TailCall(Unresolved);
    }

    public bool get_IsSucceeded()
    {
        System.String.IsNullOrEmpty(/* … */);
        return Result();
    }

    public string get_Token()
    {
        return Result();
    }

}
