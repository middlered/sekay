// Sekai.AreaIconShop
namespace Sekai;

class AreaIconShop
{
    public AreaIconShop()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    protected override void Awake()
    {
        return;
    }

    protected void AwakeProcess()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnityEngine.Component.GetComponentInParent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        return;
    }

    private void CreateIcon()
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
        CallIndirect(x9);
        if (x0 == 0) goto B38;
        AreaIconResource.GetContentSprite(/* … */);
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B7;
        goto B37;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B37;

    B7:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B38;
        AssetManager.LoadResource<object>(/* … */);
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B37;
        goto B12;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B37;

    B12:
        _ = CP.SingletonMonoBehaviour<object>.ExistsInstance;
        if (w0 == 0) goto B16;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B38;
        MasterDataManager.GetMasterShop(/* … */);
        if (x0 == 0) goto B37;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B21;

    B16:
        if (x19 == 0) goto B38;
        if (x21 == 0) goto B38;

    B19:
        UnityEngine.U2D.SpriteAtlas.GetSprite(/* … */);
        if (x19 == 0) goto B38;
        TailCall(UnityEngine.SpriteRenderer.set_sprite);

    B21:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B25;
        if (x19 == 0) goto B38;
        if (x21 == 0) goto B38;
        goto B19;

    B25:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B29;
        if (x19 == 0) goto B38;
        if (x21 == 0) goto B38;
        goto B19;

    B29:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B33;
        if (x19 == 0) goto B38;
        if (x21 == 0) goto B38;
        goto B19;

    B33:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B37;
        if (x19 == 0) goto B38;
        if (x21 == 0) goto B38;
        goto B19;

    B37:
        return;

    B38:
        UnresolvedCall();
    }

    public void HideWithRelatedObjects()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B14;
        UnityEngine.GameObject.SetActive(/* … */);
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x20 == 0) goto B13;
        // cmp w8, #1
        if (ArmCondition.LT) goto B13;
        goto B7;

    B6:
        // cmp x21, x8
        if (ArmCondition.GE) goto B13;

    B7:
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B6;
        goto B11;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B6;

    B11:
        if (x19 == 0) goto B14;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B6;

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    protected override void OnClickObject()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallIndirect(x9);
        TailCall(CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>);
    }

    public void Setup()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnityEngine.Component.GetComponentInParent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        AreaIconShop.CreateIcon(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        CallIndirect(x9);
        CallIndirect(x9);
        AreaIconBase.AddTapEvent(/* … */);
        return;
    }

    public void Setup(int shopId)
    {
        TailCall(Sekai.AreaIconShop.Setup);
    }

    public void ShowWithRelatedObjects()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B16;
        UnityEngine.GameObject.SetActive(/* … */);
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x21 == 0) goto B13;
        // cmp w8, #1
        if (ArmCondition.LT) goto B13;
        goto B7;

    B6:
        // cmp x22, x8
        if (ArmCondition.GE) goto B13;

    B7:
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B6;
        goto B11;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B6;

    B11:
        if (x20 == 0) goto B16;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B6;

    B13:
        if ((w8 & (1UL << 0)) == 0) goto B15;
        return;

    B15:
        TailCall(Sekai.AreaIconShop.Setup);

    B16:
        UnresolvedCall();
    }

    public void UpdateReadHistory()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    private void UpdateReadHistoryCore()
    {
        // Async MoveNext: 1060 bytes, 58 blocks, 18 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_ExistsInstance x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.AreaIconResource.GetContentSprite x1
        // Async call: Sekai.AreaUtility.IsExistsUnreadHistory x1
        // Async call: Sekai.MasterDataManager.GetMasterShop x1
        // Async call: UnityEngine.Component.get_gameObject x2
        // Async call: UnityEngine.GameObject.SetActive x2
        // Async call: UnityEngine.Object.op_Equality x1
        // Generated implementations: 2, 1072 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    public bool get_IsHiddenByRelease()
    {
        return Result();
    }

    public override AreaObjectRoleType get_RoleType()
    {
        return Result();
    }

    public int get_ShopId()
    {
        return Result();
    }

    public override Vector2 get_Size()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B9;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        TailJumpIndirect(x2);

    B8:
        TailJumpIndirect(x2);

    B9:
        UnresolvedCall();
    }

    public Transform get_Transform()
    {
        TailCall(UnityEngine.Component.get_transform);
    }

    private void set_IsHiddenByRelease(bool value)
    {
        return;
    }

}
