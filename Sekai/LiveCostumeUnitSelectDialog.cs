// Sekai.LiveCostumeUnitSelectDialog
namespace Sekai;

class LiveCostumeUnitSelectDialog
{
    public LiveCostumeUnitSelectDialog()
    {
        TailCall(Sekai.Common1ButtonDialog..ctor);
    }

    private void OnClickCharacter(CharacterSelectCellBase baseCell)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B5;
        // cmp w12, w11
        if (ArmCondition.HS) goto B8;

    B5:
        if (w8 == 0) goto B9;

    B6:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B7:
        return;

    B8:
        // cmp x10, x9
        if (w8 != 0) goto B6;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;

    B10:
        if (x20 == 0) goto B13;
        if (x8 == 0) goto B13;
        CallIndirect(x9);
        CallIndirect(x9);
        return;

    B13:
        UnresolvedCall();
    }

    public void Setup(MasterGameCharacter masterChara)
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B56;
        MasterDataManager.GetMasterUnitProfileMap(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x21 == 0) goto B57;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (w8 == 0) goto B9;
        if (x22 != 0) goto B98;
        goto B10;

    B9:
        UnresolvedCall();
        if (x22 != 0) goto B98;

    B10:
        if (w9 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B98:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B58;
        if (x9 == 0) goto B99;

    B16:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B19;
        if (ArmCondition.NE) goto B16;

    B99:
        UnresolvedCall();
        goto B100;

    B19:

    B100:
        CallIndirect(x9);

    B21:
        if (x22 == 0) goto B52;
        if (x9 == 0) goto B26;

    B24:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B27;
        if (ArmCondition.NE) goto B24;

    B26:
        UnresolvedCall();
        goto B28;

    B27:

    B28:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B41;
        if (x22 == 0) goto B53;
        if (x9 == 0) goto B34;

    B32:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B35;
        if (ArmCondition.NE) goto B32;

    B34:
        UnresolvedCall();
        goto B36;

    B35:

    B36:
        CallIndirect(x8);
        if (x0 == 0) goto B55;
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if (x0 == 0) goto B54;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B51;
        // cmp x9, x8
        if (ArmCondition.NE) goto B51;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        _ = UnityEngine.RectTransform.sizeDelta;
        _ = MasterUnitProfile.UnitType;
        LiveCostumeCharacterSelectCell.SetupSubUnit(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        goto B21;

    B41:
        if (x20 == 0) goto B49;

    B42:
        if (x9 == 0) goto B46;

    B44:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B47;
        if (ArmCondition.NE) goto B44;

    B46:
        UnresolvedCall();
        goto B48;

    B47:

    B48:
        CallIndirect(x8);

    B49:
        if (x19 != 0) goto B59;

    B50:
        return;

    B51:
        UnresolvedCall();
        goto B95;

    B52:
        UnresolvedCall();
        goto B95;

    B53:
        UnresolvedCall();
        goto B95;

    B54:
        UnresolvedCall();
        goto B95;

    B55:
        UnresolvedCall();
        goto B95;

    B56:
        UnresolvedCall();
        goto B95;

    B57:
        UnresolvedCall();
        goto B95;

    B58:
        UnresolvedCall();
        goto B95;

    B59:
        UnresolvedCall();
        goto B95;
        goto B70;
        goto B70;
        goto B70;
        goto B70;
        goto B70;
        goto B70;
        goto B70;
        goto B70;
        goto B70;
        goto B70;

    B70:
        goto B89;
        goto B84;
        goto B84;
        goto B84;
        goto B84;
        goto B84;
        goto B84;
        goto B84;
        goto B84;
        goto B84;
        goto B84;
        goto B84;
        goto B84;
        goto B84;

    B84:
        // cmp w19, #1
        if (ArmCondition.NE) goto B88;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B42;
        goto B49;

    B88:
        UnresolvedCall();

    B89:
        // cmp w19, #1
        if (ArmCondition.NE) goto B96;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B94;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B93;
        UnresolvedCall();

    B93:
        CP.LogUtility.LogException(/* … */);
        goto B50;

    B94:
        UnresolvedCall();
        UnresolvedCall();

    B95:
        UnresolvedCall();

    B96:
        UnresolvedCall();
        UnresolvedCall();
    }

    public Action<MasterGameCharacter, UnitType> get_OnSelectCharacter()
    {
        return Result();
    }

    public void set_OnSelectCharacter(Action<MasterGameCharacter, UnitType> value)
    {
        TailCall(Unresolved);
    }

}
