// Sekai.Mysekai.RoadView
namespace Sekai.Mysekai;

class RoadView
{
    static RoadView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B27;
        if (w8 == 0) goto B26;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B26;
        // cmp w8, #2
        if (ArmCondition.LS) goto B26;
        // cmp w8, #3
        if (ArmCondition.EQ) goto B26;
        if (x19 == 0) goto B27;
        if (w8 == 0) goto B26;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B27;
        if (w8 == 0) goto B26;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B26;
        // cmp w8, #2
        if (ArmCondition.LS) goto B26;
        // cmp w8, #3
        if (ArmCondition.EQ) goto B26;
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B26;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B27;
        if (w8 == 0) goto B26;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B26;
        // cmp w8, #2
        if (ArmCondition.LS) goto B26;
        // cmp w8, #3
        if (ArmCondition.EQ) goto B26;
        // cmp w8, #2
        if (ArmCondition.LS) goto B26;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B27;
        if (w8 == 0) goto B26;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B26;
        // cmp w8, #2
        if (ArmCondition.LS) goto B26;
        TailCall(Unresolved);

    B26:
        UnresolvedCall();

    B27:
        UnresolvedCall();
    }

    public RoadView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private static RoadCell.NeighbourData[] GetRoadSampleNeighbourData(int index)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        if (x8 == 0) goto B7;

    B3:
        // cmp w9, w19
        if (ArmCondition.LS) goto B8;
        return Result();

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        if (x8 != 0) goto B3;

    B7:
        UnresolvedCall();

    B8:
        UnresolvedCall();
    }

    private static Vector3 GetRoadSamplePosition(int index)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        if (x8 == 0) goto B7;

    B3:
        // cmp w9, w19
        if (ArmCondition.LS) goto B8;
        return Result();

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        if (x8 != 0) goto B3;

    B7:
        UnresolvedCall();

    B8:
        UnresolvedCall();
    }

    public void SetupRenderer(bool preview)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B20;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;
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
        if (x8 == 0) goto B4;
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;
        if (x21 == 0) goto B19;
        Mysekai.RoadCell.SetupRenderer(/* … */);
        if (x8 != 0) goto B4;
        UnresolvedCall();
        goto B4;

    B17:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B18:
        return;

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        goto B32;
        goto B32;
        goto B32;
        goto B32;
        goto B32;
        goto B32;

    B32:
        // cmp w1, #1
        if (ArmCondition.NE) goto B35;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B18;
        UnresolvedCall();

    B35:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void UpdateView(int fixtureId, GridData gridData, FixtureLayoutData layoutData)
    {
        // Generated implementations: 4, 128 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        if (x24 == 0) goto B7;

    B3:
        if (x23 != 0) goto B10;
        goto B46;

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        if (x24 != 0) goto B3;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x23 == 0) goto B46;

    B10:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Find(/* … */);
        if (w8 == 0) goto B14;
        if (x24 == 0) goto B15;

    B12:
        if (x23 != 0) goto B18;
        goto B46;

    B14:
        UnresolvedCall();
        if (x24 != 0) goto B12;

    B15:
        if (w9 != 0) goto B17;
        UnresolvedCall();

    B17:
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x23 == 0) goto B46;

    B18:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Find(/* … */);
        if (w8 == 0) goto B22;
        if (x24 == 0) goto B23;

    B20:
        if (x23 != 0) goto B26;
        goto B46;

    B22:
        UnresolvedCall();
        if (x24 != 0) goto B20;

    B23:
        if (w9 != 0) goto B25;
        UnresolvedCall();

    B25:
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x23 == 0) goto B46;

    B26:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Find(/* … */);
        if (w8 == 0) goto B30;
        if (x23 == 0) goto B31;

    B28:
        if (x22 != 0) goto B34;
        goto B46;

    B30:
        UnresolvedCall();
        if (x23 != 0) goto B28;

    B31:
        if (w9 != 0) goto B33;
        UnresolvedCall();

    B33:
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x22 == 0) goto B46;

    B34:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Find(/* … */);
        if (x21 == 0) goto B46;
        if (x27 == 0) goto B46;
        UnresolvedCall();
        if (x21 == 0) goto B46;
        CallConstructor<Mysekai.RoadCell.NeighbourData>(/* … */);
        Mysekai.RoadCell.UpdateRoadConnection(/* … */);
        if (x19 == 0) goto B46;
        if (w8 != 0) goto B47;
        UnresolvedCall();

    B47:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        UnresolvedCall();
        if (x23 == 0) goto B46;
        CallConstructor<Mysekai.RoadCell.NeighbourData>(/* … */);
        Mysekai.RoadCell.UpdateRoadConnection(/* … */);
        if (x25 == 0) goto B46;
        CallConstructor<Mysekai.GridPosition>(/* … */);
        UnresolvedCall();
        if (x23 == 0) goto B46;
        CallConstructor<Mysekai.RoadCell.NeighbourData>(/* … */);
        Mysekai.RoadCell.UpdateRoadConnection(/* … */);
        if (x24 == 0) goto B46;
        CallConstructor<Mysekai.GridPosition>(/* … */);
        UnresolvedCall();
        if (x23 == 0) goto B46;
        CallConstructor<Mysekai.RoadCell.NeighbourData>(/* … */);
        Mysekai.RoadCell.UpdateRoadConnection(/* … */);
        return;

    B46:
        UnresolvedCall();
    }

    public void UpdateViewForPreview(int i)
    {
        // Generated implementations: 4, 128 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B8;

    B3:
        if (w8 == 0) goto B9;

    B4:
        if (x8 != 0) goto B10;
        goto B71;

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B9:
        UnresolvedCall();
        if (x8 == 0) goto B71;

    B10:
        // cmp w9, w21
        if (ArmCondition.LS) goto B72;
        if (w8 == 0) goto B15;
        if (x22 == 0) goto B16;

    B13:
        if (x21 != 0) goto B19;
        goto B71;

    B15:
        UnresolvedCall();
        if (x22 != 0) goto B13;

    B16:
        if (w9 != 0) goto B18;
        UnresolvedCall();

    B18:
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B71;

    B19:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Find(/* … */);
        if (w8 == 0) goto B23;
        if (x22 == 0) goto B24;

    B21:
        if (x21 != 0) goto B27;
        goto B71;

    B23:
        UnresolvedCall();
        if (x22 != 0) goto B21;

    B24:
        if (w9 != 0) goto B26;
        UnresolvedCall();

    B26:
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B71;

    B27:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Find(/* … */);
        if (w8 == 0) goto B31;
        if (x22 == 0) goto B32;

    B29:
        if (x21 != 0) goto B35;
        goto B71;

    B31:
        UnresolvedCall();
        if (x22 != 0) goto B29;

    B32:
        if (w9 != 0) goto B34;
        UnresolvedCall();

    B34:
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B71;

    B35:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Find(/* … */);
        if (w8 == 0) goto B39;
        if (x22 == 0) goto B40;

    B37:
        if (x21 != 0) goto B43;
        goto B71;

    B39:
        UnresolvedCall();
        if (x22 != 0) goto B37;

    B40:
        if (w9 != 0) goto B42;
        UnresolvedCall();

    B42:
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B71;

    B43:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Find(/* … */);
        if (x26 == 0) goto B71;
        if (x0 == 0) goto B71;
        Mysekai.RoadCell.ChangeUseLocalPosition(/* … */);
        if (x24 == 0) goto B71;
        if (x0 == 0) goto B71;
        Mysekai.RoadCell.ChangeUseLocalPosition(/* … */);
        if (x19 == 0) goto B71;
        if (x0 == 0) goto B71;
        Mysekai.RoadCell.ChangeUseLocalPosition(/* … */);
        if (x21 == 0) goto B71;
        if (x0 == 0) goto B71;
        Mysekai.RoadCell.ChangeUseLocalPosition(/* … */);
        if (x25 == 0) goto B71;
        if (w8 == 0) goto B72;
        if (x0 == 0) goto B71;
        Mysekai.RoadCell.UpdateRoadConnection(/* … */);
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B72;
        if (x0 == 0) goto B71;
        Mysekai.RoadCell.UpdateRoadConnection(/* … */);
        // cmp w8, #2
        if (ArmCondition.LS) goto B72;
        if (x0 == 0) goto B71;
        Mysekai.RoadCell.UpdateRoadConnection(/* … */);
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B72;
        if (x0 == 0) goto B71;
        Mysekai.RoadCell.UpdateRoadConnection(/* … */);
        _ = UnityEngine.Component.transform;
        if (w8 == 0) goto B65;
        if ((w8 & (1UL << 0)) == 0) goto B66;

    B62:
        if (w8 == 0) goto B67;

    B63:
        if (x8 != 0) goto B68;
        goto B71;

    B65:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B62;

    B66:
        UnresolvedCall();
        if (w8 != 0) goto B63;

    B67:
        UnresolvedCall();
        if (x8 == 0) goto B71;

    B68:
        // cmp w9, w21
        if (ArmCondition.LS) goto B72;
        if (x20 == 0) goto B71;
        UnityEngine.Transform.set_localPosition(/* … */);
        return;

    B71:
        UnresolvedCall();

    B72:
        UnresolvedCall();
    }

    public Mesh get_RoadMesh()
    {
        return Result();
    }

    public List<RoadViewData> get_RoadViewDataList()
    {
        return Result();
    }

    private void set_RoadMesh(Mesh value)
    {
        TailCall(Unresolved);
    }

}
