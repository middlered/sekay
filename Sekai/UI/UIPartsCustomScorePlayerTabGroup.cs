// Sekai.UI.UIPartsCustomScorePlayerTabGroup
namespace Sekai.UI;

class UIPartsCustomScorePlayerTabGroup
{
    public UIPartsCustomScorePlayerTabGroup()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void OnClickCell(int selectIndex)
    {
        UI.UIPartsCustomScorePlayerTabGroup.SetupCell(/* … */);
        if (x8 == 0) goto B2;
        CallIndirect(x9);

    B2:
        return;
    }

    private void SetCellCallback()
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B10;

    B4:
        // cmp w23, w8
        if (ArmCondition.GE) goto B11;
        UnresolvedCall();
        CallConstructor<UI.UIPartsCustomScorePlayerTabGroup.<>c__DisplayClass13_0>(/* … */);
        if (x20 == 0) goto B10;
        UnresolvedCall();
        if (x8 == 0) goto B10;
        // cmp w23, w9
        if (ArmCondition.HS) goto B12;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B10;
        UI.UIPartsSelectorCellBase<object>.SetCallback(/* … */);
        if (x8 != 0) goto B4;

    B10:
        UnresolvedCall();

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    public void SetSelectedIndex(int selectIndex)
    {
        TailCall(Sekai.UI.UIPartsCustomScorePlayerTabGroup.SetupCell);
    }

    private void SetupCell(int selectIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;

    B3:
        return;

    B4:
        if (x8 == 0) goto B21;
        // cmp w9, #1
        if (ArmCondition.LT) goto B10;

    B7:
        if (x12 == 0) goto B21;
        // cmp w11, w10
        if (x13 == 0) goto B21;
        // cmp w10, w13
        // ccmp w11, w10, #4, ne
        // cmp w9, w10
        if (ArmCondition.NE) goto B7;

    B10:
        if (ArmCondition.LT) goto B14;
        // cmp w10, w9
        if (ArmCondition.HS) goto B22;
        if (x8 == 0) goto B21;

    B14:
        if (x8 == 0) goto B21;

    B16:
        // cmp w10, w9
        if (ArmCondition.GE) goto B3;
        if (x9 == 0) goto B21;
        // cmp w10, w11
        if (ArmCondition.GE) goto B3;
        if (x0 == 0) goto B21;
        CallIndirect(x9);
        if (x8 != 0) goto B16;

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
    }

    public void SetupReuseOrCreate(int defaultIndex, UIPartsCustomScorePlayerSelectorCell.ViewData[] tabDataArray)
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

    B2:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if (w0 == 0) goto B11;
        if (x8 == 0) goto B38;
        if ((w8 & (1UL << 0)) == 0) goto B39;

    B5:
        if (w8 == 0) goto B40;

    B6:
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B7:
        UnresolvedCall();

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        goto B18;

    B11:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if (w0 == 0) goto B19;
        if (x8 == 0) goto B42;
        if ((w8 & (1UL << 0)) == 0) goto B43;

    B14:
        if (w8 == 0) goto B44;

    B15:
        if ((w8 & (1UL << 0)) == 0) goto B45;

    B16:
        if (w8 == 0) goto B46;

    B17:

    B18:
        TailCall(CP.LogUtility.LogError);

    B19:
        UnresolvedCall();
        if (x0 == 0) goto B36;

    B21:
        // cmp w19, w8
        if (ArmCondition.GE) goto B27;
        if (x8 == 0) goto B36;
        if (x0 == 0) goto B36;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B36;
        // cmp w19, w23
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 != 0) goto B21;
        goto B36;

    B27:
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B36;
        if (x8 == 0) goto B36;

    B30:
        // cmp w26, w8
        if (ArmCondition.GE) goto B37;
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x0 == 0) goto B36;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B36;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        if (x8 != 0) goto B30;

    B36:
        UnresolvedCall();

    B37:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        UnresolvedCall();
        UI.UIPartsCustomScorePlayerTabGroup.SetCellCallback(/* … */);
        TailCall(Sekai.UI.UIPartsCustomScorePlayerTabGroup.SetupCell);

    B38:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B39:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B40:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B7;
        goto B8;

    B42:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B43:
        UnresolvedCall();
        if (w8 != 0) goto B15;

    B44:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B45:
        UnresolvedCall();
        if (w8 != 0) goto B17;

    B46:
        UnresolvedCall();
        goto B17;
    }

    public int get_CurrentSelectedIndex()
    {
        return Result();
    }

    public Action<int> get_OnSelectCell()
    {
        return Result();
    }

    private void set_CurrentSelectedIndex(int value)
    {
        return;
    }

    public void set_OnSelectCell(Action<int> value)
    {
        TailCall(Unresolved);
    }

}
