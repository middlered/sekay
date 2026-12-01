// Sekai.Utility.CollectionGachaUtility
namespace Sekai.Utility;

class CollectionGachaUtility
{
    public static float CalcGachaPickRate(int totalWeight, int weight)
    {
        return Result();
    }

    public static int CalcTotalWeight(MasterCustomProfileCollectionGachaDetail[] details, int gachaId)
    {
        if (x0 == 0) goto B9;
        // cmp w9, #1
        if (ArmCondition.LT) goto B8;
        goto B4;

    B3:
        if (ArmCondition.EQ) goto B7;

    B4:
        if (x10 == 0) goto B9;
        // cmp w11, w1
        if (ArmCondition.NE) goto B3;
        goto B3;

    B7:
        return Result();

    B8:
        return Result();

    B9:
        UnresolvedCall();
    }

    public static MasterCustomProfileCollectionGachaBehavior[] FindMasterCustomProfileCollectionGachaBehaviourByGachaId(int gachaId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        _ = MasterDataManager.CustomProfileCollectionGacha;
        if (x0 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B7;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B8;
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public static MasterCustomProfileCollectionGachaBehavior FindMasterCustomProfileCollectionGachaBehaviourById(int id)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        _ = MasterDataManager.CustomProfileCollectionGacha;
        if (x0 == 0) goto B24;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B24;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B6:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B20;
        if ((w9 & (1UL << 0)) != 0) goto B36;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B36:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B25;
        if (x9 == 0) goto B26;
        // cmp w8, #1
        if (ArmCondition.LT) goto B6;

    B16:
        if (x20 == 0) goto B23;
        // cmp w10, w19
        if (ArmCondition.EQ) goto B21;
        if (ArmCondition.NE) goto B16;
        goto B6;

    B20:

    B21:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B22:
        return Result();

    B23:
        UnresolvedCall();
        goto B27;

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
        goto B27;

    B26:
        UnresolvedCall();

    B27:
        goto B31;
        goto B31;
        goto B31;
        goto B31;

    B31:
        // cmp w1, #1
        if (ArmCondition.NE) goto B35;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B34;
        goto B22;

    B34:
        UnresolvedCall();

    B35:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static MasterCustomProfileCollectionGacha FindMasterCustomProfileCollectionGachaById(int id)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        _ = MasterDataManager.CustomProfileCollectionGacha;
        if (x0 == 0) goto B7;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        return Result();

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    public static MasterCustomProfileCollectionGachaDetail[] FindMasterCustomProfileCollectionGachaDetailByGachaId(int gachaId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        _ = MasterDataManager.CustomProfileCollectionGacha;
        if (x0 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B7;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B8;
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public static MasterCustomProfileCollectionGachaDetail FindMasterCustomProfileCollectionGachaDetailById(int id)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        _ = MasterDataManager.CustomProfileCollectionGacha;
        if (x0 == 0) goto B24;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B24;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B6:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B20;
        if ((w9 & (1UL << 0)) != 0) goto B36;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B36:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B25;
        if (x9 == 0) goto B26;
        // cmp w8, #1
        if (ArmCondition.LT) goto B6;

    B16:
        if (x20 == 0) goto B23;
        // cmp w10, w19
        if (ArmCondition.EQ) goto B21;
        if (ArmCondition.NE) goto B16;
        goto B6;

    B20:

    B21:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B22:
        return Result();

    B23:
        UnresolvedCall();
        goto B27;

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
        goto B27;

    B26:
        UnresolvedCall();

    B27:
        goto B31;
        goto B31;
        goto B31;
        goto B31;

    B31:
        // cmp w1, #1
        if (ArmCondition.NE) goto B35;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B34;
        goto B22;

    B34:
        UnresolvedCall();

    B35:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static List<MasterCustomProfileCollectionGacha> FindMasterCustomProfileCollectionGachasByDate(long checkAt)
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B28;
        _ = MasterDataManager.CustomProfileCollectionGacha;
        if (x0 == 0) goto B28;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B28;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B6:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B23;
        if ((w9 & (1UL << 0)) != 0) goto B40;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B40:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B25;
        if (x22 == 0) goto B16;
        if (w8 != 0) goto B20;

    B15:
        UnresolvedCall();
        goto B20;

    B16:
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        TimeUtility.IsPassedTime(/* … */);
        if (w0 == 0) goto B6;
        if (w8 == 0) goto B15;

    B20:
        TimeUtility.IsWithinTime(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        if (x19 == 0) goto B26;
        UnresolvedCall();
        goto B6;

    B23:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B24:
        return Result();

    B25:
        UnresolvedCall();
        goto B27;

    B26:
        UnresolvedCall();

    B27:

    B28:
        UnresolvedCall();
        goto B41;
        goto B41;
        goto B41;
        goto B41;
        goto B41;
        goto B41;
        goto B41;
        goto B41;

    B41:
        // cmp w1, #1
        if (ArmCondition.NE) goto B44;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B24;
        UnresolvedCall();

    B44:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

}
