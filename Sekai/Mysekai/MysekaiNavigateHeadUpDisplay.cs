// Sekai.Mysekai.MysekaiNavigateHeadUpDisplay
namespace Sekai.Mysekai;

class MysekaiNavigateHeadUpDisplay
{
    public MysekaiNavigateHeadUpDisplay()
    {
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void AdjustInsideContent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return;

    B4:
        if (x0 == 0) goto B10;
        _ = UnityEngine.Transform.position;
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B10;
        _ = UnityEngine.Transform.position;
        // fcmp s0, s1
        // fcmp s0, s3
        if (x0 == 0) goto B10;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B10;
        TailCall(UnityEngine.Transform.set_localScale);

    B10:
        UnresolvedCall();
    }

    private void AdjustOutsideContent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B56;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B56;
        // cmp x9, x8
        if (ArmCondition.NE) goto B56;
        _ = UnityEngine.RectTransform.anchoredPosition;
        // fcmp s0, s12
        // fcmp s0, s14
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (x0 == 0) goto B56;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B56;
        _ = UnityEngine.RectTransform.sizeDelta;
        // fcmp s0, s11
        // fcmp s0, s15
        // fcmp s13, s14
        if (ArmCondition.LS) goto B14;
        // fcmp s13, s12
        if (ArmCondition.LT) goto B20;
        if (x0 == 0) goto B56;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B56;
        _ = UnityEngine.RectTransform.sizeDelta;
        if (x0 == 0) goto B56;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B56;
        goto B19;

    B14:
        if (x0 == 0) goto B56;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B56;
        _ = UnityEngine.RectTransform.sizeDelta;
        if (x0 == 0) goto B56;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B56;

    B19:
        UnityEngine.Transform.set_eulerAngles(/* … */);

    B20:
        // fcmp s8, s15
        if (ArmCondition.LS) goto B23;
        // fcmp s8, s11
        if (ArmCondition.GE) goto B30;
        goto B51;

    B23:
        if (x0 == 0) goto B56;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B56;
        _ = UnityEngine.RectTransform.sizeDelta;
        // fcmp s13, s14
        if (ArmCondition.LS) goto B37;
        // fcmp s13, s12
        if (ArmCondition.GE) goto B40;
        if (x0 == 0) goto B56;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B56;
        goto B50;

    B30:
        if (x0 == 0) goto B56;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B56;
        _ = UnityEngine.RectTransform.sizeDelta;
        // fcmp s13, s14
        if (ArmCondition.LS) goto B43;
        // fcmp s13, s12
        if (ArmCondition.GE) goto B46;
        if (x0 == 0) goto B56;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B56;
        goto B49;

    B37:
        if (x0 == 0) goto B56;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B56;
        goto B49;

    B40:
        if (x0 == 0) goto B56;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B56;
        goto B49;

    B43:
        if (x0 == 0) goto B56;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B56;
        goto B49;

    B46:
        if (x0 == 0) goto B56;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B56;

    B49:

    B50:
        UnityEngine.Transform.set_eulerAngles(/* … */);

    B51:
        if (x0 == 0) goto B56;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B56;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        if (x0 == 0) goto B56;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B56;
        TailCall(UnityEngine.RectTransform.set_anchoredPosition);

