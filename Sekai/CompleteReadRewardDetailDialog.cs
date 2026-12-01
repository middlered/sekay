// Sekai.CompleteReadRewardDetailDialog
namespace Sekai;

class CompleteReadRewardDetailDialog
{
    public CompleteReadRewardDetailDialog()
    {
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.DialogBase..ctor);
    }

    public void Setup()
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
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B62;
        UserDataManager.GetObtainedStoryMissionCount(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x21 == 0) goto B62;
        CallIndirect(x9);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B62;
        MasterDataManager.GetMasterStoryMissions(/* … */);
        if (w8 == 0) goto B9;
        if (x22 == 0) goto B10;

    B7:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B81;
        goto B62;

    B9:
        UnresolvedCall();
        if (x22 != 0) goto B7;

    B10:
        if (w9 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B62;

    B81:
        if (x9 == 0) goto B82;

    B15:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B84;
        if (ArmCondition.NE) goto B15;

    B82:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B20;
        goto B40;

    B84:
        CallIndirect(x9);
        if (x0 == 0) goto B40;

    B20:

    B21:
        if (x9 == 0) goto B25;

    B23:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B26;
        if (ArmCondition.NE) goto B23;

    B25:
        UnresolvedCall();
        goto B27;

    B26:

    B27:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B41;
        if (x21 == 0) goto B59;
        if (x9 == 0) goto B33;

    B31:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B34;
        if (ArmCondition.NE) goto B31;

    B33:
        UnresolvedCall();
        goto B35;

    B34:

    B35:
        CallIndirect(x8);
        if (x0 == 0) goto B57;
        _ = UnityEngine.Component.gameObject;
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if (x21 == 0) goto B58;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x22 == 0) goto B56;
        // cmp w8, w20
        UIPartsRewardListCell.CreateCell(/* … */);
        if (x0 == 0) goto B60;
        UnresolvedCall();
        if (x21 != 0) goto B21;

    B40:
        UnresolvedCall();
        goto B61;

    B41:
        if (x21 == 0) goto B49;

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
        if (x20 != 0) goto B63;
        // cmp w22, #5
        if (ArmCondition.EQ) goto B52;
        if (w22 != 0) goto B55;

    B52:
        if (x0 == 0) goto B62;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B62;
        UnityEngine.GameObject.SetActive(/* … */);
        CommonPhaseRewardDetailDialog.SetFocusCell(/* … */);

    B55:
        return;

    B56:
        UnresolvedCall();
        goto B61;

    B57:
        UnresolvedCall();
        goto B61;

    B58:
        UnresolvedCall();
        goto B61;

    B59:
        UnresolvedCall();
        goto B61;

    B60:
        UnresolvedCall();

    B61:

    B62:
        UnresolvedCall();

    B63:
        UnresolvedCall();
        goto B86;
        goto B86;
        goto B86;
        goto B86;
        goto B86;
        goto B86;
        goto B86;
        goto B86;
        goto B86;
        goto B86;
        goto B86;
        goto B86;
        goto B86;

    B86:
        // cmp w1, #1
        if (ArmCondition.NE) goto B88;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B42;
        goto B49;

    B88:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

}
