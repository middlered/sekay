// Sekai.GachaBonusItemReceivableInnerGauge
namespace Sekai;

class GachaBonusItemReceivableInnerGauge
{
    public GachaBonusItemReceivableInnerGauge()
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

    private GachaBonusGaugeBorder CreateBorder(MasterGachaBonusItemReceivableRewardGroup rewardGroup, float itemPositionX)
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
        // fcmp s8, #0.0
        if (ArmCondition.NE) goto B7;
        if (x19 != 0) goto B12;
        goto B15;

    B7:
        if (x0 == 0) goto B15;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B15;
        _ = UnityEngine.RectTransform.rect;
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        // fcmp s0, s1
        if (x19 == 0) goto B15;

    B12:
        if (x20 == 0) goto B15;
        GachaBonusGaugeBorder.Setup(/* … */);
        if (x0 == 0) goto B15;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        return Result();

    B15:
        UnresolvedCall();
    }

    public void Empty()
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

    public Tween GetGaugePositionTween(bool enable, float duration)
    {
        // Generated implementations: 1, 84 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B4;
        UnresolvedCall();
        // cmp w21, #0
        DG.Tweening.ShortcutExtensions46.DOAnchorPos(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        TailCall(DG.Tweening.TweenSettingsExtensions.OnComplete<object>);

    B4:
        UnresolvedCall();
    }

    public void SetAnchorPosition(bool enable)
    {
        if (x0 == 0) goto B5;
        // cmp w1, #0
        TailCall(UnityEngine.RectTransform.set_anchoredPosition);

    B5:
        UnresolvedCall();
    }

    public void SetEnable(bool enable)
    {
        if (x0 == 0) goto B8;
        UI.CustomImage.SetActive(/* … */);
        if (x0 == 0) goto B8;
        UI.CustomImage.SetActive(/* … */);
        if (x0 == 0) goto B8;
        UI.CustomTextMesh.SetActive(/* … */);
        if (x0 == 0) goto B8;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B8;
        UnityEngine.GameObject.SetActive(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B8;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.Transform.SetSiblingIndex);

    B8:
        UnresolvedCall();
    }

    public void Setup(float value, float valueMin, float valueMax, MasterGachaBonusItemReceivableRewardGroup[] targetRewardGroups, bool enable)
    {
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B10:
        // fcmp s8, s9
        if (ArmCondition.LE) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        if (w9 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnityEngine.Debug.LogError(/* … */);
        return;

    B13:
        GachaBonusItemReceivableInnerGauge.UpdateGauge(/* … */);
        GachaBonusItemReceivableInnerGauge.SetupBorders(/* … */);
        GachaBonusItemReceivableInnerGauge.SetEnable(/* … */);
        if (x0 == 0) goto B4;
        // cmp w20, #0
        TailCall(UnityEngine.RectTransform.set_anchoredPosition);

    B4:
        UnresolvedCall();
    }

    private void SetupBorders(MasterGachaBonusItemReceivableRewardGroup[] targetRewardGroups)
    {
        // Generated implementations: 1, 44 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B26;
        UnresolvedCall();
        if (x0 == 0) goto B26;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B6;

    B5:
        UnityEngine.Object.Destroy(/* … */);

    B6:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;
        if ((w9 & (1UL << 0)) != 0) goto B33;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B33:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B25;
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B5;
        UnresolvedCall();
        goto B5;

    B15:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B16:
        if (x23 == 0) goto B26;
        UnresolvedCall();
        if (w0 == 0) goto B20;
        // cmp w2, #1
        if (ArmCondition.LT) goto B21;
        System.Array.Clear(/* … */);
        goto B21;

    B20:

    B21:
        if (x0 == 0) goto B26;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B26;
        _ = UnityEngine.RectTransform.rect;
        if (x19 == 0) goto B26;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        return;

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();
        goto B29;
        goto B29;
        goto B29;

    B29:
        // cmp w1, #1
        if (ArmCondition.NE) goto B32;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x23 == 0) goto B16;
        UnresolvedCall();

    B32:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void UpdateGauge(float value, bool updateText = true)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w20 == 0) goto B5;
        System.Single.ToString(/* … */);
        if (x20 == 0) goto B8;
        CallIndirect(x9);

    B5:
        // fcmp s0, s1
        // fcmp s0, #0.0
        if (x0 == 0) goto B8;
        UnityEngine.UI.Image.set_fillAmount(/* … */);
        if (x19 == 0) goto B8;
        UnityEngine.UI.Image.set_fillAmount(/* … */);
        return;

    B8:
        UnresolvedCall();
    }

    public float get_ValueMax()
    {
        return Result();
    }

    public float get_ValueMin()
    {
        return Result();
    }

    private float get__valueRange()
    {
        return Result();
    }

    private void set_ValueMax(float value)
    {
        return;
    }

    private void set_ValueMin(float value)
    {
        return;
    }

}
