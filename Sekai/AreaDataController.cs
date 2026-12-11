// Sekai.AreaDataController
namespace Sekai;

class AreaDataController
{
    public AreaDataController()
    {
        TailCall(Sekai.ResourceContainer..ctor);
    }

    public void ActiveIconObjects()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B16;
        goto B5;

    B4:
        if (x0 == 0) goto B16;

    B5:
        _ = UnityEngine.Transform.childCount;
        // cmp w20, w0
        if (ArmCondition.GE) goto B15;
        if (x0 == 0) goto B16;
        UnityEngine.Transform.GetChild(/* … */);
        if (x0 == 0) goto B16;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B4;
        goto B12;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B4;

    B12:
        if (x21 == 0) goto B16;
        _ = UnityEngine.Behaviour.enabled;
        if (w0 == 0) goto B4;
        CallIndirect(x9);
        goto B4;

    B15:
        return;

    B16:
        UnresolvedCall();
    }

    public void ActiveIconObjects(Type type)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B20;
        goto B6;

    B4:
        UnityEngine.GameObject.SetActive(/* … */);

    B5:
        if (x0 == 0) goto B20;

    B6:
        _ = UnityEngine.Transform.childCount;
        // cmp w21, w0
        if (ArmCondition.GE) goto B21;
        if (x0 == 0) goto B20;
        UnityEngine.Transform.GetChild(/* … */);
        if (x0 == 0) goto B20;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B12;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B5;
        goto B13;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B5;

    B13:
        if (x22 == 0) goto B20;
        _ = UnityEngine.Behaviour.enabled;
        if (w0 == 0) goto B5;
        System.Object.GetType(/* … */);
        if (w9 == 0) goto B24;
        System.Type.op_Equality(/* … */);
        if (w0 == 0) goto B5;
        goto B19;

    B24:
        UnresolvedCall();
        System.Type.op_Equality(/* … */);
        if (w0 == 0) goto B5;

    B19:
        _ = UnityEngine.Component.gameObject;
        if (x0 != 0) goto B4;

    B20:
        UnresolvedCall();

    B21:
        return;
    }

    public void AttachDynamicObjectEvent()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B6;

    B3:
        TailCall(Sekai.AreaDataController.AttachEvents);

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B6:
        return;
    }

    private void AttachEvents(Transform targetTrans)
    {
        // Generated implementations: 2, 304 bytes total.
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
        if (x19 == 0) goto B75;
        _ = UnityEngine.Transform.childCount;
        // cmp w0, #1
        if (ArmCondition.LT) goto B74;
        goto B6;

    B65:
        UnresolvedCall();
        CallIndirect(x8);
        if (x23 != 0) goto B119;
        goto B75;

    B6:
        UnityEngine.Transform.GetChild(/* … */);
        if (x0 == 0) goto B75;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x22 == 0) goto B116;
        if (x9 == 0) goto B96;

    B10:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B99;
        if (ArmCondition.NE) goto B10;

    B96:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w0, #3
        if (ArmCondition.GT) goto B100;

    B97:
        // cmp w0, #1
        if (ArmCondition.GT) goto B108;
        if (w0 == 0) goto B87;
        // cmp w0, #1
        if (ArmCondition.NE) goto B45;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x9 == 0) goto B49;

    B16:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B50;
        if (ArmCondition.NE) goto B16;
        goto B49;

    B99:
        CallIndirect(x8);
        // cmp w0, #3
        if (ArmCondition.LE) goto B97;

    B100:
        // cmp w0, #5
        if (ArmCondition.GT) goto B110;
        // cmp w0, #4
        if (ArmCondition.EQ) goto B30;
        // cmp w0, #5
        if (ArmCondition.NE) goto B45;
        if (x9 == 0) goto B107;

    B105:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B69;
        if (ArmCondition.NE) goto B105;

    B107:
        UnresolvedCall();
        goto B70;

    B108:
        // cmp w0, #2
        if (ArmCondition.EQ) goto B35;
        // cmp w0, #3
        if (ArmCondition.NE) goto B45;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x9 == 0) goto B49;

    B22:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B50;
        if (ArmCondition.NE) goto B22;
        goto B49;

    B110:
        // cmp w0, #6
        if (ArmCondition.EQ) goto B112;
        // cmp w0, #7
        if (ArmCondition.NE) goto B45;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x9 == 0) goto B49;

    B27:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B50;
        if (ArmCondition.NE) goto B27;
        goto B49;

    B30:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x9 == 0) goto B49;

    B32:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B50;
        if (ArmCondition.NE) goto B32;
        goto B49;

    B35:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x9 == 0) goto B49;

    B37:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B50;
        if (ArmCondition.NE) goto B37;
        goto B49;

    B112:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x9 == 0) goto B49;

    B42:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B50;
        if (ArmCondition.NE) goto B42;
        goto B49;

    B45:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x9 == 0) goto B49;

    B47:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B50;
        if (ArmCondition.NE) goto B47;

    B49:
        UnresolvedCall();
        goto B86;

    B50:

    B86:
        CallIndirect(x8);

    B87:
        if (x9 == 0) goto B114;

    B52:

    B53:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B91;
        if (ArmCondition.NE) goto B53;

    B114:
        UnresolvedCall();
        CallIndirect(x8);
        if (w9 == 0) goto B118;

    B115:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B61;

    B116:
        _ = UnityEngine.Transform.childCount;
        // cmp w21, w0
        if (ArmCondition.LT) goto B6;
        goto B74;

    B91:
        CallIndirect(x8);
        if (w9 != 0) goto B115;

    B118:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B116;

    B61:
        if (x9 == 0) goto B65;

    B63:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B67;
        if (ArmCondition.NE) goto B63;
        goto B65;

    B67:
        CallIndirect(x8);
        if (x23 == 0) goto B75;

    B119:
        UnresolvedCall();
        _ = UnityEngine.Transform.childCount;
        // cmp w21, w0
        if (ArmCondition.LT) goto B6;
        goto B74;

    B69:

    B70:
        CallIndirect(x8);
        // cmp w11, w10
        if (ArmCondition.LO) goto B75;
        // cmp x9, x8
        if (ArmCondition.NE) goto B75;
        AreaObjectStatic.Setup(/* … */);
        if (x9 != 0) goto B52;
        goto B114;

    B74:
        return;

    B75:
        UnresolvedCall();
    }

    public void AttachWorldTreeObjectEvent()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B6;

    B3:
        TailCall(Sekai.AreaDataController.AttachEvents);

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B6:
        return;
    }

    private void Awake()
    {
        return;
    }

    private void CollectAreaChangeIcons()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
    }

    public void DeactiveIconObjects()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B16;
        goto B5;

    B4:
        if (x0 == 0) goto B16;

    B5:
        _ = UnityEngine.Transform.childCount;
        // cmp w20, w0
        if (ArmCondition.GE) goto B15;
        if (x0 == 0) goto B16;
        UnityEngine.Transform.GetChild(/* … */);
        if (x0 == 0) goto B16;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B4;
        goto B12;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B4;

    B12:
        if (x21 == 0) goto B16;
        _ = UnityEngine.Behaviour.enabled;
        if (w0 == 0) goto B4;
        CallIndirect(x9);
        goto B4;

    B15:
        return;

    B16:
        UnresolvedCall();
    }

    public void DeactiveIconObjects(Type type)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B20;
        goto B5;

    B4:
        if (x0 == 0) goto B20;

    B5:
        _ = UnityEngine.Transform.childCount;
        // cmp w21, w0
        if (ArmCondition.GE) goto B19;
        if (x0 == 0) goto B20;
        UnityEngine.Transform.GetChild(/* … */);
        if (x0 == 0) goto B20;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B4;
        goto B12;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B4;

    B12:
        if (x22 == 0) goto B20;
        _ = UnityEngine.Behaviour.enabled;
        if (w0 == 0) goto B4;
        System.Object.GetType(/* … */);
        if (w9 == 0) goto B23;
        System.Type.op_Equality(/* … */);
        if (w0 == 0) goto B4;
        goto B18;

    B23:
        UnresolvedCall();
        System.Type.op_Equality(/* … */);
        if (w0 == 0) goto B4;

    B18:
        CallIndirect(x9);
        goto B4;

    B19:
        return;

    B20:
        UnresolvedCall();
    }

    public static bool ExistsAreaItemSpawnObject(GameObject areaPrefab, string spawnPointName)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B7;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;

    B6:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;

    B7:
        return Result();

    B8:
        if (x20 == 0) goto B15;
        _ = UnityEngine.GameObject.transform;
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        Cysharp.Text.ZString.Concat<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B15;
        UnityEngine.Transform.Find(/* … */);
        if (w9 == 0) goto B14;
        TailCall(UnityEngine.Object.op_Inequality);

    B14:
        UnresolvedCall();
        TailCall(UnityEngine.Object.op_Inequality);

    B15:
        UnresolvedCall();
    }

    public AreaObjectAreaItem FindAreaItem(int areaItemId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B58;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B58;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;
        if ((w9 & (1UL << 0)) != 0) goto B36;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B51;

    B36:
        if ((w9 & (1UL << 0)) != 0) goto B51;

    B10:
        UnresolvedCall();

    B51:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B23;
        _ = AreaObjectAreaItem.IsPut;
        if ((w0 & (1UL << 0)) == 0) goto B5;
        _ = AreaObjectAreaItem.Master;
        if (x0 == 0) goto B5;
        _ = AreaObjectAreaItem.Master;
        if (x0 == 0) goto B56;
        // cmp w8, w19
        if (ArmCondition.NE) goto B5;
        goto B18;

    B17:

    B18:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B55:
        return Result();

    B23:
        UnresolvedCall();
        goto B57;

    B56:
        UnresolvedCall();

    B57:

    B58:
        UnresolvedCall();
        goto B45;
        goto B45;
        goto B45;
        goto B45;
        goto B45;
        goto B45;

    B45:
        // cmp w1, #1
        if (ArmCondition.NE) goto B48;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B47;
        goto B55;

    B47:
        UnresolvedCall();

    B48:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public Dictionary<int, PanoramaAreaWalkPathData.ApperMobInfo> GetApperMobs()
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B45;
        UnityEngine.Transform.Find(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B7;
        goto B44;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B44;

    B7:
        if (x0 == 0) goto B45;
        goto B11;

    B9:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B10:
        if (x0 == 0) goto B45;

    B11:
        _ = UnityEngine.Transform.childCount;
        // cmp w21, w0
        if (ArmCondition.GE) goto B44;
        if (x0 == 0) goto B45;
        UnityEngine.Transform.GetChild(/* … */);
        if (x0 == 0) goto B45;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B17;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;
        goto B18;

    B17:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;

    B18:
        if (x22 == 0) goto B45;
        if (x0 == 0) goto B45;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x20 == 0) goto B29;

    B21:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;
        if ((w9 & (1UL << 0)) != 0) goto B48;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B26;
        goto B27;

    B48:
        if ((w9 & (1UL << 0)) != 0) goto B27;

    B26:
        UnresolvedCall();

    B27:
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B21;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        goto B21;

    B29:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 == 0) goto B9;
        if ((w8 & (1UL << 0)) != 0) goto B32;
        UnresolvedCall();

    B32:
        if ((w8 & (1UL << 0)) != 0) goto B34;
        UnresolvedCall();

    B34:
        UnresolvedCall();
        UnresolvedCall();
        goto B46;
        goto B41;
        goto B41;
        goto B41;
        goto B41;
        goto B41;
        goto B41;

    B41:
        // cmp w1, #1
        if (ArmCondition.NE) goto B47;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x22 == 0) goto B10;
        UnresolvedCall();

    B44:
        return Result();

    B45:
        UnresolvedCall();

    B46:

    B47:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public AreaIconAreaChange[] GetAreaChangeIcons()
    {
        return Result();
    }

    public AreaObjectAreaDecoration GetAreaDecorationSpawnObject(string spawnPointName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B7;
        if (x0 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);

    B6:
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public AreaObjectAreaItem GetAreaItemSpawnObject(string spawnPointName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B6;
        if (x0 == 0) goto B7;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        return Result();

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    private List<T> GetComponentList<T>(Transform targetTrans)
    {
        if (x8 != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B9;
        if (x8 == 0) goto B7;
        if (x8 == 0) goto B8;

    B5:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B9;

    B6:
        UnityEngine.GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>);

    B7:
        UnresolvedCall();
        if (x8 != 0) goto B5;

    B8:
        UnresolvedCall();
        _ = UnityEngine.Component.gameObject;
        if (x0 != 0) goto B6;

    B9:
        UnresolvedCall();
    }

    public GameObject GetViewObject(string objectName)
    {
        if (x0 == 0) goto B13;
        _ = UnityEngine.Transform.childCount;
        if (x0 == 0) goto B13;

    B3:
        _ = UnityEngine.Transform.childCount;
        // cmp w21, w0
        if (ArmCondition.GE) goto B9;
        if (x0 == 0) goto B13;
        UnityEngine.Transform.GetChild(/* … */);
        if (x0 == 0) goto B13;
        _ = UnityEngine.Object.name;
        System.String.op_Equality(/* … */);
        if (w0 != 0) goto B10;
        if (x0 != 0) goto B3;

    B13:
        UnresolvedCall();

    B9:
        return Result();

    B10:
        if (x0 == 0) goto B13;
        UnityEngine.Transform.GetChild(/* … */);
        if (x0 == 0) goto B13;
        TailCall(UnityEngine.Component.get_gameObject);
    }

    public AreaObjectWorldTree GetWorldTreeSpawnObject(int areaId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B6;
        if (x0 == 0) goto B7;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        return Result();

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    public void HideIconObjects()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B16;
        goto B5;

    B4:
        if (x0 == 0) goto B16;

    B5:
        _ = UnityEngine.Transform.childCount;
        // cmp w20, w0
        if (ArmCondition.GE) goto B15;
        if (x0 == 0) goto B16;
        UnityEngine.Transform.GetChild(/* … */);
        if (x0 == 0) goto B16;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B4;
        goto B12;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B4;

    B12:
        if (x21 == 0) goto B16;
        _ = UnityEngine.Behaviour.enabled;
        if (w0 == 0) goto B4;
        CallIndirect(x9);
        goto B4;

    B15:
        return;

    B16:
        UnresolvedCall();
    }

    private void Initialize(int areaId)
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        AreaDataController.SetupHierarchy(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B50;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B50;

    B6:
        if (x0 == 0) goto B39;
        goto B9;

    B41:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B8:
        if (x0 == 0) goto B39;

    B9:
        _ = UnityEngine.Transform.childCount;
        // cmp w22, w0
        if (ArmCondition.GE) goto B50;
        if (x0 == 0) goto B39;
        UnityEngine.Transform.GetChild(/* … */);
        if (x0 == 0) goto B39;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B15;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;
        goto B16;

    B15:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B16:
        if (x23 == 0) goto B39;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B39;
        _ = UnityEngine.Object.name;
        if (x24 != 0) goto B41;
        goto B39;

    B50:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B23;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B24;
        goto B52;

    B23:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B52;

    B24:
        if (x0 == 0) goto B39;
        goto B51;

    B43:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B39;

    B51:
        _ = UnityEngine.Transform.childCount;
        // cmp w21, w0
        if (ArmCondition.GE) goto B52;
        if (x0 == 0) goto B39;
        UnityEngine.Transform.GetChild(/* … */);
        if (x0 == 0) goto B39;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B36;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B37;

    B32:
        if (x0 == 0) goto B39;
        goto B43;

    B36:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B32;

    B37:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B39;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        if (x0 == 0) goto B39;
        goto B43;

    B52:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B55;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B56;
        goto B40;

    B55:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B40;

    B56:
        if (x0 == 0) goto B39;
        goto B60;

    B58:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B59:
        if (x0 == 0) goto B39;

    B60:
        _ = UnityEngine.Transform.childCount;
        // cmp w20, w0
        if (ArmCondition.GE) goto B40;
        if (x0 == 0) goto B39;
        UnityEngine.Transform.GetChild(/* … */);
        if (x0 == 0) goto B39;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B66;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B59;
        goto B67;

    B66:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B59;

    B67:
        if (x21 == 0) goto B39;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B39;
        _ = UnityEngine.Object.name;
        if (x22 == 0) goto B39;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B59;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B39;
        _ = UnityEngine.Object.name;
        if (x22 != 0) goto B58;

    B39:
        UnresolvedCall();

    B40:
        return;
    }

    private static bool IsShopIconReleased(AreaIconShop shop)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        _ = CP.SingletonMonoBehaviour<object>.ExistsInstance;
        if (w0 == 0) goto B14;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        MasterDataManager.GetMasterShopMap(/* … */);
        if (x0 == 0) goto B14;
        if (x19 == 0) goto B15;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (x19 == 0) goto B14;
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        AreaUtility.IsShopReleased(/* … */);
        return Result();

    B14:
        return Result();

    B15:
        UnresolvedCall();
    }

    private void OnAreaChangeClick(IAreaObject areaObject)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        TailCall(CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>);
    }

    private void OnAreaCharacterClick(IAreaObject areaObject)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B4;
        // cmp w12, w11
        if (ArmCondition.HS) goto B5;

    B4:
        TailCall(CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>);

    B5:
        // cmp x10, x9
        TailCall(CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>);
    }

    private void OnAreaObjectClick(IAreaObject areaObject)
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>);
    }

    private void OnAreaShopClick(IAreaObject areaObject)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        TailCall(CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>);
    }

    public void PauseAreaDecorationAnimation()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B14;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B16;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        if ((w9 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B9:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B15;
        AreaObjectAreaDecoration.PauseAnimation(/* … */);
        goto B5;

    B13:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B14:
        return;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        goto B18;
        goto B18;

    B18:
        // cmp w1, #1
        if (ArmCondition.NE) goto B21;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B14;
        UnresolvedCall();

    B21:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void PauseAreaItemAnimation()
    {
        if ((w8 & (1UL << 0)) != 0) goto B36;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B36:
        if (x0 == 0) goto B16;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B16;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        if ((w9 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B38;

    B25:
        if ((w9 & (1UL << 0)) != 0) goto B38;

    B10:
        UnresolvedCall();

    B38:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B15;
        AreaObjectAreaItem.PauseAnimation(/* … */);
        goto B5;

    B13:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B40:
        return;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        goto B18;
        goto B18;

    B18:
        // cmp w1, #1
        if (ArmCondition.NE) goto B21;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B40;
        UnresolvedCall();

    B21:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void RefreshShopIconRelease()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w9 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B23;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w9 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B23;

    B6:
        if (x0 == 0) goto B24;
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B24;
        // cmp w8, #1
        if (ArmCondition.LT) goto B23;
        goto B11;

    B10:
        // cmp x23, x8
        if (ArmCondition.GE) goto B20;

    B11:
        if (w8 == 0) goto B14;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;
        goto B15;

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;

    B15:
        if (x21 == 0) goto B24;
        // cmp w8, #1
        if (ArmCondition.NE) goto B10;
        AreaDataController.IsShopIconReleased(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        AreaIconShop.ShowWithRelatedObjects(/* … */);
        // cmp x23, x8
        if (ArmCondition.LT) goto B11;
        goto B21;

    B20:
        if ((w25 & (1UL << 0)) == 0) goto B23;

    B21:
        if (x0 == 0) goto B24;
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(Unresolved);

    B23:
        return;

    B24:
        UnresolvedCall();
    }

    public void ResumeAreaDecorationAnimation(float timeScale = 1)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B14;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B16;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        if ((w9 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B9:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B15;
        AreaObjectAreaDecoration.ResumeAnimation(/* … */);
        goto B5;

    B13:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B14:
        return;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        goto B19;
        goto B19;
        goto B19;

    B19:
        // cmp w1, #1
        if (ArmCondition.NE) goto B22;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B14;
        UnresolvedCall();

    B22:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void ResumeAreaItemAnimation(float timeScale = 1)
    {
        if ((w8 & (1UL << 0)) != 0) goto B37;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B37:
        if (x0 == 0) goto B16;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B16;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        if ((w9 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B39;

    B26:
        if ((w9 & (1UL << 0)) != 0) goto B39;

    B10:
        UnresolvedCall();

    B39:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B15;
        AreaObjectAreaItem.ResumeAnimation(/* … */);
        goto B5;

    B13:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B41:
        return;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        goto B19;
        goto B19;
        goto B19;

    B19:
        // cmp w1, #1
        if (ArmCondition.NE) goto B22;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B41;
        UnresolvedCall();

    B22:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SetEnableTapEvent(bool enable)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x0 == 0) goto B41;
        if (x23 == 0) goto B5;
        UnresolvedCall();
        if (x0 == 0) goto B43;

    B5:
        if (w8 == 0) goto B42;
        UnresolvedCall();
        if (x23 == 0) goto B8;
        UnresolvedCall();
        if (x0 == 0) goto B43;

    B8:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B42;
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B26;
        goto B46;

    B45:
        // cmp w28, w8
        if (ArmCondition.GE) goto B26;

    B46:
        if (x24 == 0) goto B41;
        _ = UnityEngine.Transform.childCount;
        // cmp w0, #1
        if (ArmCondition.LT) goto B45;
        goto B18;

    B15:
        UnresolvedCall();

    B16:
        CallIndirect(x8);

    B47:
        _ = UnityEngine.Transform.childCount;
        // cmp w25, w0
        if (ArmCondition.GE) goto B45;

    B18:
        UnityEngine.Transform.GetChild(/* … */);
        if (x0 == 0) goto B41;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        // cmp x8, #0
        if (x8 == 0) goto B47;
        if (x9 == 0) goto B15;

    B22:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B25;
        if (ArmCondition.NE) goto B22;
        goto B15;

    B25:
        goto B16;

    B26:
        if (x21 == 0) goto B41;
        // cmp w8, #1
        if (ArmCondition.LT) goto B40;
        goto B49;

    B29:
        UnresolvedCall();

    B30:
        CallIndirect(x8);

    B31:
        // cmp w22, w8
        if (ArmCondition.GE) goto B40;

    B49:
        if (x0 == 0) goto B41;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        // cmp x8, #0
        if (x8 == 0) goto B31;
        if (x9 == 0) goto B29;

    B36:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B39;
        if (ArmCondition.NE) goto B36;
        goto B29;

    B39:
        goto B30;

    B40:
        return;

    B41:
        UnresolvedCall();

    B42:
        UnresolvedCall();

    B43:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Setup(AreaController areaController)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 != 0) goto B5;
        if (x20 == 0) goto B32;
        AreaDataController.Initialize(/* … */);
        if (x21 == 0) goto B32;

    B5:
        UnresolvedCall();
        if (w0 == 0) goto B8;
        // cmp w2, #1
        if (ArmCondition.LT) goto B9;
        System.Array.Clear(/* … */);
        goto B9;

    B8:

    B9:
        if (x20 == 0) goto B32;
        AreaDataController.SetupMultiScrolls(/* … */);
        if (w9 == 0) goto B41;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B21;

    B12:
        if ((w8 & (1UL << 0)) == 0) goto B42;

    B35:
        if (w9 == 0) goto B43;

    B36:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B44;

    B37:
        if (w9 == 0) goto B45;

    B38:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B26;

    B39:
        if (w9 == 0) goto B47;

    B40:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B50;

    B48:
        if (w9 == 0) goto B51;

    B49:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B31;

    B19:
        TailCall(Sekai.AreaDataController.SetupWalkPath);

    B41:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B12;

    B21:
        AreaDataController.AttachEvents(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B35;

    B42:
        UnresolvedCall();
        if (w9 != 0) goto B36;

    B43:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B37;

    B44:
        AreaDataController.AttachEvents(/* … */);
        if (w9 != 0) goto B38;

    B45:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B39;

    B26:
        AreaDataController.SetupIconObjects(/* … */);
        AreaDataController.AttachEvents(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();

    B28:
        if (x0 == 0) goto B32;
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (w9 != 0) goto B40;

    B47:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B48;

    B50:
        AreaDataController.AttachEvents(/* … */);
        if (w9 != 0) goto B49;

    B51:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B19;

    B31:
        AreaDataController.AttachEvents(/* … */);
        TailCall(Sekai.AreaDataController.SetupWalkPath);

    B32:
        UnresolvedCall();
    }

    public void SetupHierarchy()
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

    B2:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B11;
        UnityEngine.Transform.Find(/* … */);
        UnresolvedCall();
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B11;
        UnityEngine.Transform.Find(/* … */);
        UnresolvedCall();
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B11;
        UnityEngine.Transform.Find(/* … */);
        UnresolvedCall();
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B11;
        UnityEngine.Transform.Find(/* … */);
        UnresolvedCall();
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B11;
        UnityEngine.Transform.Find(/* … */);
        UnresolvedCall();
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B11;
        UnityEngine.Transform.Find(/* … */);
        UnresolvedCall();
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B11;
        UnityEngine.Transform.Find(/* … */);
        UnresolvedCall();
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B11;
        UnityEngine.Transform.Find(/* … */);
        UnresolvedCall();
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B11;
        UnityEngine.Transform.Find(/* … */);
        TailCall(Unresolved);

    B11:
        UnresolvedCall();
    }

    public void SetupIconObjects(AreaController areaController)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B41;
        goto B28;

    B26:
        if (x22 == 0) goto B41;
        AreaIconShop.HideWithRelatedObjects(/* … */);

    B5:
        if (x0 == 0) goto B41;

    B28:
        _ = UnityEngine.Transform.childCount;
        // cmp w21, w8
        if (ArmCondition.GE) goto B39;
        if (x0 == 0) goto B41;
        UnityEngine.Transform.GetChild(/* … */);
        if (x0 == 0) goto B41;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B12;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B5;
        goto B13;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B5;

    B13:
        if (x22 == 0) goto B41;
        CallIndirect(x9);
        // cmp w0, #1
        if (ArmCondition.NE) goto B19;
        if (x20 == 0) goto B41;
        // cmp w11, w10
        if (ArmCondition.LO) goto B41;
        // cmp x9, x8
        if (ArmCondition.NE) goto B41;
        AreaIconAreaChange.Setup(/* … */);
        goto B5;

    B19:
        CallIndirect(x9);
        // cmp w0, #2
        if (ArmCondition.NE) goto B5;
        // cmp w11, w10
        if (ArmCondition.HS) goto B34;
        if (w8 != 0) goto B35;
        goto B22;

    B34:
        // cmp x9, x8
        if (w8 != 0) goto B35;

    B22:
        UnresolvedCall();

    B35:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        AreaDataController.IsShopIconReleased(/* … */);
        if (w0 == 0) goto B26;
        if (x22 == 0) goto B41;
        AreaIconShop.Setup(/* … */);
        goto B5;

    B39:
        if (x0 == 0) goto B41;
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        return;

    B41:
        UnresolvedCall();
    }

    private void SetupMultiScrolls(AreaCamera areaCamera)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B23;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B23;

    B6:
        AreaDataController.GetComponentList<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B18;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B8:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;
        if ((w9 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B26:
        if ((w9 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B17;
        PanoramaAreaMultiScroller.Setup(/* … */);
        goto B8;

    B16:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        return;

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
        goto B21;
        goto B21;
        goto B21;

    B21:
        // cmp w1, #1
        if (ArmCondition.NE) goto B25;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 != 0) goto B24;

    B23:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        return;

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetupWalkPath(Transform targetTrans)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B17;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B17;

    B6:
        if (x19 == 0) goto B18;
        _ = UnityEngine.Transform.childCount;
        // cmp w0, #1
        if (ArmCondition.LT) goto B17;
        goto B10;

    B19:
        UnresolvedCall();

    B9:
        _ = UnityEngine.Transform.childCount;
        // cmp w21, w0
        if (ArmCondition.GE) goto B17;

    B10:
        UnityEngine.Transform.GetChild(/* … */);
        if (x0 == 0) goto B18;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B14;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;
        goto B20;

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;

    B20:
        if (x0 != 0) goto B19;

    B18:
        UnresolvedCall();

    B17:
        return;
    }

    public void ShowIconObjects()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B16;
        goto B5;

    B4:
        if (x0 == 0) goto B16;

    B5:
        _ = UnityEngine.Transform.childCount;
        // cmp w20, w0
        if (ArmCondition.GE) goto B15;
        if (x0 == 0) goto B16;
        UnityEngine.Transform.GetChild(/* … */);
        if (x0 == 0) goto B16;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B4;
        goto B12;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B4;

    B12:
        if (x21 == 0) goto B16;
        _ = UnityEngine.Behaviour.enabled;
        if (w0 == 0) goto B4;
        CallIndirect(x9);
        goto B4;

    B15:
        return;

    B16:
        UnresolvedCall();
    }

    public override void Unload()
    {
        TailCall(Sekai.ResourceContainer.Unload);
    }

    public void UpdateIconShops()
    {
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        AreaDataController.RefreshShopIconRelease(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B32;
        if (x21 == 0) goto B9;
        // cmp w8, #1
        if (ArmCondition.LT) goto B32;
        goto B29;

    B28:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w22, w8
        if (ArmCondition.GE) goto B32;

    B29:
        if (x20 == 0) goto B9;
        if ((w8 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();
        goto B28;

    B32:
        return;

    B9:
        UnresolvedCall();
    }

    public Transform get_AreaDecorationObjectParent()
    {
        return Result();
    }

    public Transform get_AreaItemObjectParent()
    {
        return Result();
    }

    public AreaViewType get_AreaViewType()
    {
        return Result();
    }

    public List<EventSystemGestureHandler> get_CameraGestureHandlers()
    {
        return Result();
    }

    public Vector2 get_DefaultCameraPosition()
    {
        return Result();
    }

    public Transform get_DynamicObjectParent()
    {
        return Result();
    }

    public AreaGridData get_GridData()
    {
        return Result();
    }

    public Transform get_IconAreaObjectsParent()
    {
        return Result();
    }

    public Transform get_PersParent()
    {
        return Result();
    }

    public Vector2 get_ScrollMax()
    {
        return Result();
    }

    public Vector2 get_ScrollMin()
    {
        return Result();
    }

    public AreaDataController.SideViewParam get_SideViewParamater()
    {
        return Result();
    }

    public Transform get_StaticObjectParent()
    {
        return Result();
    }

    public Transform get_ViewAreaObjectsParent()
    {
        return Result();
    }

    public List<PanoramaAreaWalkPathData> get_WalkPathDataList()
    {
        return Result();
    }

    public Transform get_WorldTreeObjectParent()
    {
        return Result();
    }

    public void set_OnChangeArea(Action<IAreaObjectAreaChange> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnClickAreaDecoration(Action<IAreaObjectAreaDecoration> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnClickAreaObject(Action<IAreaObject> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnClickCharacter(Action<AreaObjectCharacter> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnClickWorldTree(Action<AreaObjectWorldTree> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnEnterShop(Action<IAreaObjectShop> value)
    {
        TailCall(Unresolved);
    }

}
