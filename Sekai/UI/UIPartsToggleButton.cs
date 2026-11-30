// Sekai.UI.UIPartsToggleButton
namespace Sekai.UI;

class UIPartsToggleButton
{
    public UIPartsToggleButton()
    {
        TailCall(Sekai.UIPartsToggleBase..ctor);
    }

    public void Setup(UIPartsToggleBase.State state, Action<bool> onToggleChanged)
    {
        // Generated implementations: 2, 116 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UIPartsToggleBase.Setup(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);
    }

    private void ToggleChanged(bool isOn)
    {
        if (x8 == 0) goto B2;
        CallIndirect(x9);

    B2:
        return;
    }

    protected override void UpdateView(UIPartsToggleBase.State state)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B21;
        // cmp w20, #0
        UnityEngine.Behaviour.set_enabled(/* … */);
        // cmp w20, #2
        if (ArmCondition.NE) goto B7;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        goto B10;

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:

    B10:
        if (x20 == 0) goto B21;
        // cmp w8, #1
        if (ArmCondition.LT) goto B15;

    B13:
        if (x0 == 0) goto B21;
        UI.GraphicButtonTapEffect.SetDefaultColor(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B13;

    B15:
        if (x19 == 0) goto B21;
        // cmp w8, #1
        if (ArmCondition.LT) goto B20;

    B18:
        if (x0 == 0) goto B21;
        CallIndirect(x9);
        // cmp w20, w8
        if (ArmCondition.LT) goto B18;

    B20:
        return;

    B21:
        UnresolvedCall();
    }

}
