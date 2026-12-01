// Sekai.ArchiveVirtualLiveInfoDialog
namespace Sekai;

class ArchiveVirtualLiveInfoDialog
{
    public ArchiveVirtualLiveInfoDialog()
    {
        TailCall(Sekai.Common1ButtonDialog..ctor);
    }

    protected override void Awake()
    {
        DialogBase.Awake(/* … */);
        TailCall(Sekai.ArchiveVirtualLiveInfoDialog.Initialize);
    }

    private void Initialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B76;
        UnityEngine.Transform.GetEnumerator(/* … */);
        goto B5;

    B4:
        UnityEngine.Object.Destroy(/* … */);

    B5:
        if (x20 == 0) goto B69;
        if (x9 == 0) goto B10;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B11;
        if (ArmCondition.NE) goto B8;

    B10:
        UnresolvedCall();
        goto B12;

    B11:

    B12:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B25;
        if (x20 == 0) goto B71;
        if (x9 == 0) goto B18;

    B16:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B19;
        if (ArmCondition.NE) goto B16;

    B18:
        UnresolvedCall();
        goto B20;

    B19:

    B20:
        CallIndirect(x8);
        if (x0 == 0) goto B72;
        // cmp w10, w9
        if (ArmCondition.LO) goto B67;
        // cmp x8, x1
        if (ArmCondition.NE) goto B67;
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B4;
        UnresolvedCall();
        goto B4;

    B25:
        UnresolvedCall();
        if (x0 == 0) goto B33;

    B97:
        if (x9 == 0) goto B98;

    B28:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B31;
        if (ArmCondition.NE) goto B28;

    B98:
        UnresolvedCall();
        goto B99;

    B31:

    B99:
        CallIndirect(x9);

    B33:
        if (x20 != 0) goto B77;
        if (x0 == 0) goto B76;
        UnityEngine.Transform.GetEnumerator(/* … */);
        goto B37;

    B36:
        UnityEngine.Object.Destroy(/* … */);

    B37:
        if (x19 == 0) goto B70;
        if (x9 == 0) goto B42;

    B40:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B43;
        if (ArmCondition.NE) goto B40;

    B42:
        UnresolvedCall();
        goto B44;

    B43:

    B44:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B57;
        if (x19 == 0) goto B73;
        if (x9 == 0) goto B50;

    B48:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B51;
        if (ArmCondition.NE) goto B48;

    B50:
        UnresolvedCall();
        goto B52;

    B51:

    B52:
        CallIndirect(x8);
        if (x0 == 0) goto B74;
        // cmp w10, w9
        if (ArmCondition.LO) goto B68;
        // cmp x8, x1
        if (ArmCondition.NE) goto B68;
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B36;
        UnresolvedCall();
        goto B36;

    B57:
        UnresolvedCall();
        if (x0 == 0) goto B65;

    B100:
        if (x9 == 0) goto B101;

    B60:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B63;
        if (ArmCondition.NE) goto B60;

    B101:
        UnresolvedCall();
        goto B102;

    B63:

    B102:
        CallIndirect(x9);

    B65:
        if (x19 != 0) goto B78;
        return;

    B67:
        UnresolvedCall();
        goto B75;

    B68:
        UnresolvedCall();
        goto B75;

    B69:
        UnresolvedCall();
        goto B75;

    B70:
        UnresolvedCall();
        goto B75;

    B71:
        UnresolvedCall();
        goto B75;

    B72:
        UnresolvedCall();
        goto B75;

    B73:
        UnresolvedCall();
        goto B75;

    B74:
        UnresolvedCall();

    B75:

    B76:
        UnresolvedCall();

    B77:
        UnresolvedCall();

    B78:
        UnresolvedCall();
        goto B88;
        goto B92;
        goto B88;
        goto B92;
        goto B88;
        goto B92;
        goto B88;
        goto B92;
        goto B88;
        goto B92;

    B88:
        // cmp w1, #1
        if (ArmCondition.NE) goto B91;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 != 0) goto B100;
        goto B65;

    B91:
        UnresolvedCall();
        goto B96;

    B92:
        // cmp w1, #1
        if (ArmCondition.NE) goto B95;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 != 0) goto B97;
        goto B33;

    B95:
        UnresolvedCall();

    B96:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetPerformerIcon()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B15;
        if (x24 == 0) goto B15;
        // cmp w8, #1
        if (ArmCondition.LT) goto B14;

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B15;
        if (x0 == 0) goto B15;
        MasterDataManager.GetMasterGameCharacterUnit(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B15;
        if (x0 == 0) goto B15;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (x0 == 0) goto B15;
        _ = UnityEngine.Component.gameObject;
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if (x21 == 0) goto B15;
        _ = MasterGameCharacter.SupportUnitType;
        _ = MasterGameCharacterUnit.UnitType;
        if (x22 == 0) goto B15;
        UIPartsCharacterIcon.Setup(/* … */);
        // cmp w25, w8
        if (ArmCondition.LT) goto B6;

    B14:
        return;

    B15:
        UnresolvedCall();
    }

    private void SetReward()
    {
        // Generated implementations: 1, 44 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B32;
        if (w9 == 0) goto B33;

    B31:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B9;

    B3:
        if (x8 == 0) goto B29;
        // cmp w9, #4
        if (ArmCondition.NE) goto B10;
        if (x0 == 0) goto B29;
        TailCall(UnityEngine.GameObject.SetActive);

    B32:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w9 != 0) goto B31;

    B33:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B9:
        if (x8 == 0) goto B29;

    B10:
        if (w8 == 0) goto B13;
        if (x21 != 0) goto B17;
        goto B14;

    B13:
        UnresolvedCall();
        if (x21 != 0) goto B17;

    B14:
        if (w9 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B17:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 != 0) goto B20;
        if (x8 == 0) goto B29;
        ImprovedLinq.First<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B29;

    B20:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B29;
        MasterDataManager.GetMasterResourceBox(/* … */);
        if (x0 == 0) goto B29;
        if (x21 == 0) goto B29;
        // cmp w8, #1
        if (ArmCondition.LT) goto B28;

    B25:
        if (x0 == 0) goto B29;
        _ = UnityEngine.Component.gameObject;
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if (x0 == 0) goto B29;
        UIPartsRewardConfirmDialogCellItem.Setup(/* … */);
        // cmp x22, x8
        if (ArmCondition.LT) goto B25;

    B28:
        return;

    B29:
        UnresolvedCall();
    }

    public void Setup(MasterVirtualLive master)
    {
        UnresolvedCall();
        ArchiveVirtualLiveInfoDialog.SetReward(/* … */);
        TailCall(Sekai.ArchiveVirtualLiveInfoDialog.SetPerformerIcon);
    }

}
