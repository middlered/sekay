// Sekai.UI.UIPartsMarquee
namespace Sekai.UI;

class UIPartsMarquee
{
    public UIPartsMarquee()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (x8 == 0) goto B8;

    B7:
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;

    B3:
        TailCall(Sekai.UI.UIPartsMarquee.Init);

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B7;

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.EQ) goto B3;

    B6:
        return;
    }

    public void Disable()
    {
        TailCall(UnityEngine.Behaviour.set_enabled);
    }

    public void Enable()
    {
        TailCall(UnityEngine.Behaviour.set_enabled);
    }

    private void End()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B2;
        goto B8;

    B2:
        UI.UIPartsMarquee.NeedsMarqueeMoveWidth(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;

    B4:
        if (x0 == 0) goto B11;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (x0 == 0) goto B11;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;

    B8:
        if (x8 == 0) goto B10;
        TailJumpIndirect(x2);

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    private float GetEndPositionX()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UI.UIPartsMarquee.GetInitPositionX(/* … */);
        if (x8 == 0) goto B9;
        CallIndirect(x9);
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B20;

    B4:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B11;
        if ((w9 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B15;
        goto B16;

    B11:
        if ((w9 & (1UL << 0)) == 0) goto B17;

    B21:
        if ((w9 & (1UL << 0)) == 0) goto B18;
        goto B19;

    B9:
        if ((w8 & (1UL << 0)) == 0) goto B4;
        goto B20;

    B23:
        if ((w9 & (1UL << 0)) != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B21;

    B17:
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private float GetInitPositionX()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B21;
        _ = UnityEngine.RectTransform.pivot;
        if (x8 == 0) goto B10;
        CallIndirect(x9);
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B22;

    B5:
        UnresolvedCall();

    B22:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B12;
        if ((w9 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B16;
        goto B17;

    B12:
        if ((w9 & (1UL << 0)) == 0) goto B18;

    B23:
        if ((w9 & (1UL << 0)) == 0) goto B19;
        goto B20;

    B10:
        if ((w8 & (1UL << 0)) == 0) goto B5;
        goto B22;

    B25:
        if ((w9 & (1UL << 0)) != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B23;

    B18:
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B20;

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B21:
        UnresolvedCall();
    }

    private float GetMarqueeTargetWidthDefault(RectTransform target)
    {
        if (x1 == 0) goto B2;
        _ = UnityEngine.RectTransform.rect;
        return Result();

    B2:
        UnresolvedCall();
    }

    private Rect GetMaskRect()
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B3:
        if (x0 == 0) goto B15;
        _ = UnityEngine.UI.RectMask2D.rectTransform;
        if (x0 != 0) goto B13;
        goto B15;

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B14;
        if (x0 == 0) goto B15;
        _ = UnityEngine.UI.Mask.rectTransform;
        if (x0 == 0) goto B15;

    B13:
        _ = UnityEngine.RectTransform.rect;

    B14:
        return Result();

    B15:
        UnresolvedCall();
    }

    private float GetRestartPositionX()
    {
        UI.UIPartsMarquee.GetInitPositionX(/* … */);
        UI.UIPartsMarquee.GetMaskRect(/* … */);
        return Result();
    }

    public void Init()
    {
        UI.UIPartsMarquee.NeedsMarqueeMoveWidth(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B18;
        // cmp w8, #1
        if (ArmCondition.NE) goto B12;

    B18:
        UI.UIPartsMarquee.GetInitPositionX(/* … */);
        UI.UIPartsMarquee.GetInitPositionX(/* … */);
        UI.UIPartsMarquee.GetMaskRect(/* … */);
        UI.UIPartsMarquee.GetEndPositionX(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B19;

    B19:
        // cmp w8, #1
        if (ArmCondition.NE) goto B13;
        UI.UIPartsMarquee.NeedsMarqueeMoveWidth(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        // cmp w8, #1
        if (ArmCondition.NE) goto B11;

    B7:
        if (x0 == 0) goto B16;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (x0 == 0) goto B16;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B11;

    B11:
        return;

    B12:
        UI.UIPartsMarquee.GetInitPositionX(/* … */);

    B13:
        if (x0 == 0) goto B16;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (x0 == 0) goto B16;
        TailCall(UnityEngine.RectTransform.set_anchoredPosition);

    B16:
        UnresolvedCall();
    }

    public bool NeedsMarqueeMoveWidth()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UI.UIPartsMarquee.GetMaskRect(/* … */);
        if (x8 == 0) goto B4;
        CallIndirect(x9);
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);

    B4:
        if ((w9 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B8;
        goto B9;

    B12:
        if ((w9 & (1UL << 0)) != 0) goto B9;

    B8:
        UnresolvedCall();

    B9:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        // fcmp s8, s9
        return Result();
    }

    private void OnEnable()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B2;
        TailCall(Sekai.UI.UIPartsMarquee.Init);

    B2:
        return;
    }

    public void Restart()
    {
        UI.UIPartsMarquee.NeedsMarqueeMoveWidth(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B2;
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;

    B2:
        if (x0 == 0) goto B7;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (x0 == 0) goto B7;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    public void SetActive(bool isActive)
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public void SetEnabledMask(bool enable)
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B9;

    B3:
        if (w8 == 0) goto B11;

    B4:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B12;

    B5:
        if (x0 == 0) goto B13;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B9:
        if (x0 == 0) goto B13;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (w8 != 0) goto B4;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B5;

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    public void SetUnconditionalMarquee(bool flag)
    {
        return;
    }

    private void Update()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B2;
        TailCall(Sekai.UI.UIPartsMarquee.UpdateMarquee);

    B2:
        return;
    }

    private void UpdateMarquee()
    {
        UI.UIPartsMarquee.NeedsMarqueeMoveWidth(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B20;
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;

    B20:
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        // cmp w8, #1
        if (ArmCondition.NE) goto B9;
        _ = UnityEngine.Time.deltaTime;
        // fcmp s0, s1
        if (ArmCondition.GE) goto B8;
        if ((w8 & (1UL << 0)) == 0) goto B9;

    B7:
        return;

    B8:

    B9:
        if (x0 == 0) goto B18;
        _ = UnityEngine.RectTransform.anchoredPosition;
        // fcmp s0, #0.0
        // tst w9, w8
        _ = UnityEngine.Time.deltaTime;
        // fcmp s0, s1
        if (ArmCondition.PL) goto B13;
        if (x0 == 0) goto B18;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        TailCall(Sekai.UI.UIPartsMarquee.End);

    B13:
        // fcmp s1, s2
        if (ArmCondition.PL) goto B16;
        // fcmp s9, #0.0
        if (ArmCondition.HI) goto B16;

    B16:
        if (x0 == 0) goto B18;
        TailCall(UnityEngine.RectTransform.set_anchoredPosition);

    B18:
        UnresolvedCall();
    }

    public bool get_EnableMarquee()
    {
        return Result();
    }

    public Func<RectTransform, float> get_GetMarqueeTargetWidthHandler()
    {
        return Result();
    }

    public bool get_IsMarqueeGroup()
    {
        return Result();
    }

    public bool get_IsMove()
    {
        return Result();
    }

    public bool get_IsPlay()
    {
        return Result();
    }

    public Action get_OnCompleted()
    {
        return Result();
    }

    public void set_EnableMarquee(bool value)
    {
        // cmp w8, #0
        // ccmp w1, #0, #4, eq
        if (ArmCondition.EQ) goto B2;
        UI.UIPartsMarquee.Init(/* … */);

    B2:
        // cmp w8, w19
        if (ArmCondition.EQ) goto B6;
        if (x0 == 0) goto B7;
        _ = UnityEngine.RectTransform.anchoredPosition;
        UI.UIPartsMarquee.GetInitPositionX(/* … */);
        if (x0 == 0) goto B7;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);

    B6:
        TailCall(Sekai.UI.UIPartsMarquee.SetEnabledMask);

    B7:
        UnresolvedCall();
    }

    public void set_GetMarqueeTargetWidthHandler(Func<RectTransform, float> value)
    {
        TailCall(Unresolved);
    }

    public void set_IsMarqueeGroup(bool value)
    {
        return;
    }

    public void set_IsPlay(bool value)
    {
        return;
    }

    public void set_OnCompleted(Action value)
    {
        TailCall(Unresolved);
    }

}
