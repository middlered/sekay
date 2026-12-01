// Sekai.Mysekai.MysekaiTransitioner
namespace Sekai.Mysekai;

class MysekaiTransitioner
{
    public MysekaiTransitioner()
    {
        TailCall(Sekai.SubScreenStudio..ctor);
    }

    protected override void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();

    B5:
        SubScreenStudio.Awake(/* … */);
        UnresolvedCall();
        _ = UnityEngine.Component.gameObject;
        if (w9 == 0) goto B7;
        TailCall(UnityEngine.Object.DontDestroyOnLoad);

    B7:
        UnresolvedCall();
        TailCall(UnityEngine.Object.DontDestroyOnLoad);
    }

    public void DestroyInstance()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;
        goto B13;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;

    B15:
        UnresolvedCall();
        if (x0 == 0) goto B16;
        System.Threading.CancellationTokenSource.Cancel(/* … */);

    B16:
        _ = UnityEngine.Component.gameObject;
        if (w9 == 0) goto B20;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B13;

    B18:
        _ = UnityEngine.Component.gameObject;
        if (w9 == 0) goto B21;
        TailCall(UnityEngine.Object.Destroy);

    B20:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B18;

    B13:
        return;

    B21:
        UnresolvedCall();
        TailCall(UnityEngine.Object.Destroy);
    }

    private UniTask DestroyMySelf(float delay)
    {
        // Async MoveNext: 1676 bytes, 106 blocks, 42 conditional branches.
        // Async call: CP.GameObjectUtility.IsNull<object> x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: System.Threading.CancellationTokenSource..ctor x1
        // Async call: System.Threading.CancellationTokenSource.Dispose x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Async call: System.TimeSpan.FromSeconds x1
        // Async call: UnityEngine.Component.get_gameObject x2
        // Async call: UnityEngine.Object.Destroy x1
        // Generated implementations: 2, 1688 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void Finish(Action onFinish, float delay = 1)
    {
        // Generated implementations: 1, 76 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        DG.Tweening.ShortcutExtensions.DOKill(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x19 == 0) goto B7;
        TailCall(Sekai.ColorFader.Play);

    B7:
        UnresolvedCall();
    }

    public ColorFader Play(Action onFinish, string seName = "SE_AREA_TRANSITION_SEKAI", float delay = 15)
    {
        // Generated implementations: 1, 28 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B13;
        UnresolvedCall();
        if (x0 == 0) goto B13;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B13;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x22 == 0) goto B13;
        ColorFader.Set(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        SoundManager.PlaySEOneShot(/* … */);
        DG.Tweening.ShortcutExtensions.DOKill(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B13;
        ColorFader.Play(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return Result();

    B13:
        UnresolvedCall();
    }

    public static void SafeFinish(Action onFinish, float delay = 1)
    {
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        if ((w8 & (1UL << 0)) == 0) goto B15;
        if (w8 == 0) goto B7;

    B5:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;

    B6:
        return;

    B15:
        UnresolvedCall();
        if (w8 != 0) goto B5;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;

    B16:
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x0 == 0) goto B12;
        TailCall(Sekai.Mysekai.MysekaiTransitioner.Finish);

    B12:
        UnresolvedCall();
    }

    public static bool get_Exists()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        return Result();
    }

    public static MysekaiTransitioner get_Instance()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

}
