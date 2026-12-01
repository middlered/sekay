// Sekai.AreaObjectStaticView
namespace Sekai;

class AreaObjectStaticView
{
    public AreaObjectStaticView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void AddViewContainer(Transform findTrans)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B6:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x19 == 0) goto B12;
        _ = UnityEngine.Component.gameObject;
        if (x21 == 0) goto B12;
        UnresolvedCall();
        if (x21 == 0) goto B12;
        if (x0 == 0) goto B12;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B12;
        UnresolvedCall();
        return;

    B12:
        UnresolvedCall();
    }

    protected void Awake()
    {
        return;
    }

    public void Create(GameObject conentRoot)
    {
        UnresolvedCall();
        if (x0 == 0) goto B2;
        _ = UnityEngine.GameObject.transform;
        TailCall(Sekai.AreaObjectStaticView.AddViewContainer);

    B2:
        UnresolvedCall();
    }

    public void SetDrawOrder(int orderInLayer)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B15;
        if (x21 == 0) goto B16;
        // cmp w8, #1
        if (ArmCondition.LT) goto B15;
        goto B18;

    B6:
        UnresolvedCall();

    B7:
        CallIndirect(x8);
        // cmp w22, w8
        if (ArmCondition.GE) goto B15;

    B18:
        if (x20 == 0) goto B16;
        if (x9 == 0) goto B6;

    B11:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B14;
        if (ArmCondition.NE) goto B11;
        goto B6;

    B14:
        goto B7;

    B15:
        return;

    B16:
        UnresolvedCall();
    }

    public void SetUp()
    {
        if (x0 == 0) goto B2;
        _ = UnityEngine.GameObject.transform;
        TailCall(Sekai.AreaObjectStaticView.AddViewContainer);

    B2:
        UnresolvedCall();
    }

    protected void Start()
    {
        return;
    }

    public bool get_IsInitializedView()
    {
        // cmp x8, #0
        return Result();
    }

}
