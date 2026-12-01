// Sekai.UIPartsCheckBox
namespace Sekai;

class UIPartsCheckBox
{
    public UIPartsCheckBox()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void OnValueChanged(bool isOn)
    {
        if (x8 == 0) goto B4;
        UIPartsCheckBox.set_Check(/* … */);
        if (x8 == 0) goto B3;
        CallIndirect(x9);

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    public void SetCheckValueByToggleEnabled()
    {
        if (x0 == 0) goto B2;
        _ = UnityEngine.Behaviour.enabled;
        return;

    B2:
        UnresolvedCall();
    }

    public void SetEnableToggle(bool enabled)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B5:
        UnresolvedCall();
    }

    public bool get_Check()
    {
        return Result();
    }

    public bool get_CheckDefaultValue()
    {
        return Result();
    }

    public Action<bool> get_OnCheckValueChanged()
    {
        return Result();
    }

    public Action get_OnPointerClickAction()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public CustomToggle get_Toggle()
    {
        return Result();
    }

    public void set_Check(bool value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        UnityEngine.GameObject.SetActive(/* … */);

    B4:
        if (w8 == 0) goto B8;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B9;

    B6:
        if (x0 == 0) goto B10;
        TailCall(UnityEngine.UI.Toggle.set_isOn);

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    public void set_CheckDefaultValue(bool value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        UnityEngine.GameObject.SetActive(/* … */);

    B4:
        if (w8 == 0) goto B8;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B9;

    B6:
        if (x0 == 0) goto B10;
        TailCall(UnityEngine.UI.Toggle.SetIsOnWithoutNotify);

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    public void set_OnCheckValueChanged(Action<bool> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnPointerClickAction(Action value)
    {
        if (x8 == 0) goto B5;
        TailCall(Unresolved);

    B5:
        UnresolvedCall();
    }

}
