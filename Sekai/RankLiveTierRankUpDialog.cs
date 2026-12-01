// Sekai.RankLiveTierRankUpDialog
namespace Sekai;

class RankLiveTierRankUpDialog
{
    public RankLiveTierRankUpDialog()
    {
        TailCall(Sekai.Common1ButtonDialog..ctor);
    }

    public override void Close()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B11;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B11;

    B6:
        if (x8 == 0) goto B12;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x19 == 0) goto B12;
        ColorFader.Play(/* … */);

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    protected override void OnClickOK()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(CP.SystemUtility.SafeCallback);
    }

    public override void Open()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        DialogBase.OpenPreprocess(/* … */);
        if (x0 == 0) goto B20;
        _ = UnityEngine.GameObject.transform;
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();

    B24:
        if (x0 == 0) goto B20;
        UnityEngine.Transform.set_localScale(/* … */);
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B11;

    B8:
        // cmp w8, #8
        if (ArmCondition.NE) goto B16;

    B9:
        return;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B11:
        if (x8 == 0) goto B20;
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        if (x20 == 0) goto B20;
        ColorFader.Play(/* … */);
        // cmp w8, #8
        if (ArmCondition.EQ) goto B9;

    B16:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B20;
        // cmp w9, w10
        if (ArmCondition.HS) goto B21;
        if (x0 == 0) goto B20;
        TailCall(Sekai.SoundManager.PlaySEOneShot);

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
    }

    public void SetupForPlacementFinished(MasterRankMatchSeason season, MasterRankMatchTier startTier, int maxCount)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        RankUp.RankLiveTierRankUp.Setup(/* … */);
        if (x0 == 0) goto B6;
        AtlasImage.set_SpriteName(/* … */);
        if (x0 == 0) goto B6;
        TailJumpIndirect(x2);

    B6:
        UnresolvedCall();
    }

    public void SetupForRankChange(MasterRankMatchSeason season, MasterRankMatchTier beforeTier, int beforeMaxCount, MasterRankMatchTier afterTier, int afterMaxCount)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        RankUp.RankLiveTierRankUp.Setup(/* … */);
        if (x0 == 0) goto B6;
        AtlasImage.set_SpriteName(/* … */);
        if (x0 == 0) goto B6;
        TailJumpIndirect(x2);

    B6:
        UnresolvedCall();
    }

}
