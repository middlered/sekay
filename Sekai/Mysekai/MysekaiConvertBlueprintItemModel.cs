// Sekai.Mysekai.MysekaiConvertBlueprintItemModel
namespace Sekai.Mysekai;

class MysekaiConvertBlueprintItemModel
{
    public MysekaiConvertBlueprintItemModel(MasterMysekaiConvertItem masterMysekaiConvertItem, MasterMysekaiConvertItemObtainMysekaiBlueprint masterMysekaiConvertItemObtainMysekaiBlueprint, int choiceId = 0)
    {
        CallConstructor<Mysekai.MysekaiConvertItemModelBase>(/* … */);
        if (x21 == 0) goto B3;
        UnresolvedCall();
        if (x8 == 0) goto B4;
        Mysekai.MysekaiConvertBlueprintItemModel.GetItemName(/* … */);
        UnresolvedCall();
        CallIndirect(x9);
        UnresolvedCall();
        Mysekai.MysekaiConvertBlueprintItemModel.GetThumbnailAssetBundleName(/* … */);
        UnresolvedCall();
        TailJumpIndirect(x3);

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentNullException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();

    B4:
        UnresolvedCall();
    }

    private string GetItemName()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #2
        if (ArmCondition.EQ) goto B11;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B8;
        if (w8 != 0) goto B13;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        TailCall(Sekai.WordingManager.Get);

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        TailCall(Sekai.WordingManager.Get);

    B11:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiItemModel>(/* … */);
        if (x19 == 0) goto B14;
        return Result();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();

    B14:
        UnresolvedCall();
    }

    protected override string GetObtainedItemDescription()
    {
        // Generated implementations: 1, 36 bytes total.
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
        // cmp w8, #2
        if (ArmCondition.EQ) goto B14;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B9;
        if (w8 != 0) goto B18;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        WordingManager.Get(/* … */);

    B8:
        return Result();

    B9:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        _ = MasterDataManager.MasterMysekaiConvertItemObtainMysekaiBlueprintChoices;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.First<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        WordingManager.Get(/* … */);
        if (x19 == 0) goto B16;
        goto B17;

    B14:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiItemModel>(/* … */);
        if (x19 == 0) goto B20;
        return Result();

    B16:

    B17:
        System.String.Format(/* … */);
        goto B8;

    B18:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        goto B38;

    B19:
        UnresolvedCall();
        goto B38;

    B20:
        UnresolvedCall();
        goto B38;
        goto B32;
        goto B32;
        goto B32;
        goto B32;
        goto B32;
        goto B32;
        goto B32;
        goto B32;
        goto B32;
        goto B32;
        goto B32;

    B32:
        // cmp w1, #1
        if (ArmCondition.NE) goto B39;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B37;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B36;
        UnresolvedCall();

    B36:
        CP.LogUtility.LogException(/* … */);
        UnresolvedCall();
        return Result();

    B37:
        UnresolvedCall();
        UnresolvedCall();

    B38:
        UnresolvedCall();

    B39:
        UnresolvedCall();
        UnresolvedCall();
    }

    private ValueTuple<string, string> GetThumbnailAssetBundleName()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #2
        if (ArmCondition.EQ) goto B8;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B6;
        if (w8 != 0) goto B12;
        goto B7;

    B6:
        UnresolvedCall();
        System.String.Format(/* … */);

    B7:
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        return Result();

    B8:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiItemModel>(/* … */);
        if (x19 == 0) goto B13;
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        AssetBundleNames.GetMysekaiItemThumbnail(/* … */);
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        return Result();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();

    B13:
        UnresolvedCall();
    }

    public override void Setup(int convertCount)
    {
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B18:
        Mysekai.MysekaiConvertItemModelBase.GetOnceConvertMinutes(/* … */);
        Mysekai.MysekaiConvertItemModelBase.GetConsumedResourceList(/* … */);
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
        // cmp w8, #1
        if (ArmCondition.LT) goto B6;
        _ = Mysekai.MysekaiConvertItemModelBase.EnoughConsumedResources;
        if (x8 != 0) goto B7;
        goto B15;

    B6:
        if (x8 == 0) goto B15;

    B7:
        // cmp w8, #2
        if (ArmCondition.NE) goto B14;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        MasterDataManager.GetMysekaiItem(/* … */);
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B15;
        if (x20 == 0) goto B12;
        UnresolvedCall();
        if (x0 == 0) goto B17;

    B12:
        if (w8 == 0) goto B16;
        UnresolvedCall();
        TailCall(Unresolved);

    B14:
        return;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        UnresolvedCall();
    }

    public bool get_IsRandomBox()
    {
        // cmp w8, #2
        return Result();
    }

    public bool get_IsWhiteBlueprint()
    {
        // cmp w8, #2
        return Result();
    }

}
