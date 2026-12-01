// Sekai.AreaObjectAreaDecoration
namespace Sekai;

class AreaObjectAreaDecoration
{
    public AreaObjectAreaDecoration()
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
        goto B39;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B39;

    B6:
        UnityEngine.Component.GetComponentInParent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        goto B39;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B39;

    B10:
        if (x21 == 0) goto B40;
        if (w8 == 0) goto B14;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;
        goto B39;

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B39;

    B15:
        UnresolvedCall();
        if (x22 == 0) goto B40;
        if (w8 == 0) goto B19;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B20;
        goto B39;

    B19:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B39;

    B20:
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B38;
        AreaObjectBase.ViewToCalcPosition(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();

    B25:
        if (x8 == 0) goto B40;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B40;
        UnityEngine.Transform.set_localPosition(/* … */);
        if (x0 == 0) goto B40;
        _ = UnityEngine.Component.transform;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B40;
        _ = UnityEngine.Transform.position;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B40;
        _ = UnityEngine.Transform.position;
        if (x20 == 0) goto B40;
        UnityEngine.Transform.set_position(/* … */);
        if (x0 == 0) goto B40;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B40;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B40;
        _ = UnityEngine.Transform.localPosition;
        if (x0 == 0) goto B40;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B40;
        _ = UnityEngine.Transform.localPosition;
        if (x20 == 0) goto B40;
        UnityEngine.Transform.set_localPosition(/* … */);

    B38:
        AreaObjectAreaDecoration.UpdateDrawOrder(/* … */);

    B39:
        return;

    B40:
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
        if (w9 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnityEngine.Object.Destroy(/* … */);
        UnresolvedCall();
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

    public void InstantiateObject(AreaDecorationCacheData cacheData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        AreaObjectBase.Awake(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B13;
        if (x0 == 0) goto B13;
        MasterDataManager.GetMasterAreaDecoration(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B6;
        TailCall(Sekai.AreaObjectAreaDecoration.InstantiateResource);

    B6:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B13;
        if (x0 == 0) goto B9;
        UnresolvedCall();
        if (x0 == 0) goto B15;

    B9:
        if (w8 == 0) goto B14;
        UnresolvedCall();
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        CP.LogUtility.LogError(/* … */);
        return;

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void InstantiateResource(AreaDecorationCacheData cacheData)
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
        if (x20 == 0) goto B38;
        if (w8 == 0) goto B18;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B19;

    B5:
        UnresolvedCall();
        if (x8 == 0) goto B7;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);

    B7:
        UnresolvedCall();
        if (x20 == 0) goto B38;
        if (x0 == 0) goto B10;
        UnresolvedCall();
        if (x0 == 0) goto B40;

    B10:
        if (w8 == 0) goto B39;
        UnresolvedCall();
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B38;
        _ = UnityEngine.Object.name;
        if (x0 == 0) goto B14;
        UnresolvedCall();
        if (x0 == 0) goto B40;

    B14:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B39;
        UnresolvedCall();
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        CP.LogUtility.LogError(/* … */);
        return;

    B18:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B5;

    B19:
        _ = AreaObjectAreaDecoration.InstantiateParent;
        if (x8 == 0) goto B21;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);

    B21:
        System.Nullable<__Il2CppFullySharedGenericStructType>.ToString(/* … */);
        System.String.Concat(/* … */);
        CP.GameObjectUtility.Instantiate(/* … */);
        if (x0 == 0) goto B38;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B26;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B27;

    B24:
        if (x0 != 0) goto B28;
        goto B38;

    B26:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B24;

    B27:
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B38;

    B28:
        AreaObjectAreaDecorationView.Initialize(/* … */);
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w9 == 0) goto B31;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B32;
        goto B36;

    B31:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B36;

    B32:
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w9 != 0) goto B34;
        UnresolvedCall();

    B34:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B36;
        _ = UnityEngine.GameObject.transform;
        AreaObjectBase.RegisterTapEvent(/* … */);

    B36:
        AreaObjectAreaDecoration.AdjustPosition(/* … */);
        if (x0 == 0) goto B38;
        _ = UnityEngine.Component.transform;
        UnresolvedCall();
        AreaObjectBase.UpdateViewObjectPosition(/* … */);
        return;

    B38:
        UnresolvedCall();

    B39:
        UnresolvedCall();

    B40:
        UnresolvedCall();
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
        TailCall(Sekai.AreaObjectAreaDecorationView.PauseAnimation);

    B8:
        UnresolvedCall();
    }

    public void PlayAnimation(string animationName, bool isLoop = false)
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
        TailCall(Sekai.AreaObjectAreaDecorationView.PlayAnimation);

    B8:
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
        TailCall(Sekai.AreaObjectAreaDecorationView.ResumeAnimation);

    B8:
        UnresolvedCall();
    }

    protected override void Start()
    {
        return;
    }

    private void UpdateDrawOrder()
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
        if (x9 == 0) goto B14;
        // cmp w10, #1
        if (ArmCondition.EQ) goto B11;
        if (w10 != 0) goto B13;
        // fcmp s0, s1
        if (x0 != 0) goto B12;
        goto B14;

    B11:
        // fcmp s1, s0
        if (x0 == 0) goto B14;

    B12:
        TailCall(Sekai.AreaObjectAreaDecorationView.SetDrawOrder);

    B13:
        if (x0 != 0) goto B12;

    B14:
        UnresolvedCall();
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
        AreaObjectAreaDecorationView.ResumeAnimation(/* … */);
        goto B11;

    B9:
        if (x0 == 0) goto B14;
        AreaObjectAreaDecorationView.PauseAnimation(/* … */);

    B11:
        if (x0 == 0) goto B14;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B14;
        TailCall(UnityEngine.GameObject.SetActive);

    B14:
        UnresolvedCall();
    }

    public ColorFader get_ColorFader()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        return Result();
    }

    public int get_DecorationId()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        return Result();
    }

    public Transform get_InstantiateParent()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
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
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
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
