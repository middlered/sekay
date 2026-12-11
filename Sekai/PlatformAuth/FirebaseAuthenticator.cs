// Sekai.PlatformAuth.FirebaseAuthenticator
namespace Sekai.PlatformAuth;

class FirebaseAuthenticator
{
    public FirebaseAuthenticator()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = Firebase.Auth.FirebaseAuth.DefaultInstance;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.EventHandler>(/* … */);
        if (x21 == 0) goto B7;
        Firebase.Auth.FirebaseAuth.add_StateChanged(/* … */);
        if (x0 == 0) goto B7;
        _ = Firebase.Auth.FirebaseAuth.CurrentUser;
        UnresolvedCall();
        return Result();

    B7:
        UnresolvedCall();
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x0 == 0) goto B5;
        Firebase.Auth.FirebaseAuth.Dispose(/* … */);
        UnresolvedCall();
        CallConstructor<System.EventHandler>(/* … */);
        if (x20 == 0) goto B5;
        TailCall(Firebase.Auth.FirebaseAuth.remove_StateChanged);

    B5:
        UnresolvedCall();
    }

    public UniTask<FirebaseGetTokenResult> GetTokenAsync()
    {
        // Async MoveNext: 1312 bytes, 60 blocks, 17 conditional branches.
        // Async call: CP.LogUtility.LogError x2
        // Async call: Firebase.Auth.FirebaseAuth.get_CurrentUser x1
        // Async call: Firebase.Auth.FirebaseUser.TokenAsync x1
        // Async call: Sekai.PlatformAuth.FirebaseGetTokenResult..ctor x3
        // Async call: System.String.Concat x2
        // Generated implementations: 2, 1404 bytes total.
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

    private void OnChangedAuthState(object sender, EventArgs eventArgs)
    {
        if (x0 == 0) goto B13;
        _ = Firebase.Auth.FirebaseAuth.CurrentUser;
        // cmp x0, x21
        if (ArmCondition.EQ) goto B11;
        if (x0 == 0) goto B13;
        _ = Firebase.Auth.FirebaseAuth.CurrentUser;
        // cmp x21, x0
        if (ArmCondition.EQ) goto B9;
        if (x0 == 0) goto B13;
        _ = Firebase.Auth.FirebaseAuth.CurrentUser;
        if (x0 == 0) goto B9;
        if (x0 == 0) goto B13;

    B7:
        _ = Firebase.Auth.FirebaseAuth.CurrentUser;
        UnresolvedCall();
        if (w21 == 0) goto B11;
        goto B10;

    B9:
        if (x9 == 0) goto B12;

    B10:

    B11:
        return;

    B12:
        if (x0 != 0) goto B7;

    B13:
        UnresolvedCall();
    }

    public UniTask<FirebaseSignInResult> SignInFirebaseAsync(Credential credential)
    {
        // Async MoveNext: 1204 bytes, 57 blocks, 16 conditional branches.
        // Async call: CP.LogUtility.LogError x2
        // Async call: Firebase.Auth.FirebaseAuth.SignInAndRetrieveDataWithCredentialAsync x1
        // Async call: System.String.Concat x2
        // Generated implementations: 2, 1296 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void SignOut()
    {
        if (x0 == 0) goto B5;
        TailCall(Firebase.Auth.FirebaseAuth.SignOut);

    B5:
        UnresolvedCall();
    }

    public bool get_IsSignedIn()
    {
        return Result();
    }

    private void set_IsSignedIn(bool value)
    {
        return;
    }

}
