// Sekai.ScenarioBackgroundMovie
namespace Sekai;

class ScenarioBackgroundMovie
{
    public ScenarioBackgroundMovie()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private UniTask Destroy()
    {
        // Async MoveNext: 1156 bytes, 68 blocks, 28 conditional branches.
        // Async call: UnityEngine.Object.op_Inequality x1
        // Generated implementations: 2, 1168 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void Initialize(ColorFader frontCoverFader)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B7;

    B3:
        if (x0 != 0) goto B8;
        goto B20;

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B3;

    B7:
        // cmp w11, #1
        UnityEngine.Resources.Load<object>(/* … */);
        _ = UnityEngine.Component.transform;
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B20;

    B8:
        CallIndirect(x9);
        if (w8 != 0) goto B14;
        if (x8 == 0) goto B20;
        // cmp w12, w11
        if (ArmCondition.LO) goto B20;
        // cmp x10, x9
        if (ArmCondition.NE) goto B20;
        if (x0 == 0) goto B20;
        UnityEngine.Behaviour.set_enabled(/* … */);

    B14:
        if (x8 == 0) goto B20;
        // cmp w8, #1
        if (ArmCondition.HI) goto B19;
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);

    B19:
        UnresolvedCall();
        return;

    B20:
        UnresolvedCall();
    }

    private UniTask Load()
    {
        // Async MoveNext: 964 bytes, 60 blocks, 25 conditional branches.
        // Generated implementations: 2, 976 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void OnDestroy()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;
    }

    public UniTask Play()
    {
        // Async MoveNext: 3268 bytes, 218 blocks, 91 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x2
        // Async call: Sekai.ColorFader.Play x1
        // Async call: Sekai.UIMovieTextureBase.IsMoviePreloaded x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: UnityEngine.UI.RawImage.set_texture x1
        // Generated implementations: 4, 3352 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask Stop()
    {
        // Async MoveNext: 1604 bytes, 106 blocks, 44 conditional branches.
        // Async call: UnityEngine.Object.op_Equality x1
        // Generated implementations: 2, 1616 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void Update()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B14;
        // cmp w8, #3
        if (ArmCondition.NE) goto B3;
        _ = UIMovieTextureBase.CurrentTime;
        if (x0 == 0) goto B14;
        _ = UIMovieTextureBase.TotalTime;
        // fcmp s8, s0
        if (ArmCondition.LT) goto B3;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B14:
        UnresolvedCall();
    }

}
