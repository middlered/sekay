// Sekai.ScreenScaleInOut
namespace Sekai;

class ScreenScaleInOut
{
    public ScreenScaleInOut()
    {
        CallConstructor<UnityEngine.MonoBehaviour>(/* … */);
        TailCall(Unresolved);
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

    public override void Play(Action callback)
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B7:
        UnresolvedCall();
        if (x0 == 0) goto B4;
        _ = UnityEngine.GameObject.transform;
        DG.Tweening.ShortcutExtensions.DOScale(/* … */);
        UnresolvedCall();
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        TailCall(DG.Tweening.TweenSettingsExtensions.OnComplete<object>);

    B4:
        UnresolvedCall();
    }

    public override void SetVector(Vector3 start, Vector3 target)
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.Transform.set_localScale);

    B3:
        UnresolvedCall();
    }

    public override void Setup(GameObject obj)
    {
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();

    B14:
        UnresolvedCall();
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B7;
        goto B10;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B10;

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnityEngine.Object.Destroy(/* … */);

    B10:
        CallIndirect(x9);
        return;

    B11:
        UnresolvedCall();
    }

}
