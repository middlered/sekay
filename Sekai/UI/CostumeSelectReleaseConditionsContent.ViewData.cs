// Sekai.UI.CostumeSelectReleaseConditionsContent.ViewData
namespace Sekai.UI;

class CostumeSelectReleaseConditionsContent.ViewData
{
    public ViewData()
    {
        TailCall(System.Object..ctor);
    }

    public string get_Conditions()
    {
        // Generated implementations: 1, 68 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.EQ) goto B8;
        if (w8 != 0) goto B17;
        if (x8 == 0) goto B18;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        TailCall(Sekai.CostumeUtility.GetReleaseConditionText);

    B8:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        MasterDataManager.GetMasterCardCostume3DList(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x19 == 0) goto B17;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        MasterDataManager.GetMasterCard(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B18;
        if (x0 == 0) goto B18;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        WordingManager.Get(/* … */);
        if (x20 == 0) goto B18;
        _ = MasterGameCharacter.FullName;
        System.String.Format(/* … */);

    B17:
        return Result();

    B18:
        UnresolvedCall();
    }

    public string get_CostumeName()
    {
        TailCall(Sekai.Utility.ResourceBoxUtility.GetResourceName);
    }

    public bool get_ShowsTransitionButton()
    {
        if (x0 == 0) goto B3;
        _ = MasterReleaseCondition.ReleaseConditionType;
        // cmp w0, #5
        if (ArmCondition.NE) goto B3;
        return Result();

    B3:
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        _ = UserCostume3DStatus.Status;
        // cmp w0, #1
        return Result();

    B6:
        UnresolvedCall();
    }

}
