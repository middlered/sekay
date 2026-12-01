// Sekai.AreaObjectBase
namespace Sekai;

class AreaObjectBase
{
    static AreaObjectBase()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnityEngine.Quaternion.Internal_FromEulerRad(/* … */);
        return Result();
    }

    public AreaObjectBase()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    protected void AddTapEvent(Transform targetTransform, Vector2 colSize, Vector2 colOffset)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B6;
        goto B11;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B11;

    B6:
        if (x20 == 0) goto B21;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B21;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B21;
        UnityEngine.BoxCollider2D.set_size(/* … */);
        if (x0 == 0) goto B21;
        UnityEngine.Collider2D.set_offset(/* … */);

    B11:
        if (x0 == 0) goto B21;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (w9 == 0) goto B24;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B20;

    B14:
        if (x20 == 0) goto B21;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B21;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B21;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B21;
        TailCall(UnityEngine.Events.UnityEvent.AddListener);

    B24:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B14;

    B20:
        return;

    B21:
        UnresolvedCall();
    }

    public virtual void AddTapEvent()
    {
        if ((w8 & (1UL << 0)) == 0) goto B8;
        if (w8 == 0) goto B9;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B10;

    B3:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B20;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        UnresolvedCall();
        CallIndirect(x9);
        if (x20 == 0) goto B20;
        UnityEngine.BoxCollider2D.set_size(/* … */);
        CallIndirect(x9);
        if (x20 == 0) goto B20;
        UnityEngine.Collider2D.set_offset(/* … */);
        if (w9 != 0) goto B23;
        goto B24;

    B8:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B3;

    B10:
        if (x0 == 0) goto B20;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (w9 == 0) goto B24;

    B23:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B15;
        goto B17;

    B24:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B17;

    B15:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B20;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        UnresolvedCall();

    B17:
        if (x8 == 0) goto B20;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B20;
        TailCall(UnityEngine.Events.UnityEvent.AddListener);

    B20:
        UnresolvedCall();
    }

    protected void AdjustCellPosition()
    {
        if ((w8 & (1UL << 0)) == 0) goto B9;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        if (x8 == 0) goto B6;

    B3:
        // fcmp s0, s4
        // fcmp s1, s4
        AreaObjectBase.ConvertCellToCalcPosition(/* … */);
        return;

    B9:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    protected void AdjustCellPosition(float cellX, float cellY)
    {
        AreaObjectBase.ConvertCellToCalcPosition(/* … */);
        return;
    }

    protected virtual void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        if (w8 == 0) goto B13;
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B12:
        UnresolvedCall();

    B6:
        UnityEngine.Matrix4x4.SetTRS(/* … */);
        return;

    B13:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B12;
        goto B6;
    }

    protected Vector2Int ConvertCalcToCellPosition(Vector3 calcpos)
    {
        if ((w8 & (1UL << 0)) == 0) goto B9;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        if (x8 == 0) goto B6;

    B3:
        // fcmp s1, s2
        // fcmp s0, s2
        return Result();

    B9:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    protected Vector3 ConvertCellToCalcPosition(float x, float y, float cellOffsetX, float cellOffsetY)
    {
        if ((w8 & (1UL << 0)) == 0) goto B45;
        if ((w8 & (1UL << 0)) == 0) goto B55;

    B50:
        if (x8 == 0) goto B21;

    B51:
        // fcmp s10, s0
        // fcmp s9, s0
        if (x9 == 0) goto B56;
        // cmp w8, w10
        if (ArmCondition.GE) goto B10;
        if (ArmCondition.HS) goto B26;
        if (x8 == 0) goto B10;
        goto B20;

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B57;
        if (x0 == 0) goto B13;
        UnresolvedCall();
        if (x0 == 0) goto B27;

    B13:
        if (w8 == 0) goto B24;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B16;
        UnresolvedCall();
        if (x0 == 0) goto B28;

    B16:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B25;
        UnresolvedCall();
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        CP.LogUtility.LogError(/* … */);

    B20:
        return Result();

    B45:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B50;

    B55:
        UnresolvedCall();
        if (x8 != 0) goto B51;

    B21:
        UnresolvedCall();
        goto B40;

    B56:
        UnresolvedCall();
        goto B40;

    B57:
        UnresolvedCall();
        goto B40;

    B24:
        UnresolvedCall();
        goto B40;

    B25:
        UnresolvedCall();
        goto B40;

    B26:
        UnresolvedCall();
        goto B40;

    B27:
        UnresolvedCall();
        UnresolvedCall();
        goto B40;

    B28:
        UnresolvedCall();
        UnresolvedCall();
        goto B40;
        goto B33;
        goto B34;
        goto B34;
        goto B33;

    B33:

    B34:
        // cmp w1, #1
        if (ArmCondition.NE) goto B41;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B39;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B38;
        UnresolvedCall();

    B38:
        CP.LogUtility.LogException(/* … */);
        goto B20;

    B39:
        UnresolvedCall();
        UnresolvedCall();

    B40:
        UnresolvedCall();

    B41:
        UnresolvedCall();
        UnresolvedCall();
    }

    protected void CreateViewMatrix(Transform persTrans)
    {
        if (x1 == 0) goto B6;
        _ = UnityEngine.Transform.rotation;
        UnityEngine.Quaternion.Internal_ToEulerRad(/* … */);
        UnityEngine.Quaternion.Internal_MakePositive(/* … */);
        _ = UnityEngine.Transform.rotation;
        UnityEngine.Quaternion.Internal_ToEulerRad(/* … */);
        UnityEngine.Quaternion.Internal_MakePositive(/* … */);
        _ = UnityEngine.Transform.rotation;
        UnityEngine.Quaternion.Internal_ToEulerRad(/* … */);
        UnityEngine.Quaternion.Internal_MakePositive(/* … */);
        UnityEngine.Quaternion.Internal_FromEulerRad(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if ((w9 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnityEngine.Matrix4x4.SetTRS(/* … */);
        return;

    B6:
        UnresolvedCall();
    }

    protected int GetDrawOrder(Vector2 objectGridSize, Vector2 cellSize, int orderInLayerOffset)
    {
        // cmp w8, #1
        if (ArmCondition.EQ) goto B3;
        if (w8 != 0) goto B4;
        // fcmp s0, s1
        return Result();

    B3:
        // fcmp s5, s0
        return Result();

    B4:
        return Result();
    }

    protected float GetGridShadow(int cellPosX, int cellPosY)
    {
        if (x9 == 0) goto B7;
        if (x8 == 0) goto B7;
        // cmp w9, w10
        if (ArmCondition.GE) goto B19;
        if (ArmCondition.HS) goto B20;
        if (x8 == 0) goto B19;

    B19:
        return Result();

    B7:
        UnresolvedCall();

    B20:
        UnresolvedCall();
    }

    protected virtual void OnClickObject()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>);
    }

    protected void RegisterTapEvent(Transform targetTransform)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B6;
        goto B9;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B9;

    B6:
        if (x20 == 0) goto B19;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B19;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();

    B9:
        if (x0 == 0) goto B19;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (w9 == 0) goto B22;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B14;

    B12:
        return;

    B22:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B12;

    B14:
        if (x20 == 0) goto B19;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B19;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B19;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B19;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        return;

    B19:
        UnresolvedCall();
    }

    protected void RemoveTapEvent()
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B9;

    B3:
        if (x0 == 0) goto B10;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        UnityEngine.Object.Destroy(/* … */);
        TailCall(Unresolved);

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    public virtual void SetTapEvent(bool enable)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B3:
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    protected virtual void Start()
    {
        return;
    }

    protected void UpdateCellPosition()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        return;

    B4:
        UnresolvedCall();
    }

    protected void UpdateCellPosition(float cellOffsetX, float cellOffsetY)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        return;

    B4:
        UnresolvedCall();
    }

    protected void UpdateViewObjectPosition()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B11;
        _ = UnityEngine.Transform.localToWorldMatrix;
        UnityEngine.Matrix4x4.op_Multiply(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        UnityEngine.Matrix4x4.MultiplyPoint(/* … */);
        if (w8 == 0) goto B8;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B9;

    B15:
        return;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B15;

    B9:
        if (x0 == 0) goto B11;
        UnityEngine.Transform.set_position(/* … */);
        return;

    B11:
        UnresolvedCall();
    }

    protected void UpdateViewPosition()
    {
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.Transform.set_localPosition);

    B2:
        UnresolvedCall();
    }

    protected void ViewToCalcPosition()
    {
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B5;
        _ = UnityEngine.Transform.localPosition;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B5;
        _ = UnityEngine.Transform.localPosition;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B5;
        _ = UnityEngine.Transform.localPosition;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Transform.set_localPosition);

    B5:
        UnresolvedCall();
    }

    public Vector2Int get_CellPosition()
    {
        return Result();
    }

    public EventSystemGestureHandler get_EventGestureHandler()
    {
        return Result();
    }

    protected AreaGridData get_GridData()
    {
        return Result();
    }

    public bool get_IsTapEvent()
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
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.Behaviour.get_enabled);

    B8:
        UnresolvedCall();
    }

    public virtual Action<IAreaObject> get_OnClick()
    {
        return Result();
    }

    public virtual AreaObjectRoleType get_RoleType()
    {
        return Result();
    }

    public virtual Vector2 get_Size()
    {
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        return Result();
    }

    protected void set_GridData(AreaGridData value)
    {
        UnresolvedCall();
        if (x8 == 0) goto B2;
        return;

    B2:
        UnresolvedCall();
    }

    public virtual void set_OnClick(Action<IAreaObject> value)
    {
        TailCall(Unresolved);
    }

}
