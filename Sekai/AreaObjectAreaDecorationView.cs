// Sekai.AreaObjectAreaDecorationView
namespace Sekai;

class AreaObjectAreaDecorationView
{
    public AreaObjectAreaDecorationView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        TailCall(Unresolved);
    }

    public void Initialize()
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
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B49;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B8;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B9;

    B5:
        if (w8 == 0) goto B11;

    B6:
        if (x19 != 0) goto B12;
        goto B49;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B5;

    B9:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B49;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B11:
        UnresolvedCall();
        if (x19 == 0) goto B49;

    B12:
        if (x0 == 0) goto B49;
        ColorFader.Initialize(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B49;
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B49;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B49;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B49;
        goto B19;

    B18:
        if (x8 == 0) goto B49;

    B19:
        // cmp w26, w9
        if (ArmCondition.GE) goto B48;
        if (x0 == 0) goto B49;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x24 == 0) goto B49;
        if (x23 == 0) goto B24;
        UnresolvedCall();
        if (x0 == 0) goto B50;

    B24:
        // cmp w26, w8
        if (ArmCondition.HS) goto B47;
        UnresolvedCall();
        if (x8 == 0) goto B49;
        // cmp w26, w9
        if (ArmCondition.HS) goto B47;
        if (w9 == 0) goto B41;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B42;

    B29:
        UnresolvedCall();
        if (x8 == 0) goto B49;
        // cmp w26, w9
        if (ArmCondition.HS) goto B47;
        if (x0 == 0) goto B49;
        _ = UnityEngine.Object.name;
        if (x23 == 0) goto B49;
        if (x0 == 0) goto B35;
        UnresolvedCall();
        if (x0 == 0) goto B50;

    B35:
        if (w8 == 0) goto B47;
        UnresolvedCall();
        if (w8 != 0) goto B38;
        UnresolvedCall();

    B38:
        CP.LogUtility.LogError(/* … */);
        if (x23 == 0) goto B49;
        // cmp w26, w8
        if (ArmCondition.HS) goto B47;
        goto B18;

    B41:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B29;

    B42:
        if (x8 == 0) goto B49;
        // cmp w26, w9
        if (ArmCondition.HS) goto B47;
        if (x0 == 0) goto B49;
        _ = UnityEngine.Renderer.sortingOrder;
        if (x23 == 0) goto B49;
        // cmp w26, w8
        if (ArmCondition.LO) goto B18;

    B47:
        UnresolvedCall();

    B48:
        AreaObjectAreaDecorationView.InitializeAnimation(/* … */);
        return;

    B49:
        UnresolvedCall();

    B50:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void InitializeAnimation()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B14;
        goto B5;

    B4:
        if (x8 == 0) goto B15;

    B5:
        // cmp x22, x9
        if (ArmCondition.GE) goto B14;
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;
        goto B10;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;

    B10:
        if (x20 == 0) goto B15;
        _ = Spine.Unity.SkeletonAnimation.AnimationName;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;
        _ = Spine.Unity.SkeletonAnimation.AnimationState;
        _ = Spine.Unity.SkeletonAnimation.AnimationName;
        if (x21 == 0) goto B15;
        Spine.AnimationState.SetAnimation(/* … */);
        goto B4;

    B14:
        return;

    B15:
        UnresolvedCall();
    }

    public void PauseAnimation()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B14;
        goto B5;

    B4:
        if (x8 == 0) goto B15;

    B5:
        // cmp x23, x9
        if (ArmCondition.GE) goto B14;
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B4;
        goto B10;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B4;

    B10:
        if (x8 == 0) goto B15;
        // cmp x23, x9
        if (ArmCondition.HS) goto B16;
        if (x9 == 0) goto B15;
        goto B4;

    B14:
        return;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
    }

    public void PlayAnimation(string animationName, bool isLoop)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B16;
        goto B6;

    B4:
        Spine.AnimationState.SetAnimation(/* … */);

    B5:
        if (x8 == 0) goto B15;

    B6:
        // cmp x25, x9
        if (ArmCondition.GE) goto B16;
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B5;
        goto B11;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B5;

    B11:
        if (x8 == 0) goto B15;
        // cmp x25, x9
        if (ArmCondition.HS) goto B17;
        if (x0 == 0) goto B15;
        _ = Spine.Unity.SkeletonAnimation.AnimationState;
        if (x0 != 0) goto B4;

    B15:
        UnresolvedCall();

    B16:
        return;

    B17:
        UnresolvedCall();
    }

    public void ResumeAnimation(float timeScale = 1)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B14;
        goto B5;

    B4:
        if (x8 == 0) goto B15;

    B5:
        // cmp x23, x9
        if (ArmCondition.GE) goto B14;
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B4;
        goto B10;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B4;

    B10:
        if (x8 == 0) goto B15;
        // cmp x23, x9
        if (ArmCondition.HS) goto B16;
        if (x9 == 0) goto B15;
        goto B4;

    B14:
        return;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
    }

    public void SetDrawOrder(int orderInLayer)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B17;
        goto B6;

    B4:
        UnityEngine.Renderer.set_sortingOrder(/* … */);

    B5:
        if (x8 == 0) goto B22;

    B6:
        // cmp x22, x9
        if (ArmCondition.GE) goto B17;
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B5;
        goto B11;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B5;

    B11:
        if (x8 == 0) goto B22;
        // cmp x22, x9
        if (ArmCondition.HS) goto B24;
        if (x9 == 0) goto B22;
        // cmp x22, x10
        if (ArmCondition.HS) goto B24;
        if (x0 != 0) goto B4;
        goto B22;

    B17:
        if (x8 == 0) goto B23;

    B19:
        // cmp w21, w9
        if (ArmCondition.GE) goto B23;
        if (x0 == 0) goto B22;
        CP.OrderInLayerSetter.set_OrderInLayer(/* … */);
        if (x8 != 0) goto B19;

    B22:
        UnresolvedCall();

    B23:
        return;

    B24:
        UnresolvedCall();
    }

    public ColorFader get_ColorFader()
    {
        return Result();
    }

    public int get_DrawOrder()
    {
        return Result();
    }

    public AreaObjectOriginPosition get_OriginPosition()
    {
        return Result();
    }

}
