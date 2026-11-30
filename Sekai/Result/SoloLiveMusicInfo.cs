// Sekai.Result.SoloLiveMusicInfo
namespace Sekai.Result;

class SoloLiveMusicInfo
{
    public SoloLiveMusicInfo()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void PlayEndAnimation()
    {
        // Generated implementations: 1, 40 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B4;
        // cmp x9, x8

    B4:
        DG.Tweening.ShortcutExtensions46.DOAnchorPosY(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        TailCall(DG.Tweening.TweenSettingsExtensions.OnComplete<object>);
    }

    public void PlayStartAnimation()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B6;
        UnityEngine.GameObject.SetActive(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B6;
        // cmp x9, x8
        if (ArmCondition.NE) goto B6;
        _ = UnityEngine.RectTransform.anchoredPosition3D;
        _ = UnityEngine.RectTransform.anchoredPosition3D;
        _ = UnityEngine.RectTransform.anchoredPosition3D;
        UnityEngine.RectTransform.set_anchoredPosition3D(/* … */);
        TailCall(DG.Tweening.ShortcutExtensions46.DOAnchorPosY);

    B6:
        UnresolvedCall();
    }

    public void SetData(SoloLiveMusicInfo.Data data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B10;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x0 == 0) goto B10;
        Result.UIPartsMusicInfo.Setup(/* … */);
        if (x21 == 0) goto B10;
        Result.SoloLiveResultScoreGauge.SetupGaugeRank(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B10;
        CallIndirect(x9);
        if (x20 == 0) goto B10;
        if (x0 == 0) goto B10;
        Core.Live.ScoreGaugeCalculator.CalculateGaugeProgress(/* … */);
        if (x0 == 0) goto B10;
        TailJumpIndirect(x2);

    B10:
        UnresolvedCall();
    }

}
