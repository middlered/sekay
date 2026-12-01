// Sekai.Mysekai.MysekaiConvertRecordItemModel
namespace Sekai.Mysekai;

class MysekaiConvertRecordItemModel
{
    public MysekaiConvertRecordItemModel(MasterMysekaiConvertItem masterMysekaiConvertItem, MasterMysekaiConvertItemObtainMysekaiMusicRecord masterMysekaiConvertItemObtainMysekaiMusicRecord, int choiceId = 0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B20:
        CallConstructor<Mysekai.MysekaiConvertItemModelBase>(/* … */);
        if (x21 == 0) goto B15;
        UnresolvedCall();
        if (x8 == 0) goto B16;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B6;
        if (w8 != 0) goto B17;
        if (w8 != 0) goto B8;
        goto B7;

    B6:
        if (w8 != 0) goto B8;

    B7:
        UnresolvedCall();

    B8:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        CallIndirect(x9);
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.EQ) goto B13;
        if (w8 != 0) goto B17;
        goto B14;

    B13:
        UnresolvedCall();
        System.String.Format(/* … */);

    B14:
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallIndirect(x9);
        return Result();

    B15:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentNullException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();

    B16:
        UnresolvedCall();

    B17:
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

    B2:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B8;
        if (w8 != 0) goto B13;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        WordingManager.Get(/* … */);

    B7:
        return Result();

    B8:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        _ = MasterDataManager.MasterMysekaiMusicRecordCategories;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.First<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        WordingManager.Get(/* … */);
        if (x19 == 0) goto B15;
        System.String.Format(/* … */);
        goto B7;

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
        goto B33;

    B14:
        UnresolvedCall();
        goto B33;

    B15:
        UnresolvedCall();
        goto B33;
        goto B27;
        goto B27;
        goto B27;
        goto B27;
        goto B27;
        goto B27;
        goto B27;
        goto B27;
        goto B27;
        goto B27;
        goto B27;

    B27:
        // cmp w1, #1
        if (ArmCondition.NE) goto B34;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B32;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        CP.LogUtility.LogException(/* … */);
        UnresolvedCall();
        return Result();

    B32:
        UnresolvedCall();
        UnresolvedCall();

    B33:
        UnresolvedCall();

    B34:
        UnresolvedCall();
        UnresolvedCall();
    }

    public override void Setup(int convertCount)
    {
        Mysekai.MysekaiConvertItemModelBase.GetOnceConvertMinutes(/* … */);
        Mysekai.MysekaiConvertItemModelBase.GetConsumedResourceList(/* … */);
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;
        // cmp w8, #1
        if (ArmCondition.LT) goto B4;
        _ = Mysekai.MysekaiConvertItemModelBase.EnoughConsumedResources;
        if (x8 != 0) goto B5;

    B3:
        UnresolvedCall();

    B4:
        if (x8 == 0) goto B3;

    B5:
        return;
    }

    public MysekaiConvertItemObtainMysekaiMusicRecordType get_ObtainMysekaiMusicRecordType()
    {
        return Result();
    }

    public ValueTuple<string, string> get_ThumbnailAssetBundleName()
    {
        return Result();
    }

}
