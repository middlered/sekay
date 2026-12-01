// Sekai.Mysekai.MysekaiConvertNormalItemModel
namespace Sekai.Mysekai;

class MysekaiConvertNormalItemModel
{
    public MysekaiConvertNormalItemModel(MasterMysekaiConvertItem masterMysekaiConvertItem)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<Mysekai.MysekaiConvertItemModelBase>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B5;
        if (x0 == 0) goto B5;
        MasterDataManager.GetMasterResourceBox(/* … */);
        UnresolvedCall();
        TailJumpIndirect(x3);

    B5:
        UnresolvedCall();
    }

    protected override string GetObtainedItemDescription()
    {
        if (x0 == 0) goto B7;
        _ = MasterResourceBox.HasMultipleDetails;
        if (w0 == 0) goto B4;
        if (x8 == 0) goto B7;
        return Result();

    B4:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        Utility.ResourceBoxUtility.GetResourceDescription(/* … */);
        return Result();

    B7:
        UnresolvedCall();
    }

    public override void Setup(int convertCount)
    {
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        Mysekai.MysekaiConvertItemModelBase.GetOnceConvertMinutes(/* … */);
        Mysekai.MysekaiConvertItemModelBase.GetConsumedResourceList(/* … */);
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
        // cmp w8, #1
        if (ArmCondition.LT) goto B6;
        _ = Mysekai.MysekaiConvertItemModelBase.EnoughConsumedResources;
        Utility.ResourceBoxUtility.GetResources(/* … */);
        if (x0 != 0) goto B7;
        goto B18;

    B6:
        Utility.ResourceBoxUtility.GetResources(/* … */);
        if (x0 == 0) goto B18;

    B7:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B18;
        _ = MasterResourceBox.HasMultipleDetails;
        if (w0 == 0) goto B11;
        if (x8 == 0) goto B18;
        UnresolvedCall();
        goto B17;

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        Utility.ResourceBoxUtility.GetResourceName(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B18;

    B17:
        CallIndirect(x9);
        UnresolvedCall();
        return;

    B18:
        UnresolvedCall();
    }

}
