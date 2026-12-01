// Sekai.MusicScoreMaker.Ingame.Utilities.ClipboardCacheManager
namespace Sekai.MusicScoreMaker.Ingame.Utilities;

class ClipboardCacheManager
{
    private ClipboardCacheManager()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(System.Object..ctor);
    }

    public void AddCache(ClipboardCacheData cache)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B27;
        if (w8 == 0) goto B8;
        if ((w8 & (1UL << 0)) == 0) goto B9;

    B5:
        if (w8 == 0) goto B10;

    B6:
        if (x8 != 0) goto B11;
        goto B28;

    B8:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B9:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B10:
        UnresolvedCall();
        if (x8 == 0) goto B28;

    B11:
        if (x0 == 0) goto B28;
        goto B14;

    B13:
        if (x0 == 0) goto B28;

    B14:
        // cmp w8, w24
        // ccmp w8, #1, #8, ge
        if (ArmCondition.LT) goto B26;
        goto B18;

    B16:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);

    B17:
        if (x0 == 0) goto B28;

    B18:
        // cmp w21, w8
        if (ArmCondition.GE) goto B24;
        if (x22 == 0) goto B16;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B28;
        System.String.Compare(/* … */);
        if ((w0 & (1UL << 31)) == 0) goto B17;
        if (x0 != 0) goto B16;
        goto B28;

    B24:
        if (x22 == 0) goto B13;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);
        goto B13;

    B26:
        UnresolvedCall();
        MusicScoreMaker.Ingame.Utilities.ClipboardCacheManager.Save(/* … */);

    B27:
        return;

    B28:
        UnresolvedCall();
    }

    public void ClearAll()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B8;
        UnresolvedCall();
        if (w0 == 0) goto B7;
        // cmp w2, #1
        if (ArmCondition.LT) goto B6;
        System.Array.Clear(/* … */);

    B6:
        TailCall(Sekai.MusicScoreMaker.Ingame.Utilities.ClipboardCacheManager.Save);

    B7:
        TailCall(Sekai.MusicScoreMaker.Ingame.Utilities.ClipboardCacheManager.Save);

    B8:
        UnresolvedCall();
    }

    public IReadOnlyList<ClipboardCacheData> GetAllCaches()
    {
        // Generated implementations: 1, 40 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B18;
        UnresolvedCall();
        if (w0 == 0) goto B6;
        // cmp w2, #1
        if (ArmCondition.LT) goto B7;
        System.Array.Clear(/* … */);
        goto B7;

    B6:

    B7:
        if (x0 == 0) goto B18;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        if (w8 == 0) goto B12;
        if (x21 == 0) goto B13;

    B10:
        if (x20 != 0) goto B16;
        goto B18;

    B12:
        UnresolvedCall();
        if (x21 != 0) goto B10;

    B13:
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<System.Comparison<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B18;

    B16:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Sort(/* … */);
        if (x0 == 0) goto B18;
        TailCall(System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AsReadOnly);

    B18:
        UnresolvedCall();
    }

    public ClipboardCacheData GetCache(string id)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;

    B4:
        // cmp w21, w8
        if (ArmCondition.GE) goto B9;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B8;
        System.String.op_Equality(/* … */);
        if (w0 != 0) goto B10;
        if (x0 != 0) goto B4;

    B8:
        UnresolvedCall();

    B9:
        return Result();

    B10:
        if (x0 == 0) goto B8;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        return Result();
    }

    private void Load()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        PersistentDataUtility.Load<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B6;
        if (x20 != 0) goto B7;

    B6:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);

    B7:
        if (x19 == 0) goto B9;
        UnresolvedCall();
        return;

    B9:
        UnresolvedCall();
        goto B18;
        goto B12;
        goto B12;

    B12:
        // cmp w1, #1
        if (ArmCondition.NE) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        CP.LogUtility.LogError(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        return;

    B17:
        UnresolvedCall();
        UnresolvedCall();

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void RemoveCache(string id)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;

    B4:
        // cmp w21, w8
        if (ArmCondition.GE) goto B11;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B8;
        System.String.op_Equality(/* … */);
        if (w0 != 0) goto B9;
        if (x0 != 0) goto B4;

    B8:
        UnresolvedCall();

    B9:
        if (x0 == 0) goto B8;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveAt(/* … */);
        MusicScoreMaker.Ingame.Utilities.ClipboardCacheManager.Save(/* … */);

    B11:
        return;
    }

    private void Save()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Models.ClipboardCacheListData>(/* … */);
        if (x19 == 0) goto B6;
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        PersistentDataUtility.Save<__Il2CppFullySharedGenericType>(/* … */);
        return;

    B6:
        UnresolvedCall();
        goto B15;
        goto B9;
        goto B9;

    B9:
        // cmp w1, #1
        if (ArmCondition.NE) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        TailCall(CP.LogUtility.LogError);

    B14:
        UnresolvedCall();
        UnresolvedCall();

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        UnresolvedCall();
    }

    public static ClipboardCacheManager get_Instance()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        return Result();

    B4:
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Utilities.ClipboardCacheManager>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B6;
        MusicScoreMaker.Ingame.Utilities.ClipboardCacheManager.Load(/* … */);
        return Result();

    B6:
        UnresolvedCall();
    }

}
