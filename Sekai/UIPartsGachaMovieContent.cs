// Sekai.UIPartsGachaMovieContent
namespace Sekai;

class UIPartsGachaMovieContent
{
    public UIPartsGachaMovieContent()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Destroy()
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B9;

    B3:
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.gameObject;
        if (w9 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnityEngine.Object.Destroy(/* … */);
        TailCall(Unresolved);

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    public void FadeMovie(float target, float duration, float delay, Action onFinished)
    {
        // Generated implementations: 3, 104 bytes total.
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
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B6:
        if (x0 == 0) goto B11;
        CallIndirect(x9);
        if (x0 == 0) goto B11;
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOGetter<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOSetter<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        DG.Tweening.DOTween.To(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetDelay<object>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        TailCall(Unresolved);

    B11:
        UnresolvedCall();
    }

    public void ForceFinish()
    {
        if (x0 == 0) goto B8;
        _ = UIMovieTextureBase.TotalTime;
        if (x8 == 0) goto B3;
        CallIndirect(x9);

    B3:
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;
        TailCall(Sekai.UIPartsGachaMovieContent.FadeMovie);

    B5:
        if (x1 == 0) goto B7;
        TailJumpIndirect(x2);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void Initialize()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B7;

    B3:
        if (x0 != 0) goto B8;
        goto B24;

    B5:
        UnresolvedCall();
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
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B24;

    B8:
        CallIndirect(x9);
        if (w8 == 0) goto B12;
        if (w8 == 0) goto B17;

    B10:
        if (x21 != 0) goto B18;
        goto B24;

    B12:
        if (x8 == 0) goto B24;
        // cmp w12, w11
        if (ArmCondition.LO) goto B24;
        // cmp x10, x9
        if (ArmCondition.NE) goto B24;
        if (x0 == 0) goto B24;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (w8 != 0) goto B10;

    B17:
        UnresolvedCall();
        if (x21 == 0) goto B24;

    B18:
        CallIndirect(x9);
        if (x8 == 0) goto B24;
        // cmp w8, #1
        if (ArmCondition.HI) goto B23;
        if ((w8 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();

    B25:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B23:
        return;

    B24:
        UnresolvedCall();
    }

    public UniTask Load()
    {
        // Async MoveNext: 756 bytes, 38 blocks, 14 conditional branches.
        // Generated implementations: 2, 768 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void OnEnable()
    {
        return;
    }

    private void OnFinish()
    {
        if (x8 == 0) goto B2;
        CallIndirect(x9);

    B2:
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;
        TailCall(Sekai.UIPartsGachaMovieContent.FadeMovie);

    B4:
        if (x1 == 0) goto B6;
        TailJumpIndirect(x2);

    B6:
        return;
    }

    public UniTask Play()
    {
        // Async MoveNext: 4000 bytes, 263 blocks, 110 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x2
        // Async call: Sekai.UIMovieTextureBase.IsMoviePreloaded x1
        // Async call: Sekai.UIPartsGachaMovieContent.FadeMovie x1
        // Async call: System.Action..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: UnityEngine.UI.RawImage.set_texture x1
        // Generated implementations: 4, 4084 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask Stop()
    {
        // Async MoveNext: 1616 bytes, 107 blocks, 45 conditional branches.
        // Async call: UnityEngine.Object.op_Equality x1
        // Generated implementations: 2, 1628 bytes total.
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
        if (x0 == 0) goto B21;
        // cmp w8, #3
        if (ArmCondition.NE) goto B3;
        // fcmp s0, #0.0
        if (ArmCondition.LE) goto B3;
        _ = UIMovieTextureBase.CurrentTime;
        if (x0 == 0) goto B21;
        _ = UIMovieTextureBase.TotalTime;
        // fcmp s8, s0
        if (ArmCondition.LT) goto B19;
        if (x0 == 0) goto B21;
        _ = UIMovieTextureBase.TotalTime;
        // fcmp s8, s0
        if (ArmCondition.PL) goto B19;
        if (x8 == 0) goto B15;
        CallIndirect(x9);

    B15:
        // cmp w8, #1
        if (ArmCondition.NE) goto B17;
        UIPartsGachaMovieContent.FadeMovie(/* … */);
        goto B19;

    B17:
        if (x1 == 0) goto B19;
        CallIndirect(x8);

    B19:
        if (x0 == 0) goto B21;
        _ = UIMovieTextureBase.CurrentTime;
        return;

    B21:
        UnresolvedCall();
    }

    public bool get_IsLoop()
    {
        return Result();
    }

    public string get_MovieAssetBundleName()
    {
        return Result();
    }

    public UIPartsGachaMovieContent.LoadTiming get_MovieLoadTiming()
    {
        return Result();
    }

    public UIPartsGachaMovieContent.PlayTiming get_MoviePlayTiming()
    {
        return Result();
    }

    public UIMovieTextureBase get_MovieTexture()
    {
        return Result();
    }

    public UIPartsGachaMovieContent.UnloadTiming get_MovieUnloadTiming()
    {
        return Result();
    }

    public Action get_OnFinishStart()
    {
        return Result();
    }

    public Action get_OnPlayFinished()
    {
        return Result();
    }

    public Action get_OnPlayStart()
    {
        return Result();
    }

    public CustomRawImage get_ViewTexture()
    {
        return Result();
    }

    public void set_IsLoop(bool value)
    {
        return;
    }

    public void set_MovieAssetBundleName(string value)
    {
        TailCall(Unresolved);
    }

    public void set_OnFinishStart(Action value)
    {
        TailCall(Unresolved);
    }

    public void set_OnPlayFinished(Action value)
    {
        TailCall(Unresolved);
    }

    public void set_OnPlayStart(Action value)
    {
        TailCall(Unresolved);
    }

}
