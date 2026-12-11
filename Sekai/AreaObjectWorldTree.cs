// Sekai.AreaObjectWorldTree
namespace Sekai;

class AreaObjectWorldTree
{
    public AreaObjectWorldTree()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B10;

    B9:
        TailCall(UnityEngine.MonoBehaviour..ctor);

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B10:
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
        goto B33;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B33;

    B6:
        UnityEngine.Component.GetComponentInParent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B75;
        goto B33;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B33;

    B75:
        if (x21 == 0) goto B34;
        if (w8 == 0) goto B79;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B80;
        goto B33;

    B79:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B33;

    B80:
        UnresolvedCall();
        if (x22 == 0) goto B34;
        if (w8 == 0) goto B84;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;
        goto B33;

    B84:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B33;

    B17:
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B89;
        AreaObjectBase.ViewToCalcPosition(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();

    B31:
        if (x8 == 0) goto B34;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B34;
        UnityEngine.Transform.set_localPosition(/* … */);
        if (x0 == 0) goto B34;
        _ = UnityEngine.Component.transform;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B34;
        _ = UnityEngine.Transform.position;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B34;
        _ = UnityEngine.Transform.position;
        if (x20 == 0) goto B34;
        UnityEngine.Transform.set_position(/* … */);
        if (x0 == 0) goto B34;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B34;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B34;
        _ = UnityEngine.Transform.localPosition;
        if (x0 == 0) goto B34;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B34;
        _ = UnityEngine.Transform.localPosition;
        if (x20 == 0) goto B34;
        UnityEngine.Transform.set_localPosition(/* … */);

    B89:
        if (x9 == 0) goto B34;
        // cmp w10, #1
        if (ArmCondition.EQ) goto B94;
        if (w10 != 0) goto B96;
        // fcmp s0, s1
        if (x9 != 0) goto B95;
        goto B34;

    B94:
        // fcmp s1, s0
        if (x9 == 0) goto B34;

    B95:

    B33:
        return;

    B96:
        if (x9 != 0) goto B95;

    B34:
        UnresolvedCall();
    }

    protected override void Awake()
    {
        return;
    }

    private void AwakeProcess()
    {
        AreaObjectBase.Awake(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        return;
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
        TailCall(Sekai.AreaObjectWorldTree.AdjustPosition);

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

    public void DestroyOneShotEffect()
    {
        if (x20 == 0) goto B10;
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B3:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B9;

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        TailCall(UnityEngine.Object.Destroy);

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B4;

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    private void InstantiatResource(WorldTreeCacheData worldTreeCache)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B20;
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
        _ = AreaObjectWorldTree.InstantiateParent;
        if (x8 == 0) goto B20;
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        CP.GameObjectUtility.Instantiate(/* … */);
        if (x0 == 0) goto B20;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        AreaObjectWorldTreeView.Initialize(/* … */);
        AreaObjectWorldTree.AdjustPosition(/* … */);
        if (x0 == 0) goto B20;
        _ = UnityEngine.Component.transform;
        UnresolvedCall();
        AreaObjectBase.UpdateViewObjectPosition(/* … */);
        if (x0 == 0) goto B20;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B20;
        UnityEngine.Transform.Find(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B20;
        if (w8 == 0) goto B19;
        AreaObjectBase.RegisterTapEvent(/* … */);

    B19:
        return;

    B20:
        UnresolvedCall();
    }

    public void InstantiateObject(WorldTreeCacheData worldTreeCache)
    {
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        AreaObjectBase.Awake(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B7;
        if (x0 == 0) goto B7;
        MasterDataManager.GetMasterAreaSpiritWorldTree(/* … */);
        UnresolvedCall();
        TailCall(Sekai.AreaObjectWorldTree.InstantiatResource);

    B7:
        UnresolvedCall();
    }

    protected override void OnClickObject()
    {
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B2;
        TailCall(Sekai.AreaObjectWorldTreeView.PlayAnimation);

    B2:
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
        TailCall(Sekai.AreaObjectWorldTreeView.PauseAnimation);

    B8:
        UnresolvedCall();
    }

    public void PlayAnimation(TreeState state, bool isLoop = false)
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
        TailCall(Sekai.AreaObjectWorldTreeView.PlayAnimation);

    B8:
        UnresolvedCall();
    }

    public void PlayEffect(TreeState state)
    {
        if (x0 == 0) goto B3;
        if (x8 == 0) goto B3;
        TailCall(Sekai.AreaObjectWorldTreeView.PlayTreeEffect);

    B3:
        UnresolvedCall();
    }

    public void PlayEffect(string assetBundleName, TreeState state)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.AreaObjectWorldTreeView.PlayTreeEffect);

    B5:
        UnresolvedCall();
    }

    public void PlaySpawnAnimation()
    {
        return;
    }

    public void RemoveSpawnAnimation()
    {
        return;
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
        TailCall(Sekai.AreaObjectWorldTreeView.ResumuAnimation);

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
        if (x9 == 0) goto B3;
        // cmp w10, #1
        if (ArmCondition.EQ) goto B20;
        if (w10 != 0) goto B22;
        // fcmp s0, s1
        if (x9 != 0) goto B21;
        goto B3;

    B20:
        // fcmp s1, s0
        if (x9 == 0) goto B3;

    B21:
        return;

    B22:
        if (x9 != 0) goto B21;

    B3:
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
        if (x20 == 0) goto B17;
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
        if (x9 == 0) goto B17;
        // cmp w10, #1
        if (ArmCondition.EQ) goto B32;
        if (w10 != 0) goto B33;
        // fcmp s0, s1
        if (x9 != 0) goto B16;
        goto B17;

    B32:
        // fcmp s1, s0
        if (x9 == 0) goto B17;

    B16:
        return;

    B33:
        if (x9 != 0) goto B16;

    B17:
        UnresolvedCall();
    }

    public void UpdateMasterAreaItem(MasterAreaSpiritWorldTree masterAreaSpiritWorldTree)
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
        AreaObjectWorldTreeView.ResumuAnimation(/* … */);
        goto B11;

    B9:
        if (x0 == 0) goto B14;
        AreaObjectWorldTreeView.PauseAnimation(/* … */);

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

    public MasterAreaSpiritWorldTree get_Master()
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

    public Vector2 get_TalkBalloonOffset()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public Transform get_Transform()
    {
        TailCall(UnityEngine.Component.get_transform);
    }

    public Vector3 get_WorldPosition()
    {
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.Transform.get_position);

    B2:
        UnresolvedCall();
    }

    public int get_WorldTreeId()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public override void set_OnClick(Action<IAreaObject> value)
    {
        TailCall(Unresolved);
    }

}
