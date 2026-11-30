// Sekai.Mysekai.MySekaiMissionNoticeCell
namespace Sekai.Mysekai;

class MySekaiMissionNoticeCell
{
    public MySekaiMissionNoticeCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Close()
    {
        return;
    }

    private void KillTween()
    {
        if (x0 == 0) goto B2;
        DG.Tweening.TweenExtensions.Kill(/* … */);
        TailCall(Unresolved);

    B2:
        return;
    }

    private void OnFinishAnimation()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B9;
        // cmp w9, w8
        if (ArmCondition.GE) goto B5;
        return;

    B5:
        PaletteUtility.GetColor(/* … */);
        if (x20 == 0) goto B9;
        CallIndirect(x9);
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.SetActive(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        TailCall(Sekai.SoundManager.PlaySEOneShot);

    B9:
        UnresolvedCall();
    }

    public void Open()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.SoundManager.PlaySEOneShot);

    B4:
        UnresolvedCall();
    }

    private void PlayAnimation(float before, float after)
    {
        // Generated implementations: 2, 120 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOGetter<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOSetter<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        DG.Tweening.DOTween.To(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        TailCall(Unresolved);
    }

    private void SetProgressText(int current, int max)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x19 == 0) goto B4;
        CallIndirect(x9);
        return;

    B4:
        UnresolvedCall();
    }

    public void Setup(NoticeViewDataBase viewDataBase)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B7;
        // cmp w11, w9
        if (ArmCondition.HS) goto B11;
        // cmp w11, w9
        if (ArmCondition.LO) goto B12;

    B5:
        // cmp x9, x8
        UnresolvedCall();
        if (x8 != 0) goto B8;
        goto B13;

    B7:
        UnresolvedCall();
        if (x8 == 0) goto B13;

    B8:
        if (w9 == 0) goto B14;
        if (x0 != 0) goto B22;
        goto B23;

    B11:
        // cmp x10, x8
        // cmp w11, w9
        if (ArmCondition.HS) goto B5;

    B12:
        UnresolvedCall();
        if (x8 != 0) goto B8;

    B13:
        return;

    B14:
        if (x0 == 0) goto B24;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B24;
        if (x0 == 0) goto B24;
        CallIndirect(x9);
        if (x8 == 0) goto B24;
        Mysekai.MySekaiMissionNoticeCell.SetProgressText(/* … */);
        if (x8 == 0) goto B24;
        if (x0 == 0) goto B24;
        CallIndirect(x9);
        if (x8 == 0) goto B24;
        if (x0 == 0) goto B23;

    B22:
        DG.Tweening.TweenExtensions.Kill(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B24;

    B23:
        TailCall(Sekai.Mysekai.MySekaiMissionNoticeCell.PlayAnimation);

    B24:
        UnresolvedCall();
    }

    public void Sleep()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public void Wakeup()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

}
