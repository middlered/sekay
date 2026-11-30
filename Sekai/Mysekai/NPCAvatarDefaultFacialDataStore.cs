// Sekai.Mysekai.NPCAvatarDefaultFacialDataStore
namespace Sekai.Mysekai;

class NPCAvatarDefaultFacialDataStore
{
    static NPCAvatarDefaultFacialDataStore()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public static NPCAvatarDefaultFacialData FindBy(int characterUnitId)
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B12;
        if (w8 == 0) goto B8;
        Mysekai.NPCAvatarDefaultFacialDataStore.GetAll(/* … */);
        if (x0 == 0) goto B9;

    B5:
        // cmp w9, w8
        if (ArmCondition.LT) goto B10;
        if ((w8 & (1UL << 31)) != 0) goto B10;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B8:
        UnresolvedCall();
        Mysekai.NPCAvatarDefaultFacialDataStore.GetAll(/* … */);
        if (x0 != 0) goto B5;

    B9:
        goto B11;

    B10:

    B11:
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B12:
        UnresolvedCall();
    }

    public static NPCAvatarDefaultFacialData FindBy(int characterUnitId, bool loadFromResources = false)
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B26;
        if (w20 == 0) goto B7;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        Mysekai.NPCAvatarDefaultFacialDataStore.GetAllFromResource(/* … */);
        goto B10;

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        Mysekai.NPCAvatarDefaultFacialDataStore.GetAll(/* … */);

    B10:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B26;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Find(/* … */);
        goto B21;

    B13:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B22;
        if ((w8 & (1UL << 0)) == 0) goto B23;

    B15:
        if (w8 == 0) goto B24;

    B16:
        if ((w8 & (1UL << 0)) != 0) goto B18;

    B17:
        UnresolvedCall();

    B18:
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        CP.LogUtility.LogError(/* … */);

    B21:
        return Result();

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B23:
        UnresolvedCall();
        if (w8 != 0) goto B16;

    B24:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B17;
        goto B18;

    B26:
        UnresolvedCall();
    }

    public static List<NPCAvatarDefaultFacialData> GetAll()
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B2:
        if (w8 == 0) goto B9;

    B3:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B10;

    B4:
        if (w8 == 0) goto B14;

    B5:
        if (x8 == 0) goto B15;

    B6:
        return Result();

    B7:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B4;

    B10:
        if (w8 == 0) goto B13;
        Mysekai.NPCAvatarDefaultFacialDataStore.TryCache(/* … */);
        if (w8 != 0) goto B5;
        goto B14;

    B13:
        UnresolvedCall();
        Mysekai.NPCAvatarDefaultFacialDataStore.TryCache(/* … */);
        if (w8 != 0) goto B5;

    B14:
        UnresolvedCall();
        if (x8 != 0) goto B6;

    B15:
        UnresolvedCall();
    }

    public static List<NPCAvatarDefaultFacialData> GetAllFromResource()
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B2:
        if (w8 == 0) goto B9;

    B3:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B10;

    B4:
        if (w8 == 0) goto B13;

    B5:
        if (x8 == 0) goto B14;

    B6:
        return Result();

    B7:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B4;

    B10:
        UnityEngine.Resources.Load<object>(/* … */);
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        if (w8 != 0) goto B5;

    B13:
        UnresolvedCall();
        if (x8 != 0) goto B6;

    B14:
        UnresolvedCall();
    }

    private static void TryCache()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B12;

    B8:
        UnityEngine.ScriptableObject.CreateInstance<object>(/* … */);
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        TailCall(Unresolved);

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B8;

    B12:
        return;
    }

    // Generated implementations without a unique parent method: 3.
}
