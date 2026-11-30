// Sekai.Mysekai.NPCAvatarEyeDataStore
namespace Sekai.Mysekai;

class NPCAvatarEyeDataStore
{
    static NPCAvatarEyeDataStore()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public static NPCAvatarEyeData FindBy(int index)
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        Mysekai.NPCAvatarEyeDataStore.GetAll(/* … */);
        if (x0 == 0) goto B8;

    B3:
        // cmp w8, w20
        if (ArmCondition.LT) goto B9;
        if ((w20 & (1UL << 31)) != 0) goto B9;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        return Result();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        Mysekai.NPCAvatarEyeDataStore.GetAll(/* … */);
        if (x0 != 0) goto B3;

    B8:
        UnresolvedCall();

    B9:
        System.Int32.ToString(/* … */);
        UnresolvedCall();
        System.String.Concat(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    public static NPCAvatarEyeData FindBy(string name, bool loadFromResources = false)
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B28;
        UnresolvedCall();
        if (w21 == 0) goto B7;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        Mysekai.NPCAvatarEyeDataStore.GetAllFromResource(/* … */);
        goto B10;

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        Mysekai.NPCAvatarEyeDataStore.GetAll(/* … */);

    B10:
        System.String.op_Equality(/* … */);
        if (w0 != 0) goto B22;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B28;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Find(/* … */);
        goto B23;

    B14:
        System.String.Concat(/* … */);
        if (x8 == 0) goto B24;
        if ((w8 & (1UL << 0)) == 0) goto B25;

    B16:
        if (w8 == 0) goto B26;

    B17:
        if ((w8 & (1UL << 0)) != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        CP.LogUtility.LogError(/* … */);

    B22:

    B23:
        return Result();

    B24:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B25:
        UnresolvedCall();
        if (w8 != 0) goto B17;

    B26:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B18;
        goto B19;

    B28:
        UnresolvedCall();
    }

    public static List<NPCAvatarEyeData> GetAll()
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
        Mysekai.NPCAvatarEyeDataStore.TryCache(/* … */);
        if (w8 != 0) goto B5;
        goto B14;

    B13:
        UnresolvedCall();
        Mysekai.NPCAvatarEyeDataStore.TryCache(/* … */);
        if (w8 != 0) goto B5;

    B14:
        UnresolvedCall();
        if (x8 != 0) goto B6;

    B15:
        UnresolvedCall();
    }

    public static List<NPCAvatarEyeData> GetAllFromResource()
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

    public static UniTask<NPCAvatarEyeData> get_DefaultPattern()
    {
        // Generated implementations: 1, 256 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        if (x20 == 0) goto B8;

    B3:
        if (w8 != 0) goto B5;

    B4:
        UnresolvedCall();

    B5:
        Cysharp.Threading.Tasks.UniTask.Create<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        if (x20 != 0) goto B3;

    B8:
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B5;
        goto B4;
    }

    // Generated implementations without a unique parent method: 4.
}
