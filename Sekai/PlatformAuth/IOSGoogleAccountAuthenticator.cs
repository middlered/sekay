// Sekai.PlatformAuth.IOSGoogleAccountAuthenticator
namespace Sekai.PlatformAuth;

class IOSGoogleAccountAuthenticator
{
    public IOSGoogleAccountAuthenticator()
    {
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        CallConstructor<System.Object>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        if (x8 != 0) goto B19;
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<Google.GoogleSignInConfiguration>(/* … */);
        if (x20 == 0) goto B11;
        Google.GoogleSignIn.set_Configuration(/* … */);

    B19:
        UnresolvedCall();
        CallConstructor<PlatformAuth.FirebaseAuthenticator>(/* … */);
        TailCall(Unresolved);

    B11:
        UnresolvedCall();
    }

    private GoogleSignInConfiguration CreateGoogleSignInConfiguration()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Google.GoogleSignInConfiguration>(/* … */);
        if (x19 == 0) goto B4;
        return Result();

    B4:
        UnresolvedCall();
    }

    public void Dispose()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.PlatformAuth.FirebaseAuthenticator.Dispose);

    B5:
        UnresolvedCall();
    }

    public UniTask<PlatformAccountAuthResult> SignInAccountAsync()
    {
        // Async MoveNext: 1788 bytes, 82 blocks, 24 conditional branches.
        // Async call: Firebase.Auth.GoogleAuthProvider.GetCredential x1
        // Async call: Sekai.PlatformAuth.FirebaseAuthenticator.GetTokenAsync x1
        // Async call: Sekai.PlatformAuth.FirebaseAuthenticator.SignInFirebaseAsync x1
        // Async call: Sekai.PlatformAuth.FirebaseGetTokenResult.get_IsSucceeded x1
        // Async call: Sekai.PlatformAuth.IOSGoogleAccountAuthenticator.SignInGoogleAccountAsync x1
        // Generated implementations: 2, 1880 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask<GoogleSignInUser> SignInGoogleAccountAsync()
    {
        // Async MoveNext: 1268 bytes, 65 blocks, 19 conditional branches.
        // Async call: CP.LogUtility.LogError x3
        // Async call: Google.GoogleSignIn.SignIn x1
        // Async call: Google.GoogleSignIn.get_DefaultInstance x1
        // Async call: System.String.Concat x2
        // Async call: System.String.Format x1
        // Generated implementations: 2, 1360 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void SignOut()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.PlatformAuth.FirebaseAuthenticator.SignOut);

    B5:
        UnresolvedCall();
    }

    public bool get_IsSignedIn()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

}
