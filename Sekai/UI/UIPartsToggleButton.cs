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
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B5:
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
        if (x8 == 0) goto B5;
        CallIndirect(x9);

    B5:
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
        if (w8 != 0) goto B10;
        UnresolvedCall();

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
        if (ArmCondition.LT) goto B26;

    B18:
        if (x0 == 0) goto B21;
        CallIndirect(x9);
        // cmp w20, w8
        if (ArmCondition.LT) goto B18;

    B26:
        return;

    B21:
        UnresolvedCall();
    }

}
