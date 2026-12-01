// Sekai.GachaBonusItemReceivableSingleGauge
namespace Sekai;

class GachaBonusItemReceivableSingleGauge
{
    public GachaBonusItemReceivableSingleGauge()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private GachaBonusItemReceivableGaugeItem CreateBonusItem(MasterGachaBonusItemReceivableRewardGroup rewardGroup, float itemPositionX)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x0 == 0) goto B8;
        GachaBonusItemReceivableGaugeItem.Setup(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B8;
        // cmp x8, x1
        if (ArmCondition.NE) goto B9;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        return Result();

    B8:
        UnresolvedCall();

    B9:
        UnresolvedCall();
    }

    private GachaBonusGaugeBorder CreateBorder(MasterGachaBonusItemReceivableRewardGroup rewardGroup, float itemPositionX)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Object.Instantiate<object>(/* … */);
        // fcmp s8, #0.0
        if (ArmCondition.NE) goto B14;
        if (x19 != 0) goto B10;
        goto B13;

    B14:
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        // fcmp s0, s1
        // fcmp s0, s1
        // fcmp s1, s0
        if (x19 == 0) goto B13;

    B10:
        if (x20 == 0) goto B13;
        GachaBonusGaugeBorder.Setup(/* … */);
        if (x0 == 0) goto B13;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        return Result();

    B13:
        UnresolvedCall();
    }

    private void Empty()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        CallIndirect(x9);
        if (x0 == 0) goto B6;
        UnityEngine.UI.Image.set_fillAmount(/* … */);
        if (x19 == 0) goto B6;
        TailCall(UnityEngine.UI.Image.set_fillAmount);

    B6:
        UnresolvedCall();
    }

    private void OnClickGaugeInfo()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;

    B6:
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.CommonPhaseRewardDetailDialog.Setup);

    B8:
        UnresolvedCall();
    }

    public void Setup(int gachaId)
    {
        // Generated implementations: 1, 24 bytes total.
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

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B25;
        MasterDataManager.GetMasterGacha(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B6;
        if (x0 != 0) goto B7;
        goto B25;

    B6:
        if (x0 == 0) goto B25;

    B7:
        MasterDataManager.GetMasterGachaBonusItemReceivableRewardGroups(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x22 != 0) goto B13;
        if (w9 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B13:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B25;
        UserDataManager.GetGachaBonusPoint(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B22;
        if (x8 == 0) goto B29;
        // cmp w9, #1
        if (ArmCondition.NE) goto B29;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B29:
        UnresolvedCall();
        if (x8 == 0) goto B25;
        GachaBonusItemReceivableSingleGauge.UpdateGauge(/* … */);
        GachaBonusItemReceivableSingleGauge.SetupBorderAndBonusItem(/* … */);
        if (w9 == 0) goto B32;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B24;

    B21:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B22:
        TailCall(Sekai.GachaBonusItemReceivableSingleGauge.Empty);

    B32:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B21;

    B24:
        return;

    B25:
        UnresolvedCall();
    }

    public void SetupAnimation(int gachaId, int spinCount, float delay, bool isOnce)
    {
        // Generated implementations: 4, 436 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B28;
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B28:
        UnresolvedCall();
        CallConstructor<GachaBonusItemReceivableSingleGauge.<>c__DisplayClass17_0>(/* … */);
        if (x19 == 0) goto B22;
        UnresolvedCall();
        if (x0 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B6:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B22;
        UserDataManager.GetGachaBonusPoint(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B19;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w9 != 0) goto B26;
        UnresolvedCall();

    B26:
        if (x0 == 0) goto B22;
        UserDataManager.TryGetTemporaryCache<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B20;
        UnresolvedCall();
        if (x8 == 0) goto B22;
        UnresolvedCall();
        GachaBonusItemReceivableSingleGauge.UpdateGauge(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B22;
        SoundManager.PlaySE(/* … */);
        // fcmp s0, s1
        // fcmp s0, s2
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOGetter<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOSetter<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        DG.Tweening.DOTween.To(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetDelay<object>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(CP.SystemUtility.DelayCall);

    B19:
        TailCall(Sekai.GachaBonusItemReceivableSingleGauge.Empty);

    B20:
        if (x1 == 0) goto B22;
        TailCall(Sekai.GachaBonusItemReceivableSingleGauge.UpdateGauge);

    B22:
        UnresolvedCall();
    }

    private void SetupBorderAndBonusItem(MasterGachaBonusItemReceivableRewardGroup[] targetRewardGroups)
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
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B48;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B5;

    B4:
        UnityEngine.Object.Destroy(/* … */);

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        if ((w9 & (1UL << 0)) != 0) goto B66;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B66:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B49;
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B4;
        UnresolvedCall();
        goto B4;

    B14:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B15:
        if (x21 == 0) goto B48;
        UnresolvedCall();
        if (w0 == 0) goto B19;
        // cmp w2, #1
        if (ArmCondition.LT) goto B20;
        System.Array.Clear(/* … */);
        goto B20;

    B19:

    B20:
        if (x0 == 0) goto B48;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B23;

    B22:
        UnityEngine.Object.Destroy(/* … */);

    B23:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B32;
        if ((w9 & (1UL << 0)) != 0) goto B67;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B28;
        goto B29;

    B67:
        if ((w9 & (1UL << 0)) != 0) goto B29;

    B28:
        UnresolvedCall();

    B29:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B50;
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B22;
        UnresolvedCall();
        goto B22;

    B32:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B33:
        if (x21 == 0) goto B48;
        UnresolvedCall();
        if (w0 == 0) goto B39;
        // cmp w2, #1
        if (ArmCondition.LT) goto B37;
        System.Array.Clear(/* … */);

    B37:
        if (x19 != 0) goto B68;
        goto B47;

    B39:
        if (x19 == 0) goto B47;

    B68:
        // cmp w8, #1
        if (ArmCondition.LT) goto B47;

    B43:
        if (x21 == 0) goto B48;
        GachaBonusItemReceivableSingleGauge.CreateBorder(/* … */);
        if (x22 == 0) goto B48;
        UnresolvedCall();
        GachaBonusItemReceivableSingleGauge.CreateBonusItem(/* … */);
        if (x22 == 0) goto B48;
        UnresolvedCall();
        // cmp w23, w8
        if (ArmCondition.LT) goto B43;

    B47:
        return;

    B48:
        UnresolvedCall();

    B49:
        UnresolvedCall();
        goto B51;

    B50:
        UnresolvedCall();

    B51:
        goto B57;
        goto B61;
        goto B57;
        goto B61;
        goto B57;
        goto B61;

    B57:
        // cmp w1, #1
        if (ArmCondition.NE) goto B60;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B33;
        goto B63;

    B60:
        UnresolvedCall();
        goto B65;

    B61:
        // cmp w1, #1
        if (ArmCondition.NE) goto B64;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B15;

    B63:
        UnresolvedCall();

    B64:
        UnresolvedCall();

    B65:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void StopAnimation()
    {
        if (x8 == 0) goto B7;
        // cmp w9, #1
        if (ArmCondition.NE) goto B7;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B7:
        TailCall(Unresolved);
    }

    private void UpdateGauge(float value, bool updateText = true)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w20 == 0) goto B5;
        System.Single.ToString(/* … */);
        if (x20 == 0) goto B8;
        CallIndirect(x9);

    B5:
        if (x0 == 0) goto B8;
        UnityEngine.UI.Image.set_fillAmount(/* … */);
        if (x19 == 0) goto B8;
        UnityEngine.UI.Image.set_fillAmount(/* … */);
        return;

    B8:
        UnresolvedCall();
    }

}
