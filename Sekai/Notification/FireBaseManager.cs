// Sekai.Notification.FireBaseManager
namespace Sekai.Notification;

class FireBaseManager
{
    public FireBaseManager()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        TailCall(CP.SingletonMonoBehaviour<object>..ctor);
    }

    private void Awake()
    {
        // Generated implementations: 1, 380 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        Firebase.FirebaseApp.CheckAndFixDependenciesAsync(/* … */);
        if (w8 == 0) goto B8;

    B3:
        if (x20 == 0) goto B9;

    B4:
        if (x19 == 0) goto B12;

    B5:
        TailCall(System.Threading.Tasks.Task<__Il2CppFullySharedGenericType>.ContinueWith);

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        Firebase.FirebaseApp.CheckAndFixDependenciesAsync(/* … */);
        if (w8 != 0) goto B3;

    B8:
        UnresolvedCall();
        if (x20 != 0) goto B4;

    B9:
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x19 != 0) goto B5;

    B12:
        UnresolvedCall();
    }

    private IEnumerator DelayInitialize()
    {
        // Generated implementations: 6, 228 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        return Result();
    }

    public UniTask<string> GetTokenAsync()
    {
        // Async MoveNext: 964 bytes, 52 blocks, 22 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 3, 1152 bytes total.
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

    protected override void OnInitialize()
    {
        // Async MoveNext: 308 bytes, 13 blocks, 4 conditional branches.
        // Async call: System.Object..ctor x1
        // Async call: UnityEngine.MonoBehaviour.StartCoroutine x1
        // Generated implementations: 2, 320 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    private void OnMessageReceived(object sender, MessageReceivedEventArgs e)
    {
        return;
    }

    private void OnTokenReceived(object sender, TokenReceivedEventArgs token)
    {
        if (x2 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        UnresolvedCall();
    }

    public void Setup()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.EventHandler<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        Firebase.Messaging.FirebaseMessaging.add_TokenReceived(/* … */);
        UnresolvedCall();
        CallConstructor<System.EventHandler<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Firebase.Messaging.FirebaseMessaging.add_MessageReceived);
    }

    public bool get_IsDependencyStatus()
    {
        // cmp w8, #0
        return Result();
    }

}
