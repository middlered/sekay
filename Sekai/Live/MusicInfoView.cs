// Sekai.Live.MusicInfoView
namespace Sekai.Live;

class MusicInfoView
{
    public MusicInfoView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void FadeViewGroup(float alpha)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.CanvasGroup.set_alpha);

    B5:
        UnresolvedCall();
    }

    public void Play(float durationScale = 1, bool disableOnlyJacketOnFinish = false, float bgFadeoutDuration = 0, Action onFinish, Action onFinishViewGroupFade)
    {
        // Generated implementations: 6, 1464 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B15;
        if (x0 == 0) goto B10;
        SafeArea.SafeAreaAdjuster.Setup(/* … */);
        if (x0 == 0) goto B10;
        SafeArea.SafeAreaAdjuster.Apply(/* … */);
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B10;
        _ = UnityEngine.Transform.position;
        if (x21 == 0) goto B10;
        UnityEngine.Transform.set_position(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        TailCall(DG.Tweening.DOVirtual.DelayedCall);

    B15:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B10;
        TailCall(UnityEngine.GameObject.SetActive);

    B10:
        UnresolvedCall();
    }

    public void PlayBackgroundAnimation(float delayTimeSec, float duration)
    {
        // Generated implementations: 1, 108 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        TailCall(DG.Tweening.DOVirtual.DelayedCall);

    B4:
        UnresolvedCall();
    }

    public void Setup(LiveBootDataBase bootData)
    {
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
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B9;
        if (x21 == 0) goto B9;
        if (x0 == 0) goto B9;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x8 == 0) goto B9;

    B6:
        // cmp w22, w9
        if (ArmCondition.GE) goto B11;
        if (x0 == 0) goto B9;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x8 != 0) goto B6;

    B9:
        UnresolvedCall();

    B11:
        if (x0 == 0) goto B9;
        UIPartsMusicDifficulty.Setup(/* … */);
        if (x8 == 0) goto B9;
        Live.MusicInfoView.SetupDifficulty(/* … */);
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w9, w11
        if (ArmCondition.LO) goto B83;
        // cmp x11, x10
        if (ArmCondition.NE) goto B83;
        // cmp w10, #1
        if (ArmCondition.NE) goto B83;
        if (x23 != 0) goto B80;

    B80:
        if (x22 != 0) goto B16;

    B81:

    B16:
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B19;

    B83:
        // cmp w9, w11
        if (ArmCondition.LO) goto B89;
        // cmp x8, x10
        if (ArmCondition.NE) goto B89;
        // cmp w8, #1
        if (ArmCondition.NE) goto B89;
        if (x23 == 0) goto B122;
        if (x22 != 0) goto B16;
        goto B81;

    B89:

    B19:
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        CallIndirect(x9);
        UnresolvedCall();
        if (x8 == 0) goto B9;
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        if (x27 == 0) goto B22;
        UnresolvedCall();
        if (x0 == 0) goto B61;

    B22:
        if (w8 == 0) goto B60;
        UnresolvedCall();
        if (x8 == 0) goto B9;
        if (x8 == 0) goto B9;
        if (x27 == 0) goto B27;
        UnresolvedCall();
        if (x0 == 0) goto B61;

    B27:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B60;
        UnresolvedCall();
        if (x8 == 0) goto B9;
        if (x8 == 0) goto B9;
        if (x27 == 0) goto B32;
        UnresolvedCall();
        if (x0 == 0) goto B61;

    B32:
        // cmp w8, #2
        if (ArmCondition.LS) goto B60;
        UnresolvedCall();
        if (x25 == 0) goto B9;
        UI.CustomTextMesh.SetWordingText(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B9;
        UnresolvedCall();
        CallConstructor<MasterMusicVocalModel>(/* … */);
        if (w8 != 0) goto B101;
        UnresolvedCall();

    B101:
        MusicUtility.GetVocalText(/* … */);
        if (x26 == 0) goto B9;
        if (x0 == 0) goto B40;
        UnresolvedCall();
        if (x0 == 0) goto B61;

    B40:
        if (w8 == 0) goto B60;
        UnresolvedCall();
        if (x25 == 0) goto B9;
        UI.CustomTextMesh.SetWordingText(/* … */);
        _ = LiveMusicData.IsCollaboration;
        if (w8 == 0) goto B107;
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        UIPartsMusicCollaborationRibbon.SetText(/* … */);
        if (x0 == 0) goto B9;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w24 != 0) goto B109;
        goto B120;

    B107:
        if (x0 == 0) goto B9;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w24 == 0) goto B120;

    B109:
        if (x0 == 0) goto B9;
        CallIndirect(x9);
        if (x0 == 0) goto B9;
        CallIndirect(x9);
        if (x0 == 0) goto B9;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B9;
        _ = UnityEngine.Transform.localPosition;
        if (x0 == 0) goto B9;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B9;
        UnityEngine.Transform.set_localPosition(/* … */);
        if (x0 == 0) goto B9;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B9;
        _ = UnityEngine.Transform.localPosition;
        if (x0 == 0) goto B9;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B9;
        UnityEngine.Transform.set_localPosition(/* … */);

    B120:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B9;
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        MasterDataManager.GetMasterMusicAll(/* … */);
        UnresolvedCall();
        CallConstructor<MasterMusicAllModel>(/* … */);
        if (w8 != 0) goto B65;
        UnresolvedCall();

    B65:
        MusicUtility.GetJacketResourceInfo(/* … */);
        if (w9 != 0) goto B67;
        UnresolvedCall();

    B67:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x19 == 0) goto B9;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        _ = UnityEngine.Screen.width;
        TailCall(UnityEngine.Screen.get_height);

    B122:
        if (x22 != 0) goto B16;
        goto B81;

    B60:
        UnresolvedCall();

    B61:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetupDifficulty(string difficulty)
    {
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        // cmp w8, #1
        if (ArmCondition.HI) goto B7;
        if (x0 == 0) goto B14;
        CallIndirect(x9);
        if (x0 == 0) goto B14;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B14;
        goto B11;

    B7:
        if (x0 == 0) goto B14;
        CallIndirect(x9);
        if (x0 == 0) goto B14;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B14;

    B11:
        UnityEngine.GameObject.SetActive(/* … */);
        if (x19 == 0) goto B14;
        System.String.ToUpper(/* … */);
        if (x20 == 0) goto B14;
        TailCall(Sekai.UI.CustomTextMesh.SetText);

    B14:
        UnresolvedCall();
    }

    public float get_AnimationDurationSec()
    {
        return Result();
    }

}
