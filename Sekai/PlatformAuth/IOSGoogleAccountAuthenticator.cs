// Sekai.PlatformAuth.IOSGoogleAccountAuthenticator
namespace Sekai.PlatformAuth;

class IOSGoogleAccountAuthenticator
{
    public IOSGoogleAccountAuthenticator()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        CallConstructor<System.Object>(/* … */);
        if (w8 == 0) goto B5;

    B2:
        if (x8 != 0) goto B10;
        goto B6;

    B4:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 != 0) goto B10;

    B6:
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<Google.GoogleSignInConfiguration>(/* … */);
        if (x20 == 0) goto B11;
        UnresolvedCall();
        Google.GoogleSignIn.set_Configuration(/* … */);

    B10:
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
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Google.GoogleSignInConfiguration>(/* … */);
        if (x19 == 0) goto B4;
        UnresolvedCall();
        return Result();

    B4:
        UnresolvedCall();
    }

    public void Dispose()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.PlatformAuth.FirebaseAuthenticator.Dispose);

    B2:
        UnresolvedCall();
    }

    public UniTask<PlatformAccountAuthResult> SignInAccountAsync()
    {
        // Async MoveNext: 1760 bytes, 82 blocks, 24 conditional branches.
        // Async call: Firebase.Auth.GoogleAuthProvider.GetCredential x1
        // Async call: Sekai.PlatformAuth.FirebaseAuthenticator.GetTokenAsync x1
        // Async call: Sekai.PlatformAuth.FirebaseAuthenticator.SignInFirebaseAsync x1
        // Async call: Sekai.PlatformAuth.IOSGoogleAccountAuthenticator.SignInGoogleAccountAsync x1
        // Async call: System.String.IsNullOrEmpty x1
        // Generated implementations: 2, 1852 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask<GoogleSignInUser> SignInGoogleAccountAsync()
    {
        // Async MoveNext: 1284 bytes, 66 blocks, 20 conditional branches.
        // Async call: CP.LogUtility.LogError x3
        // Async call: Google.GoogleSignIn.SignIn x1
        // Async call: Google.GoogleSignIn.get_DefaultInstance x1
        // Async call: System.String.Concat x2
        // Async call: System.String.Format x1
        // Generated implementations: 2, 1376 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void SignOut()
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Firebase.Auth.FirebaseAuth.SignOut);

    B3:
        UnresolvedCall();
    }

    public bool get_IsSignedIn()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

}
