// Sekai.RewardUtility
namespace Sekai;

class RewardUtility
{
    public static string GetDialogRewardMessage(List<UserResource> resources, int startIndex, int endIndex)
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w20, w19
        if (ArmCondition.GE) goto B54;
        if (x21 == 0) goto B55;
        goto B7;

    B5:

    B6:
        System.String.Concat(/* … */);
        // cmp w19, w20
        if (ArmCondition.EQ) goto B54;

    B7:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        Utility.ResourceBoxUtility.GetResourceName(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B55;
        <PrivateImplementationDetails>.ComputeStringHash(/* … */);
        // cmp w0, w26
        if (ArmCondition.HI) goto B14;
        // cmp w0, w8
        if (ArmCondition.EQ) goto B31;
        // cmp w0, w8
        if (ArmCondition.EQ) goto B58;
        // cmp w0, w26
        if (ArmCondition.NE) goto B47;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        goto B47;

    B14:
        // cmp w0, w8
        if (ArmCondition.HI) goto B27;
        // cmp w0, w8
        if (ArmCondition.EQ) goto B37;
        // cmp w0, w8
        if (ArmCondition.NE) goto B47;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B47;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B55;
        CharacterUtility.GetMasterGameCharacter(/* … */);
        UnresolvedCall();
        if (x24 == 0) goto B55;
        if (x0 == 0) goto B55;
        if (x24 == 0) goto B23;
        UnresolvedCall();
        if (x0 == 0) goto B57;

    B23:
        if (w8 == 0) goto B56;
        UnresolvedCall();
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        WordingManager.GetFormat(/* … */);
        goto B47;

    B27:
        // cmp w0, w8
        if (ArmCondition.EQ) goto B39;
        // cmp w0, w8
        if (ArmCondition.NE) goto B47;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        goto B47;

    B58:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        goto B47;

    B31:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B47;
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:
        WordingManager.Get(/* … */);
        goto B6;

    B37:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        goto B47;

    B39:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B47;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B55;
        UserDataManager.HasPurchasedAnyColorfulPass(/* … */);
        if (w0 == 0) goto B51;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B55;
        if (x8 == 0) goto B55;
        if (x24 == 0) goto B55;
        MasterDataManager.GetMasterColorfulPass(/* … */);
        if (x0 == 0) goto B55;
        goto B52;

    B47:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B55;

    B49:
        UnresolvedCall();
        System.String.Format(/* … */);
        System.String.Concat(/* … */);
        // cmp w19, w20
        if (ArmCondition.NE) goto B7;
        goto B54;

    B51:

    B52:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B55;
        goto B49;

    B54:
        return Result();

    B55:
        UnresolvedCall();

    B56:
        UnresolvedCall();

    B57:
        UnresolvedCall();
        UnresolvedCall();
    }

}
