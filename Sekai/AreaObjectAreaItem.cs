// Sekai.AreaObjectAreaItem
namespace Sekai;

class AreaObjectAreaItem
{
    public AreaObjectAreaItem()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(UnityEngine.MonoBehaviour..ctor);

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void AdjustPosition(bool isViewToCell = false)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B56;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B56;

    B6:
        UnityEngine.Component.GetComponentInParent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        goto B56;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B56;

    B10:
        if (x22 == 0) goto B57;
        if (w8 == 0) goto B14;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;
        goto B56;

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B56;

    B15:
        UnresolvedCall();
        if (x23 == 0) goto B57;
        if (w8 == 0) goto B19;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B20;
        goto B56;

    B19:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B56;

    B20:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B62;
        if (w8 != 0) goto B55;
        if (w9 != 0) goto B60;
        UnresolvedCall();

    B60:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B33;
        if (w20 == 0) goto B33;
        AreaObjectBase.ViewToCalcPosition(/* … */);
        AreaObjectBase.ConvertCalcToCellPosition(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();

    B28:
        if (x8 == 0) goto B57;
        // fcmp s1, s3
        // fcmp s2, s3
        if (w10 != 0) goto B31;

    B31:
        // fcmp s0, s2
        // fcmp s1, s2
        if (w8 != 0) goto B33;

    B33:
        UnresolvedCall();
        if (x8 == 0) goto B57;
        // cmp w8, #1
        if (ArmCondition.HI) goto B36;
        AreaObjectBase.ConvertCellToCalcPosition(/* … */);

    B36:
        AreaObjectBase.UpdateCellPosition(/* … */);
        AreaObjectBase.UpdateViewPosition(/* … */);
        if (w8 != 0) goto B38;
        UnresolvedCall();

    B38:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B44;
        goto B55;

    B62:
        if (w9 != 0) goto B64;
        UnresolvedCall();

    B64:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B55;
        AreaObjectBase.ViewToCalcPosition(/* … */);
        AreaObjectBase.UpdateCellPosition(/* … */);
        AreaObjectBase.UpdateViewPosition(/* … */);

    B44:
        if (x0 == 0) goto B57;
        _ = UnityEngine.Component.transform;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B57;
        _ = UnityEngine.Transform.position;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B57;
        _ = UnityEngine.Transform.position;
        if (x20 == 0) goto B57;
        UnityEngine.Transform.set_position(/* … */);
        if (x0 == 0) goto B57;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B57;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B57;
        _ = UnityEngine.Transform.localPosition;
        if (x0 == 0) goto B57;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B57;
        _ = UnityEngine.Transform.localPosition;
        if (x20 == 0) goto B57;
        UnityEngine.Transform.set_localPosition(/* … */);

    B55:
        AreaObjectAreaItem.UpdateDrawOrder(/* … */);

    B56:
        return;

    B57:
        UnresolvedCall();
    }

    protected override void Awake()
    {
        return;
    }

    private void AwakeProcess()
    {
        TailCall(Sekai.AreaObjectBase.Awake);
    }

    public void CreateDebugInstance()
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B8;

    B3:
        if (w8 == 0) goto B12;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B13;

    B5:
        TailCall(Sekai.AreaObjectAreaItem.AdjustPosition);

    B6:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B3;

    B8:
        UnityEngine.Component.GetComponentInParent<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B11;
        AreaDataController.SetupHierarchy(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B5;

    B13:
        return;
    }

    public void DeleteObject()
    {
        if ((w8 & (1UL << 0)) == 0) goto B8;
        if ((w8 & (1UL << 0)) == 0) goto B9;

    B2:
        if (w8 == 0) goto B10;

    B3:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B11;

    B4:
        if (x0 == 0) goto B12;
        _ = UnityEngine.Component.gameObject;
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnityEngine.Object.Destroy(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);

    B8:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B9:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B4;

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    public void DeleteObjectImmediate()
    {
        if ((w8 & (1UL << 0)) == 0) goto B8;
        if ((w8 & (1UL << 0)) == 0) goto B9;

    B2:
        if (w8 == 0) goto B10;

    B3:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B11;

    B4:
        if (x0 == 0) goto B12;
        _ = UnityEngine.Component.gameObject;
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnityEngine.Object.DestroyImmediate(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);

    B8:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B9:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B4;

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    private void InstantiatResource(AreaItemCacheData areaItemCache)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B14;
        if (w8 == 0) goto B8;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B9;

    B5:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        TailCall(UnityEngine.Debug.LogError);

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B5;

    B9:
        _ = AreaObjectAreaItem.InstantiateParent;
        if (x8 == 0) goto B14;
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        CP.GameObjectUtility.Instantiate(/* … */);
        if (x0 == 0) goto B14;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B14;
        AreaObjectAreaItemView.Initialize(/* … */);
        AreaObjectAreaItem.AdjustPosition(/* … */);
        if (x0 == 0) goto B14;
        _ = UnityEngine.Component.transform;
        UnresolvedCall();
        AreaObjectBase.UpdateViewObjectPosition(/* … */);
        return;

    B14:
        UnresolvedCall();
    }

    public void InstantiateObject(AreaItemCacheData areaItemCache)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        AreaObjectBase.Awake(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B5;
        if (x0 == 0) goto B5;
        MasterDataManager.GetMasterAreaItem(/* … */);
        UnresolvedCall();
        TailCall(Sekai.AreaObjectAreaItem.InstantiatResource);

    B5:
        UnresolvedCall();
    }

    public void PauseAnimation()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B8;
        TailCall(Sekai.AreaObjectAreaItemView.PauseAnimation);

    B8:
        UnresolvedCall();
    }

