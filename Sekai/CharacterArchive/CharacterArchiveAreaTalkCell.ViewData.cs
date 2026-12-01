// Sekai.CharacterArchive.CharacterArchiveAreaTalkCell.ViewData
namespace Sekai.CharacterArchive;

class CharacterArchiveAreaTalkCell.ViewData
{
    public ViewData(int AreaTalkId)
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

    B2:
        CallConstructor<System.Object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B46;
        MasterDataManager.GetMasterActionSet(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B46;
        UnresolvedCall();
        if (x8 == 0) goto B46;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B46;
        UserDataManager.GetUserActionSets(/* … */);
        if (x0 == 0) goto B18;
        // cmp w8, #1
        if (ArmCondition.LT) goto B18;
        goto B11;

    B10:
        // cmp w22, w8
        if (ArmCondition.GE) goto B18;

    B11:
        if (x9 == 0) goto B46;
        if (x10 == 0) goto B46;
        // cmp w11, w10
        if (ArmCondition.NE) goto B10;
        System.String.op_Equality(/* … */);
        if (w0 != 0) goto B17;
        if ((w8 & (1UL << 0)) != 0) goto B18;
        goto B10;

    B17:

    B18:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x8 == 0) goto B46;
        if (x24 == 0) goto B46;
        // cmp w8, #1
        if (x21 == 0) goto B44;
        if (ArmCondition.LT) goto B25;

    B23:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B46;
        MasterDataManager.GetMasterCharacter2D(/* … */);
        UnresolvedCall();
        // cmp x26, x8
        if (ArmCondition.LT) goto B23;

    B25:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        if (x22 != 0) goto B53;
        if (w9 != 0) goto B30;
        UnresolvedCall();

    B30:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B53:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B33;
        goto B40;

    B33:
        if (x8 == 0) goto B46;
        if (w9 == 0) goto B56;
        TimeUtility.IsPassedCurrentTime(/* … */);
        if (w0 == 0) goto B39;

    B36:
        if (x0 == 0) goto B46;
        _ = MasterActionSet.ArchiveDisplayType;
        // cmp w0, #1
        goto B40;

    B56:
        UnresolvedCall();
        TimeUtility.IsPassedCurrentTime(/* … */);
        if (w0 != 0) goto B36;

    B39:

    B40:
        if (x0 == 0) goto B46;
        _ = MasterActionSet.ArchiveDisplayType;
        // cmp w0, #2
        if (ArmCondition.NE) goto B43;

    B43:
        return Result();

    B44:
        if (ArmCondition.LT) goto B46;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B47;

    B46:
        UnresolvedCall();

    B47:
        MasterDataManager.GetMasterCharacter2D(/* … */);
        UnresolvedCall();
    }

}
