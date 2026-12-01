// Sekai.ScreenSlideInOut
namespace Sekai;

class ScreenSlideInOut
{
    public ScreenSlideInOut()
    {
        CallConstructor<UnityEngine.MonoBehaviour>(/* … */);
        TailCall(Unresolved);
    }

    public void Complete()
    {
        if (x0 == 0) goto B2;
        TailCall(DG.Tweening.TweenExtensions.Complete);

    B2:
        return;
    }

    public override void Destory()
    {
        if (x8 == 0) goto B7;
        // cmp w9, #1
        if (ArmCondition.NE) goto B7;
        DG.Tweening.TweenExtensions.Kill(/* … */);
        TailCall(Unresolved);

    B7:
        return;
    }

    public override UniTask Play(CancellationToken ct)
    {
        // Async MoveNext: 736 bytes, 39 blocks, 13 conditional branches.
        // Async call: DG.Tweening.ShortcutExtensions46.DOAnchorPos x1
        // Async call: DG.Tweening.TweenSettingsExtensions.SetEase<object> x1
        // Async call: Sekai.TweenAwaiter.GetAwaiter x1
        // Async call: Sekai.TweenAwaiterExtention.ToAwaiter x1
        // Async call: UnityEngine.GameObject.get_transform x1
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

    public override void Play(Action callback)
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B9:
        UnresolvedCall();
        if (x0 == 0) goto B6;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B5;
        // cmp x9, x8

    B5:
        DG.Tweening.ShortcutExtensions46.DOAnchorPos(/* … */);
        UnresolvedCall();
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        TailCall(DG.Tweening.TweenSettingsExtensions.OnComplete<object>);

    B6:
        UnresolvedCall();
    }

    public override void SetVector(Vector3 start, Vector3 target)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.RectTransform.set_anchoredPosition);

    B5:
        UnresolvedCall();
    }

    public override void Setup(GameObject obj)
    {
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B15:
        UnresolvedCall();
        if (x0 == 0) goto B10;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;

    B5:
        if (x0 == 0) goto B10;

    B6:
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallIndirect(x9);
        return;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B5;

    B8:
        if (w8 == 0) goto B11;
        UnityEngine.Object.Destroy(/* … */);
        if (x0 != 0) goto B6;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnityEngine.Object.Destroy(/* … */);
        if (x0 != 0) goto B6;
        goto B10;
    }

    // Generated implementations without a unique parent method: 2.
}
