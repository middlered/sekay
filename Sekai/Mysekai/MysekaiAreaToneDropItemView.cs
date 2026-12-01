// Sekai.Mysekai.MysekaiAreaToneDropItemView
namespace Sekai.Mysekai;

class MysekaiAreaToneDropItemView
{
    public MysekaiAreaToneDropItemView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public override void Init(MysekaiUniqueID uid)
    {
        if ((w8 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B29:
        if ((w8 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();

    B31:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        Mysekai.ObjectCollisionManager.RegisterTarget(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        if (x0 == 0) goto B21;
        Mysekai.PlayerAvatarPresenter.GetViewTransform(/* … */);
        _ = UnityEngine.Component.transform;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B21;
        _ = UnityEngine.Transform.position;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B21;
        _ = UnityEngine.Transform.position;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B21;
        _ = UnityEngine.Transform.position;
        if (x21 == 0) goto B21;
        _ = UnityEngine.Transform.forward;
        if (x20 == 0) goto B21;
        UnityEngine.Transform.set_position(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        if (x0 == 0) goto B21;
        _ = UnityEngine.Component.transform;
        _ = UnityEngine.Component.transform;
        if (x21 == 0) goto B21;
        _ = UnityEngine.Transform.rotation;
        UnityEngine.Quaternion.Internal_ToEulerRad(/* … */);
        UnityEngine.Quaternion.Internal_MakePositive(/* … */);
        UnityEngine.Quaternion.Internal_FromEulerRad(/* … */);
        if (x20 == 0) goto B21;
        UnityEngine.Transform.set_rotation(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        _ = UnityEngine.Component.transform;
        if (x22 == 0) goto B21;
        Mysekai.PlayerAvatarPresenter.GetViewTransform(/* … */);
        if (x0 == 0) goto B21;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B21;
        _ = UnityEngine.Transform.localPosition;
        DG.Tweening.ShortcutExtensions.DOLocalMoveY(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.Append(/* … */);
        _ = UnityEngine.Component.transform;
        DG.Tweening.ShortcutExtensions.DOBlendableLocalMoveBy(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetLoops<object>(/* … */);
        TailCall(DG.Tweening.TweenSettingsExtensions.Append);

    B21:
        UnresolvedCall();
    }

}
