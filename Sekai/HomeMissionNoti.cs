// Sekai.HomeMissionNoti
namespace Sekai;

class HomeMissionNoti
{
    public HomeMissionNoti()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void FadeIn()
    {
        if (x0 == 0) goto B4;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x8 == 0) goto B4;
        if (x0 == 0) goto B4;
        CallIndirect(x9);
        if (x0 == 0) goto B4;
        CallIndirect(x9);
        if (x0 == 0) goto B4;
        TailJumpIndirect(x3);

    B4:
        UnresolvedCall();
    }

    public void FadeOut()
    {
        if (x0 == 0) goto B4;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x8 == 0) goto B4;
        if (x0 == 0) goto B4;
        CallIndirect(x9);
        if (x0 == 0) goto B4;
        CallIndirect(x9);
        if (x0 == 0) goto B4;
        TailJumpIndirect(x3);

    B4:
        UnresolvedCall();
    }

    private void OnEnable()
    {
        TailCall(Sekai.HomeMissionNoti.SetDefaultPosition);
    }

    private void OnTweenCallBack(TweenBase t)
    {
        if (x1 == 0) goto B3;
        if (x0 == 0) goto B3;
        // cmp w20, #0
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        // cmp w20, #0
        TailJumpIndirect(x3);

    B3:
        UnresolvedCall();
    }

    private void SetButtonEnabled(bool isEnabled)
    {
        if (x0 == 0) goto B4;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x8 == 0) goto B4;
        if (x0 == 0) goto B4;
        TailJumpIndirect(x3);

    B4:
        UnresolvedCall();
    }

    public void SetCallBack()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B5;
        TweenBase.SetCallback(/* … */);
        if (x0 == 0) goto B5;
        TailJumpIndirect(x2);

    B5:
        UnresolvedCall();
    }

    public void SetDefaultPosition()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        DG.Tweening.ShortcutExtensions.DOKill(/* … */);
        DG.Tweening.ShortcutExtensions.DOKill(/* … */);
        if (x0 == 0) goto B10;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        CallIndirect(x9);
        if (x0 == 0) goto B10;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.transform;
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        UnityEngine.Transform.set_localPosition(/* … */);
        return;

    B10:
        UnresolvedCall();
    }

    public void SetFinalPosition()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B11;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        CallIndirect(x9);
        if (x0 == 0) goto B11;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B11;
        _ = UnityEngine.Component.transform;
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        // cmp x9, x1
        if (ArmCondition.NE) goto B12;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        return;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
    }

    public void SetMission(BeginnerMissionCell.ViewData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x19 == 0) goto B7;
        if (x1 != 0) goto B5;

    B5:
        if (x0 == 0) goto B7;
        TailJumpIndirect(x3);

    B7:
        UnresolvedCall();
    }

    public BeginnerMissionCell.ViewData get_Data()
    {
        return Result();
    }

    public RectTransform get_ThumbnailRoot()
    {
        return Result();
    }

}
