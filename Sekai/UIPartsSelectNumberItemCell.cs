// Sekai.UIPartsSelectNumberItemCell
namespace Sekai;

class UIPartsSelectNumberItemCell
{
    public UIPartsSelectNumberItemCell()
    {
        TailCall(Sekai.UI.ListViewItem..ctor);
    }

    private void ChangeItemSelectNum(int delta)
    {
        if (x8 == 0) goto B3;
        CallIndirect(x9);
        if (x8 == 0) goto B3;
        // cmp w9, w0
        // cmp w9, #0
        CP.SystemUtility.SafeCallback(/* … */);
        TailCall(Sekai.UIPartsSelectNumberItemCell.UpdateItemSelectNumDisplay);

    B3:
        UnresolvedCall();
    }

    protected virtual void DecrementSelectNum()
    {
        if (x8 == 0) goto B3;
        CallIndirect(x9);
        if (x8 == 0) goto B3;
        // cmp w9, w0
        // cmp w9, #0
        CP.SystemUtility.SafeCallback(/* … */);
        TailCall(Sekai.UIPartsSelectNumberItemCell.UpdateItemSelectNumDisplay);

    B3:
        UnresolvedCall();
    }

    protected virtual int GetItemSelectNumMax()
    {
        if (x8 == 0) goto B2;
        CallIndirect(x9);
        return Result();

    B2:
        UnresolvedCall();
    }

    protected virtual int GetValueChangeNum(float num)
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        // fcmp s0, s1
        CallIndirect(x9);
        // cmp w20, w0
        // cmp w20, #0
        return Result();
    }

    protected virtual void IncrementSelectNum()
    {
        if (x8 == 0) goto B3;
        CallIndirect(x9);
        if (x8 == 0) goto B3;
        // cmp w9, w0
        // cmp w9, #0
        CP.SystemUtility.SafeCallback(/* … */);
        TailCall(Sekai.UIPartsSelectNumberItemCell.UpdateItemSelectNumDisplay);

    B3:
        UnresolvedCall();
    }

    private void OnClickDecrement()
    {
        TailJumpIndirect(x2);
    }

    private void OnClickIncrement()
    {
        TailJumpIndirect(x2);
    }

    public void OnClickMax()
    {
        CallIndirect(x9);
        if (x8 == 0) goto B2;
        CP.SystemUtility.SafeCallback(/* … */);
        TailCall(Sekai.UIPartsSelectNumberItemCell.UpdateItemSelectNumDisplay);

    B2:
        UnresolvedCall();
    }

    public void OnClickMin()
    {
        if (x8 == 0) goto B2;
        CP.SystemUtility.SafeCallback(/* … */);
        TailCall(Sekai.UIPartsSelectNumberItemCell.UpdateItemSelectNumDisplay);

    B2:
        UnresolvedCall();
    }

    private void OnValueChange(float num)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        InputManager.EnableControledTouchCount(/* … */);
        if (w0 == 0) goto B6;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        _ = InputManager.ControledSelectable;
        if ((w0 & (1UL << 0)) == 0) goto B13;

    B6:
        return;

    B13:
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        // fcmp s0, s1
        TailCall(Sekai.UIPartsSelectNumberItemCell.UpdateSelectedNum);

    B12:
        UnresolvedCall();
    }

    private void SetSlider()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x0 == 0) goto B12;
        UnityEngine.UI.Slider.set_minValue(/* … */);
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        UnityEngine.UI.Slider.set_maxValue(/* … */);
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        CallIndirect(x9);
        if (x8 == 0) goto B12;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B12;
        TailCall(UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener);

    B12:
        UnresolvedCall();
    }

    public void Setup(UIPartsSelectNumberItemCell.ViewData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        UIPartsItemThumbnail.Setup(/* … */);
        if (x20 == 0) goto B10;
        if (x21 == 0) goto B10;
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();

    B16:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x21 == 0) goto B10;
        CallIndirect(x9);
        if (x0 == 0) goto B10;
        CallIndirect(x9);
        UIPartsSelectNumberItemCell.SetSlider(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x8 == 0) goto B10;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B10;
        UI.UIPartsNumericInputField.Initialize(/* … */);
        UIPartsSelectNumberItemCell.UpdateItemSelectNumDisplay(/* … */);
        return;

    B10:
        UnresolvedCall();
    }

    private void Update()
    {
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        if (x20 == 0) goto B8;
        if (w8 == 0) goto B11;

    B5:
        TimeUtility.GetCurrentTimestamp(/* … */);
        // cmp x8, x0
        if (ArmCondition.GT) goto B7;

    B6:

    B7:
        return;

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        TimeUtility.GetCurrentTimestamp(/* … */);
        if (w8 != 0) goto B5;

    B11:
        UnresolvedCall();
        TimeUtility.GetCurrentTimestamp(/* … */);
        // cmp x8, x0
        if (ArmCondition.LE) goto B6;
        goto B7;
    }

    protected void UpdateItemSelectNum(int num)
    {
        if (x8 == 0) goto B2;
        CP.SystemUtility.SafeCallback(/* … */);
        TailCall(Sekai.UIPartsSelectNumberItemCell.UpdateItemSelectNumDisplay);

    B2:
        UnresolvedCall();
    }

    public void UpdateItemSelectNumDisplay()
    {
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        CallIndirect(x9);
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        UI.UIPartsNumericInputField.SetNumber(/* … */);
        if (x8 == 0) goto B7;
        System.Int32.ToString(/* … */);
        if (x19 == 0) goto B7;
        UI.CustomTextMesh.SetText(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

    private void UpdateSelectedNum(int num)
    {
        if ((w8 & (1UL << 0)) == 0) goto B27;
        if ((w8 & (1UL << 0)) == 0) goto B28;

    B20:
        if (w8 == 0) goto B17;

    B3:
        CallIndirect(x9);
        _ = UnityEngine.Behaviour.enabled;
        if (w0 == 0) goto B13;
        if (x8 == 0) goto B18;
        // cmp w8, #1
        if (ArmCondition.NE) goto B13;
        if (x8 == 0) goto B18;
        // cmp w20, w8
        if (ArmCondition.EQ) goto B13;
        if ((w8 & (1UL << 0)) != 0) goto B13;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w9 != 0) goto B25;
        UnresolvedCall();

    B25:
        if (x0 == 0) goto B18;
        SoundManager.PlaySEOneShot(/* … */);

    B13:
        if (x8 == 0) goto B18;
        CP.SystemUtility.SafeCallback(/* … */);
        TailCall(Sekai.UIPartsSelectNumberItemCell.UpdateItemSelectNumDisplay);

    B27:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B20;

    B28:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B17:
        UnresolvedCall();
        goto B3;

    B18:
        UnresolvedCall();
    }

}
