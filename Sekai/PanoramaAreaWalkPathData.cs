// Sekai.PanoramaAreaWalkPathData
namespace Sekai;

class PanoramaAreaWalkPathData
{
    public PanoramaAreaWalkPathData()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public PanoramaAreaWalkPathData.ApperMobInfo GetEmitMob()
    {
        // Generated implementations: 1, 8 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B13;
        if (w8 == 0) goto B14;
        if (x21 == 0) goto B15;

    B5:
        System.Linq.Enumerable.Sum<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B18;

    B6:
        UnityEngine.Random.Range(/* … */);
        if (x0 == 0) goto B24;

    B8:
        // cmp w20, w8
        if (ArmCondition.GE) goto B13;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B20;
        if (x0 == 0) goto B24;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 != 0) goto B8;
        goto B24;

    B13:
        goto B23;

    B14:
        UnresolvedCall();
        if (x21 != 0) goto B5;

    B15:
        if (w9 != 0) goto B17;
        UnresolvedCall();

    B17:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.Sum<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 != 0) goto B6;

    B18:
        if (x0 == 0) goto B24;
        goto B22;

    B20:
        if (x0 == 0) goto B24;

    B22:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);

    B23:
        return Result();

    B24:
        UnresolvedCall();
    }

    public int GetEmitMobId()
    {
        // Generated implementations: 1, 8 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B13;
        if (w8 == 0) goto B14;
        if (x21 == 0) goto B15;

    B5:
        System.Linq.Enumerable.Sum<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B18;

    B6:
        UnityEngine.Random.Range(/* … */);
        if (x0 == 0) goto B23;

    B8:
        // cmp w20, w8
        if (ArmCondition.GE) goto B13;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B20;
        if (x0 == 0) goto B23;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 != 0) goto B8;
        goto B23;

    B13:
        return Result();

    B14:
        UnresolvedCall();
        if (x21 != 0) goto B5;

    B15:
        if (w9 != 0) goto B17;
        UnresolvedCall();

    B17:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.Sum<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 != 0) goto B6;

    B18:
        if (x0 == 0) goto B23;
        goto B22;

    B20:
        if (x0 == 0) goto B23;

    B22:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        return Result();

    B23:
        UnresolvedCall();
    }

    public List<PanoramaAreaWalkPathData.ApperMobInfo> get_ApperMobs()
    {
        return Result();
    }

    public int get_InitialMax()
    {
        return Result();
    }

    public int get_InitialMin()
    {
        return Result();
    }

    public List<PanoramaAreaWalkPathSnippet> get_Snippets()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (x0 == 0) goto B4;

    B2:
        return Result();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 != 0) goto B2;

    B4:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public float get_SpawnIntervalMax()
    {
        return Result();
    }

    public float get_SpawnIntervalMin()
    {
        return Result();
    }

}
