// Sekai.PlatformAuth.IOSAppleAccountAuthenticator
namespace Sekai.PlatformAuth;

class IOSAppleAccountAuthenticator
{
    public IOSAppleAccountAuthenticator()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<PlatformAuth.FirebaseAuthenticator>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<AppleAuth.Native.PayloadDeserializer>(/* … */);
        UnresolvedCall();
        CallConstructor<AppleAuth.AppleAuthManager>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        UnresolvedCall();
        return Result();
    }

    private Credential CreateCredential(IOSAppleAccountAuthenticator.AppleSignInResult appleSignInResult, string rawNonce)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B12;
        // cmp w8, #1
        if (ArmCondition.NE) goto B12;
        if (x8 == 0) goto B12;
        _ = System.Text.Encoding.UTF8;
        if (x22 == 0) goto B24;
        if (x9 == 0) goto B10;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B13;
        if (ArmCondition.NE) goto B8;

    B10:
        UnresolvedCall();
        CallIndirect(x8);
        if (x21 != 0) goto B14;
        goto B24;

    B12:
        return Result();

    B13:
        CallIndirect(x8);
        if (x21 == 0) goto B24;

    B14:
        CallIndirect(x9);
        _ = System.Text.Encoding.UTF8;
        if (x20 == 0) goto B24;
        if (x9 == 0) goto B19;

    B17:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B23;
        if (ArmCondition.NE) goto B17;

    B19:
        UnresolvedCall();
        CallIndirect(x8);
        if (x22 == 0) goto B24;

    B20:
        CallIndirect(x9);
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        TailCall(Firebase.Auth.OAuthProvider.GetCredential);

    B23:
        CallIndirect(x8);
        if (x22 != 0) goto B20;

    B24:
        UnresolvedCall();
    }

    public void Dispose()
    {
        if (x0 == 0) goto B3;
        System.Threading.CancellationTokenSource.Cancel(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.PlatformAuth.FirebaseAuthenticator.Dispose);

    B3:
        UnresolvedCall();
    }

    private static string GenerateRandomString(int length)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w19, #0
        if (ArmCondition.LE) goto B23;
        UnresolvedCall();
        CallConstructor<System.Security.Cryptography.RNGCryptoServiceProvider>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B24;
        if (x0 == 0) goto B25;
        goto B7;

    B6:
        // cmp w19, #0
        if (ArmCondition.LE) goto B19;

    B7:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B20;

    B9:
        CallIndirect(x9);
        if (w8 == 0) goto B21;
        UnresolvedCall();
        if (ArmCondition.NE) goto B9;
        // cmp w8, #1
        if (ArmCondition.LT) goto B6;
        goto B15;

    B13:
        System.Char.ToString(/* … */);
        System.String.Concat(/* … */);

    B14:
        // cmp w25, w8
        // ccmp w19, #0, #4, lt
        if (ArmCondition.EQ) goto B6;

    B15:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B22;
        // cmp w1, w8
        if (ArmCondition.GE) goto B14;
        _ = System.String.Chars;
        if (w8 != 0) goto B13;
        UnresolvedCall();
        goto B13;

    B19:
        return Result();

    B20:
        CallIndirect(x9);
        if (w8 != 0) goto B22;

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Exception>(/* … */);
        UnresolvedCall();
        UnresolvedCall();

    B24:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B25:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        CallIndirect(x9);
        UnresolvedCall();
    }

    private static string GenerateSHA256NonceFromRawNonce(string rawNonce)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Security.Cryptography.SHA256Managed>(/* … */);
        _ = System.Text.Encoding.UTF8;
        if (x0 == 0) goto B9;
        CallIndirect(x9);
        if (x20 == 0) goto B9;
        System.Security.Cryptography.HashAlgorithm.ComputeHash(/* … */);
        if (x0 == 0) goto B9;
        // cmp w8, #1
        if (ArmCondition.LT) goto B8;

    B7:
        System.Byte.ToString(/* … */);
        System.String.Concat(/* … */);
        // cmp x21, x8
        if (ArmCondition.LT) goto B7;

    B8:
        return Result();

    B9:
        UnresolvedCall();
    }

    public UniTask<PlatformAccountAuthResult> SignInAccountAsync()
    {
        // Async MoveNext: 1912 bytes, 85 blocks, 24 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: Sekai.PlatformAuth.FirebaseAuthenticator.GetTokenAsync x1
        // Async call: Sekai.PlatformAuth.FirebaseAuthenticator.SignInFirebaseAsync x1
        // Async call: Sekai.PlatformAuth.FirebaseGetTokenResult.get_IsSucceeded x1
        // Async call: Sekai.PlatformAuth.IOSAppleAccountAuthenticator.CreateCredential x1
        // Async call: Sekai.PlatformAuth.IOSAppleAccountAuthenticator.GenerateRandomString x1
        // Async call: Sekai.PlatformAuth.IOSAppleAccountAuthenticator.SignInAppleAsync x1
        // Async call: Sekai.PlatformAuth.IOSAppleAccountAuthenticator.UpdateAppleAuthManager x1
        // Generated implementations: 2, 2004 bytes total.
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
        return Result();
    }

    private UniTask<IOSAppleAccountAuthenticator.AppleSignInResult> SignInAppleAsync(string rawNonce)
    {
        // Async MoveNext: 1468 bytes, 64 blocks, 22 conditional branches.
        // Async call: AppleAuth.AppleAuthLoginArgs..ctor x1
        // Async call: AppleAuth.AppleAuthManager.LoginWithAppleId x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.PlatformAuth.IOSAppleAccountAuthenticator.GenerateSHA256NonceFromRawNonce x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x2
        // Generated implementations: 5, 1928 bytes total.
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
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Firebase.Auth.FirebaseAuth.SignOut);

    B3:
        UnresolvedCall();
    }

    private UniTask UpdateAppleAuthManager()
    {
        // Async MoveNext: 996 bytes, 64 blocks, 27 conditional branches.
        // Async call: AppleAuth.AppleAuthManager.Update x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Generated implementations: 2, 1008 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public bool get_IsSignedIn()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

}
