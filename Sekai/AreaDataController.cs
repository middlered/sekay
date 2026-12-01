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
        // Generated implementations: 1, 172 bytes total.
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
        if (x19 == 0) goto B75;
        _ = UnityEngine.Transform.childCount;
        // cmp w0, #1
        if (ArmCondition.LT) goto B74;
        goto B6;

    B5:
        _ = UnityEngine.Transform.childCount;
        // cmp w21, w0
        if (ArmCondition.GE) goto B74;

    B6:
        UnityEngine.Transform.GetChild(/* … */);
        if (x0 == 0) goto B75;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x22 == 0) goto B5;
        if (x9 == 0) goto B76;

    B10:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B80;
        if (ArmCondition.NE) goto B10;

    B76:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w0, #2
        if (ArmCondition.LE) goto B81;

    B77:
        // cmp w0, #4
        if (ArmCondition.GT) goto B84;
        // cmp w0, #3
        if (ArmCondition.EQ) goto B35;
        // cmp w0, #4
        if (ArmCondition.NE) goto B30;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x9 == 0) goto B49;

    B16:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B50;
        if (ArmCondition.NE) goto B16;
        goto B49;

    B80:
        CallIndirect(x8);
        // cmp w0, #2
        if (ArmCondition.GT) goto B77;

    B81:
        if (w0 == 0) goto B87;
        // cmp w0, #1
        if (ArmCondition.EQ) goto B45;
        // cmp w0, #2
        if (ArmCondition.NE) goto B30;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x9 == 0) goto B49;

    B22:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B50;
        if (ArmCondition.NE) goto B22;
        goto B49;

    B84:
        // cmp w0, #5
        if (ArmCondition.EQ) goto B40;
        // cmp w0, #6
        if (ArmCondition.NE) goto B30;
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

    B40:
        if (x9 == 0) goto B44;

    B42:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B69;
        if (ArmCondition.NE) goto B42;

    B44:
        UnresolvedCall();
        goto B70;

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
        if (x9 == 0) goto B88;

    B52:

    B53:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B91;
        if (ArmCondition.NE) goto B53;

    B88:
        UnresolvedCall();
        CallIndirect(x8);
        if (w9 != 0) goto B90;

    B89:
        UnresolvedCall();

    B90:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B5;
        if (x9 == 0) goto B65;

    B63:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B67;
        if (ArmCondition.NE) goto B63;

    B65:
        UnresolvedCall();
        CallIndirect(x8);
        if (x23 != 0) goto B93;
        goto B75;

    B91:
        CallIndirect(x8);
        if (w9 != 0) goto B90;
        goto B89;

    B67:
        CallIndirect(x8);
        if (x23 == 0) goto B75;

    B93:
        UnresolvedCall();
        goto B5;

    B69:

    B70:
        CallIndirect(x8);
        // cmp w11, w10
        if (ArmCondition.LO) goto B75;
        // cmp x9, x8
        if (ArmCondition.NE) goto B75;
        AreaObjectStatic.Setup(/* … */);
        if (x9 != 0) goto B52;
        goto B88;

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

    public AreaObjectAreaItem FindAreaItem(int areaItemId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B23;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B23;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;
        if ((w9 & (1UL << 0)) != 0) goto B36;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B37;

    B36:
        if ((w9 & (1UL << 0)) != 0) goto B37;

    B10:
        UnresolvedCall();

    B37:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B44;
        if ((w8 & (1UL << 0)) != 0) goto B39;
        UnresolvedCall();

    B39:
        if (w8 != 0) goto B41;
        UnresolvedCall();

    B41:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        if (x8 == 0) goto B5;
        // cmp w8, w19
        if (ArmCondition.NE) goto B5;
        goto B18;

    B17:

    B18:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B43:
        return Result();

    B44:
        UnresolvedCall();

    B23:
        UnresolvedCall();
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
        goto B43;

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
        goto B20;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B20;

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
        if (ArmCondition.GE) goto B20;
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

    B39:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B23;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B24;
        goto B40;

    B23:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B40;

    B24:
        if (x0 == 0) goto B39;
        goto B44;

    B43:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B39;

    B44:
        _ = UnityEngine.Transform.childCount;
        // cmp w22, w0
        if (ArmCondition.GE) goto B40;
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

    B40:
        return;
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

    public void PauseAreaItemAnimation()
    {
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B23:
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
        goto B26;

    B25:
        if ((w9 & (1UL << 0)) != 0) goto B26;

    B10:
        UnresolvedCall();

    B26:
        UnresolvedCall();
        UnresolvedCall();
        if (x26 == 0) goto B15;
        if ((w8 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();

    B29:
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        if (x0 == 0) goto B15;
        AreaObjectAreaItemView.PauseAnimation(/* … */);
        goto B5;

    B13:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B34:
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
        if (x19 == 0) goto B34;
        UnresolvedCall();

    B21:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void ResumeAreaItemAnimation(float timeScale = 1)
    {
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B24:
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
        goto B27;

    B26:
        if ((w9 & (1UL << 0)) != 0) goto B27;

    B10:
        UnresolvedCall();

    B27:
        UnresolvedCall();
        UnresolvedCall();
        if (x26 == 0) goto B15;
        if ((w8 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();

    B30:
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        if (x0 == 0) goto B15;
        AreaObjectAreaItemView.ResumuAnimation(/* … */);
        goto B5;

    B13:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B35:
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
        if (x19 == 0) goto B35;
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
        if (x0 == 0) goto B22;
        goto B6;

    B24:
        AreaIconShop.Setup(/* … */);

    B5:
        if (x0 == 0) goto B22;

    B6:
        _ = UnityEngine.Transform.childCount;
        // cmp w21, w0
        if (ArmCondition.GE) goto B23;
        if (x0 == 0) goto B22;
        UnityEngine.Transform.GetChild(/* … */);
        if (x0 == 0) goto B22;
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
        if (x22 == 0) goto B22;
        CallIndirect(x9);
        // cmp w0, #1
        if (ArmCondition.NE) goto B19;
        if (x20 == 0) goto B22;
        // cmp w11, w10
        if (ArmCondition.LO) goto B22;
        // cmp x9, x8
        if (ArmCondition.NE) goto B22;
        AreaIconAreaChange.Setup(/* … */);
        goto B5;

    B19:
        CallIndirect(x9);
        // cmp w0, #2
        if (ArmCondition.NE) goto B5;
        // cmp w11, w10
        if (ArmCondition.LO) goto B22;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B24;

    B22:
        UnresolvedCall();

    B23:
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        return;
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
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B17;
        if (x21 == 0) goto B9;
        // cmp w8, #1
        if (ArmCondition.LT) goto B17;
        goto B14;

    B13:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w22, w8
        if (ArmCondition.GE) goto B17;

    B14:
        if (x20 == 0) goto B9;
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        goto B13;

    B17:
        return;

    B9:
        UnresolvedCall();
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
