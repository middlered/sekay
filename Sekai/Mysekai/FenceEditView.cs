// Sekai.Mysekai.FenceEditView
namespace Sekai.Mysekai;

class FenceEditView
{
    public FenceEditView()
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

    public void ClearPlannedFixtureList()
    {
        if ((w8 & (1UL << 0)) != 0) goto B32;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B32:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B23;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        if ((w9 & (1UL << 0)) != 0) goto B33;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B33:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B20;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);
        if (x20 == 0) goto B21;
        Mysekai.FixtureController.Dispose(/* … */);
        goto B4;

    B13:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B14:
        if (x19 == 0) goto B23;
        UnresolvedCall();
        if (w0 == 0) goto B18;
        // cmp w2, #1
        if (ArmCondition.LT) goto B19;
        System.Array.Clear(/* … */);
        goto B19;

    B18:

    B19:
        return;

    B20:
        UnresolvedCall();
        goto B22;

    B21:
        UnresolvedCall();

    B22:

    B23:
        UnresolvedCall();
        goto B28;
        goto B28;
        goto B28;
        goto B28;
        goto B28;

    B28:
        // cmp w1, #1
        if (ArmCondition.NE) goto B31;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B14;
        UnresolvedCall();

    B31:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void HidePlacedFixture(MysekaiUniqueID id)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B19;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;
        if ((w9 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B31:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B18;
        _ = Mysekai.FixtureController.UId;
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        Mysekai.MysekaiUniqueID.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;
        _ = Mysekai.FixtureController.ViewObject;
        if (x0 == 0) goto B20;
        UnityEngine.GameObject.SetActive(/* … */);

    B16:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B17:
        return;

    B18:
        UnresolvedCall();
        goto B21;

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();

    B21:
        goto B27;
        goto B27;
        goto B27;
        goto B27;
        goto B27;
        goto B27;

    B27:
        // cmp w1, #1
        if (ArmCondition.NE) goto B30;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B17;
        UnresolvedCall();

    B30:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public UniTask<FixtureController> PutFixture(FenceEditState editor, FixtureLayoutData layoutData)
    {
        // Async MoveNext: 980 bytes, 49 blocks, 14 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.Mysekai.FenceEditState.CreateFence x1
        // Async call: Sekai.Mysekai.FenceEditState.UpdateTileData x1
        // Async call: Sekai.Mysekai.FenceEditState.get_SiteType x1
        // Async call: Sekai.Mysekai.FixtureController.ForceSetRotate x1
        // Async call: Sekai.Mysekai.FixtureController.PlayScaleAnimation x1
        // Async call: Sekai.Mysekai.FixtureController.SetGridPosition x1
        // Async call: Sekai.Mysekai.FixtureController.SetLocatedSiteType x1
        // Async call: Sekai.Mysekai.FixtureController.SetVisible x1
        // Async call: Sekai.Mysekai.FixtureController.ShowPutEffect x1
        // Async call: Sekai.Mysekai.FixtureManager.AddFixture x1
        // Generated implementations: 2, 1072 bytes total.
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
        UnresolvedCall();
        return Result();
    }

    public void SetPlacedFenceList(List<FixtureController> fenceList)
    {
        TailCall(Unresolved);
    }

    public UniTask UpdatePlannedFixtureList(FenceEditState editor, IReadOnlyList<FixtureLayoutData> selectedTileList)
    {
        // Async MoveNext: 2280 bytes, 138 blocks, 49 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: ImprovedLinq.Count<__Il2CppFullySharedGenericType> x2
        // Async call: Sekai.Mysekai.FenceEditState.CreateDummy x1
        // Async call: Sekai.Mysekai.FixtureController.ForceSetRotate x1
        // Async call: Sekai.Mysekai.FixtureController.SetDither x1
        // Async call: Sekai.Mysekai.FixtureController.SetGridPosition x1
        // Async call: Sekai.Mysekai.FixtureController.get_ViewObject x2
        // Async call: Sekai.SoundManager.PlaySEOneShot x2
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Linq.Enumerable.ElementAt<__Il2CppFullySharedGenericType> x3
        // Async call: UnityEngine.GameObject.SetActive x2
        // Generated implementations: 4, 2380 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public List<FixtureController> get_PlacedPutFenceList()
    {
        return Result();
    }

    public List<FixtureController> get_PlannedFixtureList()
    {
        return Result();
    }

    private void set_PlacedPutFenceList(List<FixtureController> value)
    {
        TailCall(Unresolved);
    }

}