    B56:
        UnresolvedCall();
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) == 0) goto B8;
        _ = UnityEngine.Component.gameObject;
        if (w9 == 0) goto B9;

    B7:
        TailCall(UnityEngine.Object.Destroy);

    B8:
        UnresolvedCall();
        _ = UnityEngine.Component.gameObject;
        if (w9 != 0) goto B7;

    B9:
        UnresolvedCall();
        TailCall(UnityEngine.Object.Destroy);
    }

    public void Initialize(Transform targetTransform, Vector3 offset, Vector2 clippingArea, MysekaiNavigateHeadUpDisplay.ContentViewType viewType, MysekaiSiteType siteType)
    {
        Mysekai.MysekaiNavigateHeadUpDisplay.SetUp(/* … */);
        return;
    }

    public void Initialize(Transform targetTransform, float offsetY, Vector2 clippingArea, MysekaiNavigateHeadUpDisplay.ContentViewType viewType, MysekaiSiteType siteType)
    {
        Mysekai.MysekaiNavigateHeadUpDisplay.SetUp(/* … */);
        return;
    }

    private void InsideContentAnimation()
    {
        // Generated implementations: 4, 248 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = UnityEngine.Time.deltaTime;
        // fcmp s0, s1
        if (ArmCondition.LT) goto B7;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOGetter<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOSetter<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        DG.Tweening.DOTween.To(/* … */);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    private bool IsClipped()
    {
        if (x0 == 0) goto B15;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B15;
        _ = UnityEngine.RectTransform.sizeDelta;
        // fcmp s0, #0.0
        if (ArmCondition.PL) goto B6;
        if (x0 == 0) goto B15;
        _ = UnityEngine.Transform.localPosition;
        if (x0 == 0) goto B15;
        // fcmp s1, #0.0
        // fcmp s0, #0.0
        UnityEngine.Transform.set_localPosition(/* … */);
        goto B14;

    B6:
        if (x0 == 0) goto B15;
        _ = UnityEngine.Transform.localPosition;
        // fcmp s0, s1
        if (ArmCondition.MI) goto B14;
        if (x0 == 0) goto B15;
        _ = UnityEngine.Transform.localPosition;
        // fcmp s0, s1
        if (ArmCondition.GT) goto B14;
        if (x0 == 0) goto B15;
        _ = UnityEngine.Transform.localPosition;
        // fcmp s1, s8
        if (ArmCondition.GT) goto B14;
        if (x0 == 0) goto B15;
        _ = UnityEngine.Transform.localPosition;
        // fcmp s1, s0
        return Result();

    B14:
        return Result();

    B15:
        UnresolvedCall();
    }

    public void SetFollowTarget(Transform target)
    {
        TailCall(Unresolved);
    }

    public void SetSiteType(MysekaiSiteType siteType)
    {
        return;
    }

    private void SetUp(Transform targetTransform, Vector2 clippingArea)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B26;
        _ = UnityEngine.Component.transform;
        UnresolvedCall();
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B7;
        goto B16;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B16;

    B7:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B27;
        if (w8 != 0) goto B16;
        if (x0 == 0) goto B26;
        goto B15;

    B27:
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        if (x20 == 0) goto B26;

    B15:
        UnityEngine.Transform.set_localScale(/* … */);

    B16:
        if ((w8 & (1UL << 0)) == 0) goto B30;
        if (w9 == 0) goto B31;

    B29:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B22;
        goto B24;

    B30:
        UnresolvedCall();
        if (w9 != 0) goto B29;

    B31:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B24;

    B22:
        if (x0 == 0) goto B26;
        UnityEngine.CanvasGroup.set_alpha(/* … */);

    B24:
        Mysekai.HeadUpDisplayBase.Setup(/* … */);
        if (x0 == 0) goto B26;
        _ = UnityEngine.GameObject.transform;
        TailCall(Unresolved);

    B26:
        UnresolvedCall();
    }

    public void SetVisible(bool visible)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B8;
        // cmp w19, #0
        TailCall(UnityEngine.CanvasGroup.set_alpha);

    B8:
        UnresolvedCall();
    }

    public void SetupUid(MysekaiUniqueID uid)
    {
        TailCall(Unresolved);
    }

    private void Update()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return;

    B4:
        if (x0 == 0) goto B12;
        _ = UnityEngine.Transform.position;
        CallIndirect(x9);
        Mysekai.MysekaiNavigateHeadUpDisplay.IsClipped(/* … */);
        if (w8 == 0) goto B9;
        if (x0 == 0) goto B12;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B12;
        UnityEngine.GameObject.SetActive(/* … */);
        TailCall(Sekai.Mysekai.MysekaiNavigateHeadUpDisplay.AdjustOutsideContent);

    B9:
        if (x0 == 0) goto B12;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B12;
        UnityEngine.GameObject.SetActive(/* … */);
        Mysekai.MysekaiNavigateHeadUpDisplay.AdjustInsideContent(/* … */);
        TailCall(Sekai.Mysekai.MysekaiNavigateHeadUpDisplay.InsideContentAnimation);

    B12:
        UnresolvedCall();
    }

    public MysekaiSiteType get_SiteType()
    {
        return Result();
    }

    public Transform get_TargetTransform()
    {
        return Result();
    }

    public MysekaiNavigateHeadUpDisplay.ContentViewType get_ViewType()
    {
        return Result();
    }

    private void set_SiteType(MysekaiSiteType value)
    {
        return;
    }

    private void set_TargetTransform(Transform value)
    {
        TailCall(Unresolved);
    }

    private void set_ViewType(MysekaiNavigateHeadUpDisplay.ContentViewType value)
    {
        return;
    }

}
