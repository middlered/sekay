// Sekai.MyList.State.MyListBaseState
namespace Sekai.MyList.State;

class MyListBaseState
{
    public MyListBaseState(ScreenLayerMyList screen)
    {
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    public virtual void Dispose()
    {
        return;
    }

    protected void DisposeAsset(string assetBundleName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        AssetManager.Exists(/* … */);
        if (w0 == 0) goto B6;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        TailCall(Sekai.AssetManager.Dispose);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    protected void DisposeAssetAll()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B13;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;
        if ((w9 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B19:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        MyList.State.MyListBaseState.DisposeAsset(/* … */);
        goto B4;

    B11:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B12:
        return;

    B13:
        UnresolvedCall();
        goto B15;
        goto B15;

    B15:
        // cmp w1, #1
        if (ArmCondition.NE) goto B18;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B12;
        UnresolvedCall();

    B18:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    protected T LoadAsset<T>(string assetBundleName, string fileName)
    {
        if (x8 != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B6;

    B2:
        if (x0 != 0) goto B4;

    B3:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B8;

    B4:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        TailCall(Sekai.AssetManager.LoadAssetBundle<object>);

    B6:
        UnresolvedCall();
        if (x0 != 0) goto B4;
        goto B3;

    B8:
        UnresolvedCall();
    }

    public virtual void OnEnter()
    {
        return;
    }

    public virtual void OnExit()
    {
        CallIndirect(x9);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);
    }

    public virtual UniTask OnExiting()
    {
        // Async MoveNext: 200 bytes, 10 blocks, 5 conditional branches.
        // Generated implementations: 2, 212 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

}
