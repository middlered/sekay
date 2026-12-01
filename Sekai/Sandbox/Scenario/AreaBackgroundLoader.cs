// Sekai.Sandbox.Scenario.AreaBackgroundLoader
namespace Sekai.Sandbox.Scenario;

class AreaBackgroundLoader
{
    public AreaBackgroundLoader()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private ValueTuple<bool, GameObject> InstantiateArea(int areaId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B25:
        AreaController.GetResourceCache<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B22;
        if (w8 == 0) goto B13;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B14;

    B5:
        if (x8 == 0) goto B18;
        if ((w8 & (1UL << 0)) == 0) goto B19;

    B7:
        if (w8 == 0) goto B20;

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        CP.LogUtility.LogError(/* … */);
        goto B17;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B5;

    B14:
        _ = UnityEngine.Component.transform;
        CP.GameObjectUtility.Instantiate(/* … */);
        if (x0 == 0) goto B22;
        _ = UnityEngine.Object.name;
        if (x19 == 0) goto B22;
        UnityEngine.Object.set_name(/* … */);

    B17:
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        return Result();

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B19:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B22:
        UnresolvedCall();
    }

    public UniTask<ValueTuple<bool, GameObject>> LoadAreaBackgroundAsync(int areaId)
    {
        // Async MoveNext: 856 bytes, 38 blocks, 11 conditional branches.
        // Async call: Sekai.Sandbox.Scenario.AreaBackgroundLoader.InstantiateArea x1
        // Async call: Sekai.Sandbox.Scenario.AreaBackgroundLoader.LoadResourceFromAreaCacheData x1
        // Async call: System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x3
        // Generated implementations: 2, 948 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask<bool> LoadResourceFromAreaCacheData(int areaId)
    {
        // Async MoveNext: 2208 bytes, 124 blocks, 51 conditional branches.
        // Async call: CP.LogUtility.LogError x2
        // Async call: Cysharp.Threading.Tasks.EnumeratorAsyncExtensions.GetAwaiter<__Il2CppFullySharedGenericType> x2
        // Async call: Sekai.AreaCacheData.LoadBundleAsync x1
        // Async call: Sekai.AreaCacheData.LoadResourceAsync x1
        // Async call: Sekai.AreaController.GetResourceCache<__Il2CppFullySharedGenericType> x1
        // Async call: System.Action..ctor x2
        // Async call: System.Object..ctor x1
        // Generated implementations: 4, 2324 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void UnloadResourceAll(int areaId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        AreaController.GetResourceCache<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B20;
        if (w8 == 0) goto B8;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B9;

    B20:
        if (w9 != 0) goto B22;

    B21:
        UnresolvedCall();

    B22:
        UnityEngine.Object.Destroy(/* … */);
        UnresolvedCall();
        return;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B20;

    B9:
        if (x0 == 0) goto B19;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B13;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B14;
        goto B16;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B16;

    B14:
        if (x22 == 0) goto B19;
        CallIndirect(x9);

    B16:
        AreaCacheData.Destroy(/* … */);
        if (x0 == 0) goto B19;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);
        if (w9 != 0) goto B22;
        goto B21;

    B19:
        UnresolvedCall();
    }

}
