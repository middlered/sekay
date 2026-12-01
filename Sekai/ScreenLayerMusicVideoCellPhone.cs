// Sekai.ScreenLayerMusicVideoCellPhone
namespace Sekai;

class ScreenLayerMusicVideoCellPhone
{
    public ScreenLayerMusicVideoCellPhone()
    {
        TailCall(Sekai.ScreenLayerLiveCellPhoneBase..ctor);
    }

    private void ContentsFadeIn()
    {
        // Generated implementations: 1, 28 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(DG.Tweening.DOVirtual.Float);

    B4:
        UnresolvedCall();
    }

    private void DisableDecideButtonIfNoWatchableMv(int musicId, int currentVocalId)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        MusicUtility.HasAnyWatchableMv(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        MusicUtility.HasAnyWatchableMv(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B8;
        TailCall(Sekai.MainButtonContent.ChangeEnableDecideButton);

    B8:
        UnresolvedCall();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        TailCall(Sekai.ScreenLayer.ScreenBootDone);
    }

    protected override void OnExitScene()
    {
        return;
    }

    protected override void OnExitStart()
    {
        return;
    }

    protected override void OnExited()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.SoloLiveTransitionEffectContent.Dispose);

    B5:
        UnresolvedCall();
    }

    protected override void OnFinishStartAnimation()
    {
        return;
    }

    protected override void OnInitComponent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B21;
        SoloLiveTransitionEffectContent.Setup(/* … */);
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B21;
        _ = UnityEngine.Transform.position;
        if (x21 == 0) goto B21;
        UnityEngine.Transform.set_position(/* … */);
        if (x8 == 0) goto B21;
        if (x0 == 0) goto B21;
        _ = UnityEngine.Transform.rotation;
        if (x21 == 0) goto B21;
        UnityEngine.Transform.set_rotation(/* … */);
        if (x0 == 0) goto B21;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B21;
        if (x0 == 0) goto B21;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B21;
        _ = UnityEngine.RectTransform.rect;
        if (x21 == 0) goto B21;
        _ = UnityEngine.RectTransform.rect;
        if (x21 == 0) goto B21;
        _ = UnityEngine.Transform.localScale;
        UnityEngine.Transform.set_localScale(/* … */);
        if (x0 == 0) goto B21;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B21;
        _ = UnityEngine.Transform.localPosition;
        if (x0 == 0) goto B21;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B21;
        UnityEngine.Transform.set_localPosition(/* … */);
        ScreenLayerMusicVideoCellPhone.ContentsFadeIn(/* … */);

    B20:
        CallIndirect(x9);
        UnresolvedCall();
        return;

    B21:
        UnresolvedCall();
    }

    protected override void OnScreenStart()
    {
        return;
    }

    public override void OnWillExit()
    {
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);
    }

    public void PlayButtonEffect()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.SoloLiveTransitionEffectContent.PlayButtonEffect);

    B5:
        UnresolvedCall();
    }

    public void PlayTapEffect()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B7;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B7;
        SoloLiveTransitionEffectContent.PlayTapEffect(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        TailCall(Sekai.SoundManager.PlaySE);

    B7:
        UnresolvedCall();
    }

    public UniTask PlayTransitionEffect(CancellationToken ct)
    {
        // Async MoveNext: 1016 bytes, 66 blocks, 27 conditional branches.
        // Async call: Sekai.SoloLiveTransitionEffectContent.PlayStartEffect x1
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.GameObject.SetActive x1
        // Generated implementations: 2, 1028 bytes total.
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

    public void SetBootData(ScreenLayerMusicVideoCellPhone.BootArg bootData)
    {
        TailCall(Unresolved);
    }

    public void SetMusicData(ScreenLayerMusicVideoCellPhone.MusicSelectData musicSelectData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x20 == 0) goto B10;
        if (x0 == 0) goto B10;
        JacketContent.SetMusicData(/* … */);
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        MusicInfoContent.SetMusicData(/* … */);
        ScreenLayerMusicVideoCellPhone.MusicSelectData.EnabledChangeVocal(/* … */);
        UnresolvedCall();
        CallConstructor<CommonButtonContent.EnableButtonInfo>(/* … */);
        if (x0 == 0) goto B10;
        CommonButtonContent.Setup(/* … */);
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        MainButtonContent.SetMusicData(/* … */);
        if (x0 == 0) goto B10;
        _ = MasterMusicAllModel.Id;
        if ((w8 & (1UL << 0)) == 0) goto B18;
        if (w8 == 0) goto B19;

    B16:
        MusicUtility.HasAnyWatchableMv(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B20;

    B17:
        return;

    B18:
        UnresolvedCall();
        if (w8 != 0) goto B16;

    B19:
        UnresolvedCall();
        MusicUtility.HasAnyWatchableMv(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B17;

    B20:
        if (x0 == 0) goto B10;
        TailCall(Sekai.MainButtonContent.ChangeEnableDecideButton);

    B10:
        UnresolvedCall();
    }

    public void SetupEmpty()
    {
        if (x0 == 0) goto B5;
        JacketContent.SetupEmpty(/* … */);
        if (x0 == 0) goto B5;
        MusicInfoContent.SetupEmpty(/* … */);
        if (x0 == 0) goto B5;
        CommonButtonContent.SetupEmpty(/* … */);
        if (x0 == 0) goto B5;
        TailCall(Sekai.MainButtonContent.ChangeEnableDecideButton);

    B5:
        UnresolvedCall();
    }

    public void SetupFinalConfirm(int musicId, int vocalId, MusicDifficulty difficulty, LiveType liveType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        ScreenLayerLiveCellPhoneBase.AllContentDeactivate(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B20;
        UnityEngine.Transform.SetAsLastSibling(/* … */);
        if (x0 == 0) goto B20;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B20;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B20;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B20;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B20;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B20;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B20;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B20;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B20;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B20;
        UnityEngine.GameObject.SetActive(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        MasterDataManager.GetMasterMusicAll(/* … */);
        UnresolvedCall();
        CallConstructor<MasterMusicAllModel>(/* … */);
        if (x0 == 0) goto B20;
        JacketContent.SetupMusicSelect(/* … */);
        if (x23 == 0) goto B20;
        if (x0 == 0) goto B20;
        MusicInfoContent.Setup(/* … */);
        if (x0 == 0) goto B20;
        SoloLiveFinalConfirmContent.Setup(/* … */);
        _ = MasterMusicAllModel.ExistsMultipleMusicVocals;
        if (w0 == 0) goto B26;
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        MusicUtility.CanSwitchToWatchableMvVocal(/* … */);
        goto B27;

    B26:

    B27:
        UnresolvedCall();
        CallConstructor<CommonButtonContent.EnableButtonInfo>(/* … */);
        if (x0 == 0) goto B20;
        TailCall(Sekai.CommonButtonContent.Setup);

    B20:
        UnresolvedCall();
    }

    public void SetupMusicSelect(ScreenLayerMusicVideoCellPhone.MusicSelectData musicSelectData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B23;
        UnityEngine.Transform.SetAsLastSibling(/* … */);
        ScreenLayerLiveCellPhoneBase.AllContentDeactivate(/* … */);
        if (x0 == 0) goto B23;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B23;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B23;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B23;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B23;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B23;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B23;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B23;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x20 == 0) goto B23;
        if (x1 == 0) goto B20;
        if (x0 == 0) goto B23;
        JacketContent.SetupMusicSelect(/* … */);
        if (x8 == 0) goto B23;
        if (x0 == 0) goto B23;
        MusicInfoContent.Setup(/* … */);
        if (x8 == 0) goto B23;
        if (x0 == 0) goto B23;
        MainButtonContent.Setup(/* … */);
        if (x0 == 0) goto B23;
        _ = MasterMusicAllModel.Id;
        if ((w8 & (1UL << 0)) == 0) goto B31;
        if (w8 == 0) goto B32;

    B28:
        MusicUtility.HasAnyWatchableMv(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B33;
        goto B35;

    B20:
        ScreenLayerMusicVideoCellPhone.SetupEmpty(/* … */);
        UnresolvedCall();
        CallConstructor<CommonButtonContent.EnableButtonInfo>(/* … */);
        if (x0 == 0) goto B23;
        CommonButtonContent.Setup(/* … */);
        if (x0 == 0) goto B23;
        TailCall(Sekai.MainButtonContent.Setup);

    B31:
        UnresolvedCall();
        if (w8 != 0) goto B28;

    B32:
        UnresolvedCall();
        MusicUtility.HasAnyWatchableMv(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B35;

    B33:
        if (x0 == 0) goto B23;
        MainButtonContent.ChangeEnableDecideButton(/* … */);

    B35:
        ScreenLayerMusicVideoCellPhone.MusicSelectData.EnabledChangeVocal(/* … */);
        UnresolvedCall();
        CallConstructor<CommonButtonContent.EnableButtonInfo>(/* … */);
        if (x0 == 0) goto B23;
        TailCall(Sekai.CommonButtonContent.Setup);

    B23:
        UnresolvedCall();
    }

    public void StopAllEffect()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.SoloLiveTransitionEffectContent.StopAllEffect);

    B5:
        UnresolvedCall();
    }

    public void set_OnClickChangeVocal(Action value)
    {
        if (x0 == 0) goto B5;
        TailCall(Unresolved);

    B5:
        UnresolvedCall();
    }

    public void set_OnClickDecide(Action value)
    {
        if (x0 == 0) goto B5;
        TailCall(Unresolved);

    B5:
        UnresolvedCall();
    }

    public void set_OnClickRandom(Action value)
    {
        if (x0 == 0) goto B5;
        TailCall(Unresolved);

    B5:
        UnresolvedCall();
    }

    public void set_OnClickStart(Action value)
    {
        if (x0 == 0) goto B5;
        TailCall(Unresolved);

    B5:
        UnresolvedCall();
    }

}
