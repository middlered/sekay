// Sekai.ResourceLoader
namespace Sekai;

class ResourceLoader
{
    public ResourceLoader()
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public override T GetAsyncLoadedResource<T>()
    {
        if (x8 != 0) goto B2;
        UnresolvedCall();
        if (x8 == 0) goto B14;

    B2:
        if (x0 == 0) goto B15;

    B17:
        _ = UnityEngine.ResourceRequest.asset;
        if (w9 == 0) goto B20;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B19:
        return Result();

    B20:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B19;

    B6:
        // cmp w8, #2
        if (ArmCondition.NE) goto B13;
        if (x0 == 0) goto B16;
        _ = UnityEngine.ResourceRequest.asset;
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x20 == 0) goto B13;
        UnresolvedCall();
        if (x0 == 0) goto B23;

    B15:
        return Result();

    B13:
        return Result();

    B14:
        UnresolvedCall();
        if (x0 != 0) goto B17;
        goto B15;

    B16:
        UnresolvedCall();

    B23:
        UnresolvedCall();
    }

    public override T LoadResource<T>(string name)
    {
        if (x8 != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnityEngine.Resources.Load<object>(/* … */);
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B7;

    B5:
        return Result();

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B5;

    B7:
        if (x0 == 0) goto B9;
        UnresolvedCall();
        return Result();

    B9:
        UnresolvedCall();
    }

    public override int LoadResourceAsync<T>(string name, MonoBehaviour mb, Action<T> onFinish)
    {
        if (x8 != 0) goto B7;
        UnresolvedCall();

    B7:
        ResourceLoader.LoadResourceAsyncCore<object>(/* … */);
        if (x19 == 0) goto B4;
        UnityEngine.MonoBehaviour.StartCoroutine(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    public IEnumerator LoadResourceAsyncCore<T>(string name, Action<T> onFinish)
    {
        if (x8 == 0) goto B5;
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B2:
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<ResourceLoader.<LoadResourceAsyncCore>d__13<object>>(/* … */);
        if (x23 == 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B5:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B2;
        goto B3;

    B7:
        UnresolvedCall();
    }

    public T[] LoadResourcesAll<T>(string name)
    {
        if (x8 != 0) goto B6;
        UnresolvedCall();
        if (x8 != 0) goto B6;
        UnresolvedCall();

    B6:
        UnityEngine.Resources.LoadAll<object>(/* … */);
        if (x0 == 0) goto B8;
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();

    B8:
        return Result();
    }

    public override void OnDestroyUnload()
    {
        return;
    }

    public override void Unload()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B18;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;
        if ((w9 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B23:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        UnityEngine.Resources.UnloadAsset(/* … */);
        goto B4;

    B11:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B12:
        if (x20 == 0) goto B18;
        UnresolvedCall();
        if (w0 == 0) goto B16;
        // cmp w2, #1
        if (ArmCondition.LT) goto B17;
        System.Array.Clear(/* … */);
        goto B17;

    B16:

    B17:
        UnresolvedCall();
        return;

    B18:
        UnresolvedCall();
        goto B19;

    B19:
        // cmp w1, #1
        if (ArmCondition.NE) goto B22;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B12;
        UnresolvedCall();

    B22:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public override void Unload(bool unloadLoadedAssets)
    {
        if (w1 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    public List<Object> get_AllResources()
    {
        return Result();
    }

    public override string get_AssetName()
    {
        return Result();
    }

    public Object get_Resource()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);

    B4:
        return Result();
    }

    // Generated implementations without a unique parent method: 6.
}
