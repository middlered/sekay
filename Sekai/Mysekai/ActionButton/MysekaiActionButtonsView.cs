// Sekai.Mysekai.ActionButton.MysekaiActionButtonsView
namespace Sekai.Mysekai.ActionButton;

class MysekaiActionButtonsView
{
    public MysekaiActionButtonsView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Dispose()
    {
        if (x19 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.LT) goto B5;

    B3:
        if (x0 == 0) goto B6;
        Mysekai.ActionButton.MysekaiActionButtonBase.Dispose(/* … */);
        // cmp w20, w8
        if (ArmCondition.LT) goto B3;

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    public MysekaiActionButtonBase GetView(PlayerActionButtonType actionButtonType)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B4;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    public void HideActionButtonIgnoreAddButtons(List<PlayerActionButtonType> addButtonTypes)
    {
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        if (x22 == 0) goto B13;
        // cmp w8, #1
        if (x19 == 0) goto B10;
        if (ArmCondition.LT) goto B11;
        goto B7;

    B17:
        // cmp w23, w8
        if (ArmCondition.GE) goto B11;

    B7:
        if (x20 == 0) goto B13;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B17;
        CallIndirect(x9);
        goto B17;

    B10:
        if (ArmCondition.GE) goto B12;

    B11:
        return;

    B12:

    B13:
        UnresolvedCall();
    }

    public void HideAllButtons()
    {
        if (x19 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.LT) goto B5;

    B3:
        if (x0 == 0) goto B6;
        CallIndirect(x9);
        // cmp w20, w8
        if (ArmCondition.LT) goto B3;

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    public void HideButton(PlayerActionButtonType type)
    {
        if (x20 == 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.LT) goto B7;
        goto B4;

    B3:
        // cmp w21, w8
        if (ArmCondition.GE) goto B7;

    B4:
        if (x0 == 0) goto B8;
        // cmp w9, w19
        if (ArmCondition.NE) goto B3;
        CallIndirect(x9);
        goto B3;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void OneTimeShowButton(PlayerActionButtonType actionButtonType)
    {
        if (x20 == 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.LT) goto B7;
        goto B4;

    B3:
        // cmp w21, w8
        if (ArmCondition.GE) goto B7;

    B4:
        if (x0 == 0) goto B8;
        // cmp w9, w19
        if (ArmCondition.NE) goto B3;
        CallIndirect(x9);
        goto B3;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void SetChangeButton(bool flag)
    {
        if (x20 == 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.LT) goto B7;
        goto B4;

    B3:
        // cmp w21, w8
        if (ArmCondition.GE) goto B7;

    B4:
        if (x0 == 0) goto B8;
        // cmp w9, #0xc
        if (ArmCondition.NE) goto B3;
        CallIndirect(x9);
        goto B3;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void ShowAddButtonOnly(List<PlayerActionButtonType> modelAddButtonTypes)
    {
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        if (x22 == 0) goto B12;
        // cmp w8, #1
        if (x19 == 0) goto B9;
        if (ArmCondition.LT) goto B10;

    B6:
        if (x20 == 0) goto B12;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        CallIndirect(x9);
        // cmp w23, w8
        if (ArmCondition.LT) goto B6;
        goto B10;

    B9:
        if (ArmCondition.GE) goto B11;

    B10:
        return;

    B11:

    B12:
        UnresolvedCall();
    }

    public void ShowButton(PlayerActionButtonType actionButtonType, List<PlayerActionButtonType> addButtonTypes)
    {
        if (x22 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.LT) goto B5;

    B3:
        if (x0 == 0) goto B6;
        // cmp w8, w21
        CallIndirect(x9);
        // cmp w23, w8
        if (ArmCondition.LT) goto B3;

    B5:
        TailCall(Sekai.Mysekai.ActionButton.MysekaiActionButtonsView.UpdateAddButtons);

    B6:
        UnresolvedCall();
    }

    public void UpdateAddButtons(List<PlayerActionButtonType> addButtonTypes)
    {
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        if (x22 == 0) goto B13;
        // cmp w8, #1
        if (x19 == 0) goto B10;
        if (ArmCondition.LT) goto B11;
        goto B7;

    B17:
        // cmp w23, w8
        if (ArmCondition.GE) goto B11;

    B7:
        if (x20 == 0) goto B13;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;
        CallIndirect(x9);
        goto B17;

    B10:
        if (ArmCondition.GE) goto B12;

    B11:
        return;

    B12:

    B13:
        UnresolvedCall();
    }

    public void UpdateButtonsView(IReadOnlyList<PlayerActionButtonType> disableActionButtonTypes)
    {
        if (x20 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.LT) goto B5;

    B3:
        if (x0 == 0) goto B6;
        CallIndirect(x9);
        // cmp w21, w8
        if (ArmCondition.LT) goto B3;

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    public MysekaiActionButtonBase[] get_ActionButtonBases()
    {
        return Result();
    }

}
