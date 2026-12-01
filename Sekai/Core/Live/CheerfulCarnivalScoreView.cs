// Sekai.Core.Live.CheerfulCarnivalScoreView
namespace Sekai.Core.Live;

class CheerfulCarnivalScoreView
{
    static CheerfulCarnivalScoreView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public CheerfulCarnivalScoreView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private static int CalcTotalLiveScore(ref LiveScore[] multiScores)
    {
        if (x8 == 0) goto B11;
        // cmp w10, #1
        if (ArmCondition.LT) goto B4;
        // cmp x9, #2
        if (ArmCondition.HS) goto B5;
        goto B8;

    B4:
        return Result();

    B5:

    B6:
        if (ArmCondition.NE) goto B6;
        if (x11 == 0) goto B10;

    B8:

    B9:
        if (ArmCondition.NE) goto B9;

    B10:
        return Result();

    B11:
        UnresolvedCall();
    }

    public void Clear()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x0 != 0) goto B6;
        goto B16;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x0 == 0) goto B16;

    B6:
        UnityEngine.SpriteRenderer.set_size(/* … */);
        if (x0 == 0) goto B16;
        UnityEngine.SpriteRenderer.set_size(/* … */);
        if (x0 == 0) goto B16;
        UnityEngine.SpriteRenderer.set_sprite(/* … */);
        if (x0 == 0) goto B16;
        NumberView.Setup(/* … */);
        if (x0 == 0) goto B16;
        NumberView.Setup(/* … */);
        if (x0 == 0) goto B16;
        NumberView.Setup(/* … */);
        if (x0 == 0) goto B16;
        NumberView.Setup(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        if (x19 == 0) goto B16;
        TailCall(UnityEngine.Transform.set_localScale);

    B16:
        UnresolvedCall();
    }

    private void SafePlayScoreGaugeAnimation(SpriteRenderer selfTeamGauge, Vector2 selfTeamTo, SpriteRenderer oppoentTeamGauge, Vector2 opponentTeamTo)
    {
        // Generated implementations: 5, 144 bytes total.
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
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
        DG.Tweening.TweenExtensions.Kill(/* … */);
        UnresolvedCall();

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        DG.Tweening.DOTween.Sequence(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOGetter<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOSetter<__Il2CppFullySharedGenericType>>(/* … */);
        DG.Tweening.DOTween.To(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.Append(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOGetter<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOSetter<__Il2CppFullySharedGenericType>>(/* … */);
        DG.Tweening.DOTween.To(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        TailCall(DG.Tweening.TweenExtensions.Play<object>);

    B9:
        UnresolvedCall();
    }

    public void Setup(MultiLiveBootData bootData)
    {
        // Generated implementations: 2, 176 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B6;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        Core.Live.ScoreGaugeCalculator.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.Core.Live.CheerfulCarnivalScoreView.Clear);

    B6:
        UnresolvedCall();
    }

    private void UpdateAddNumberAlpha(float alpha)
    {
        if (x0 == 0) goto B3;
        NumberView.UpdateAlpha(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.NumberView.UpdateAlpha);

    B3:
        UnresolvedCall();
    }

    public void UpdateScore(ref LiveScore[] selfTeamMultiScores, ref LiveScore[] opponentTeamMultiScores, ScoreRank scoreRank, int addScore)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x8 != 0) goto B63;
        goto B45;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 == 0) goto B45;

    B63:
        // cmp w10, #1
        if (ArmCondition.LT) goto B9;
        // cmp x9, #2
        if (ArmCondition.HS) goto B10;
        goto B13;

    B9:
        goto B15;

    B10:

    B11:
        if (ArmCondition.NE) goto B11;
        if (x11 == 0) goto B15;

    B13:

    B14:
        if (ArmCondition.NE) goto B14;

    B15:
        if (x8 == 0) goto B45;
        // cmp w10, #1
        if (ArmCondition.LT) goto B19;
        // cmp x9, #2
        if (ArmCondition.HS) goto B20;
        goto B23;

    B19:
        goto B25;

    B20:

    B21:
        if (ArmCondition.NE) goto B21;
        if (x11 == 0) goto B25;

    B23:

    B24:
        if (ArmCondition.NE) goto B24;

    B25:
        // cmp w8, #0
        if (ArmCondition.LE) goto B30;
        if (w9 != 0) goto B28;
        UnresolvedCall();

    B28:
        Core.Live.CheerfulCarnivalScoreView.SafePlayScoreGaugeAnimation(/* … */);
        if (x0 != 0) goto B33;
        goto B45;

    B30:
        if (w9 != 0) goto B32;
        UnresolvedCall();

    B32:
        Core.Live.CheerfulCarnivalScoreView.SafePlayScoreGaugeAnimation(/* … */);
        if (x0 == 0) goto B45;

    B33:
        NumberView.UpdateNumber(/* … */);
        if (x0 == 0) goto B45;
        NumberView.UpdateNumber(/* … */);
        if (x8 == 0) goto B45;
        // cmp w9, w21
        if (ArmCondition.LE) goto B38;
        if (ArmCondition.LS) goto B62;
        goto B39;

    B38:

    B39:
        if (x0 == 0) goto B45;
        UnityEngine.SpriteRenderer.set_sprite(/* … */);
        // cmp w20, #1
        if (ArmCondition.LT) goto B61;
        if (x0 == 0) goto B45;

    B66:
        // cmp w21, w8
        if (ArmCondition.GE) goto B68;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        DG.Tweening.TweenExtensions.Kill(/* … */);
        if (x0 != 0) goto B66;

    B45:
        UnresolvedCall();

    B68:
        UnresolvedCall();
        if (w0 == 0) goto B72;
        // cmp w2, #1
        if (ArmCondition.LT) goto B69;
        System.Array.Clear(/* … */);

    B69:
        if ((w8 & (1UL << 0)) != 0) goto B71;

    B70:
        UnresolvedCall();

    B71:
        if (x21 == 0) goto B45;
        UnityEngine.Transform.set_localScale(/* … */);
        DG.Tweening.ShortcutExtensions.DOLocalMoveX(/* … */);
        if (x21 == 0) goto B45;
        UnresolvedCall();
        DG.Tweening.ShortcutExtensions.DOLocalMoveX(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        if (x21 == 0) goto B45;
        UnresolvedCall();
        DG.Tweening.DOVirtual.Float(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        if (x21 == 0) goto B45;
        UnresolvedCall();
        if (x0 == 0) goto B45;
        NumberView.UpdateNumber(/* … */);
        if (x0 == 0) goto B45;
        NumberView.UpdateNumber(/* … */);
        DG.Tweening.DOVirtual.DelayedCall(/* … */);
        if (x20 == 0) goto B45;
        UnresolvedCall();

    B61:
        return;

    B72:
        if ((w8 & (1UL << 0)) == 0) goto B70;
        goto B71;

    B62:
        UnresolvedCall();
    }

}