    public void PlayAnimation(string animationName, float normalizedStartTime, bool isLoop = false)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B8;
        TailCall(Sekai.AreaObjectAreaItemView.PlayAnimation);

    B8:
        UnresolvedCall();
    }

    public void PlaySpawnAnimation()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if ((w8 & (1UL << 0)) == 0) goto B6;

    B2:
        if (w8 == 0) goto B7;

    B3:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;
        goto B35;

    B5:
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
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B35;

    B8:
        if (x0 == 0) goto B36;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B36;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B36;
        UnityEngine.Transform.Find(/* … */);
        if (w8 == 0) goto B14;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B15;
        goto B30;

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B30;

    B15:
        UnityEngine.Resources.Load<object>(/* … */);
        if (x20 == 0) goto B36;
        _ = UnityEngine.Transform.parent;
        CP.GameObjectUtility.Instantiate(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B36;
        UnityEngine.GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B36;
        // cmp w8, #1
        if (ArmCondition.LT) goto B30;
        goto B22;

    B21:
        UnityEngine.Renderer.set_sortingOrder(/* … */);
        // cmp w23, w8
        if (ArmCondition.GE) goto B30;

    B22:
        if (x22 == 0) goto B36;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        _ = UnityEngine.Object.name;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B27;
        if (x8 == 0) goto B36;
        if (x21 == 0) goto B36;
        goto B21;

    B27:
        if (x8 == 0) goto B36;
        if (x21 == 0) goto B36;
        goto B21;

    B30:
        if (x0 == 0) goto B36;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B36;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        UnityEngine.Resources.Load<object>(/* … */);
        if (x19 == 0) goto B36;
        UnityEngine.Animator.set_runtimeAnimatorController(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B36;
        SoundManager.PlaySEOneShot(/* … */);

    B35:
        return;

    B36:
        UnresolvedCall();
    }

    public void RemoveSpawnAnimation()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B16;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B16;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B10;

    B19:
        if (w9 == 0) goto B22;

    B20:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B23;

    B8:
        return;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B19;

    B10:
        if (x20 == 0) goto B16;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        UnityEngine.Object.Destroy(/* … */);
        if (w9 != 0) goto B20;

    B22:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B23:
        if (w9 != 0) goto B25;
        UnresolvedCall();

    B25:
        UnityEngine.Object.Destroy(/* … */);
        return;

    B16:
        UnresolvedCall();
    }

    public void ResumeAnimation(float timeScale = 1)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B8;
        TailCall(Sekai.AreaObjectAreaItemView.ResumuAnimation);

    B8:
        UnresolvedCall();
    }

    protected override void Start()
    {
        return;
    }

    private void Update()
    {
        return;
    }

    private void UpdateDrawOrder()
    {
        if (x9 == 0) goto B8;
        // cmp w10, #1
        if (ArmCondition.EQ) goto B5;
        if (w10 != 0) goto B7;
        // fcmp s0, s1
        if (x0 != 0) goto B6;
        goto B8;

    B5:
        // fcmp s1, s0
        if (x0 == 0) goto B8;

    B6:
        TailCall(Sekai.AreaObjectAreaItemView.SetDrawOrder);

    B7:
        if (x0 != 0) goto B6;

    B8:
        UnresolvedCall();
    }

    private void UpdateDrawOrderForEditor()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Component.GetComponentInParent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B4:
        return;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;

    B6:
        if (x20 == 0) goto B15;
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;
        goto B11;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;

    B11:
        UnresolvedCall();
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;
        AreaObjectAreaItem.UpdateDrawOrder(/* … */);
        return;

    B15:
        UnresolvedCall();
    }

    public void UpdateMasterAreaItem(MasterAreaItem masterAreaItem)
    {
        TailCall(Unresolved);
    }

    public void Visible(bool isVisible)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (w19 == 0) goto B9;
        if (x0 == 0) goto B14;
        AreaObjectAreaItemView.ResumuAnimation(/* … */);
        goto B11;

    B9:
        if (x0 == 0) goto B14;
        AreaObjectAreaItemView.PauseAnimation(/* … */);

    B11:
        if (x0 == 0) goto B14;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B14;
        TailCall(UnityEngine.GameObject.SetActive);

    B14:
        UnresolvedCall();
    }

    public int get_AreaItemId()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public ColorFader get_ColorFader()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public Transform get_InstantiateParent()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B10;

    B9:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B3;

    B6:
        UnityEngine.Component.GetComponentInParent<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B8;
        UnresolvedCall();
        return Result();

    B8:
        UnresolvedCall();
    }

    public bool get_IsPut()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(UnityEngine.Object.op_Inequality);
    }

    public MasterAreaItem get_Master()
    {
        return Result();
    }

    public override Action<IAreaObject> get_OnClick()
    {
        return Result();
    }

    public override AreaObjectRoleType get_RoleType()
    {
        return Result();
    }

    public override Vector2 get_Size()
    {
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        return Result();
    }

    public Vector3 get_WorldPosition()
    {
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.Transform.get_position);

    B2:
        UnresolvedCall();
    }

    public override void set_OnClick(Action<IAreaObject> value)
    {
        TailCall(Unresolved);
    }

}
