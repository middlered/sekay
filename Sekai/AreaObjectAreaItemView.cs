// Sekai.AreaObjectAreaItemView
namespace Sekai;

class AreaObjectAreaItemView
{
    public AreaObjectAreaItemView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B4;
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
    }

    public void Initialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B14;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B8;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B9;

    B5:
        if (w8 == 0) goto B11;

    B6:
        if (x19 != 0) goto B12;
        goto B14;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B5;

    B9:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B14;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B11:
        UnresolvedCall();
        if (x19 == 0) goto B14;

    B12:
        if (x0 == 0) goto B14;
        ColorFader.Initialize(/* … */);
        return;

    B14:
        UnresolvedCall();
    }

    public void OnDisable()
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
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B6:
        if (x0 == 0) goto B8;
        UnityEngine.Animator.GetCurrentAnimatorStateInfo(/* … */);
        _ = UnityEngine.AnimatorStateInfo.normalizedTime;
        return;

    B8:
        UnresolvedCall();
    }

    public void OnEnable()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B3:
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.Animator.Play);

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

    public void PauseAnimation()
    {
        if ((w8 & (1UL << 0)) == 0) goto B17;
        if (w9 == 0) goto B18;

    B16:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B7;

    B3:
        if (x9 != 0) goto B9;
        goto B13;

    B17:
        UnresolvedCall();
        if (w9 != 0) goto B16;

    B18:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B7:
        if (x0 == 0) goto B14;
        UnityEngine.Animator.set_speed(/* … */);
        if (x9 == 0) goto B13;

    B9:
        // cmp w8, #1
        if (ArmCondition.LT) goto B13;

    B11:
        if (x10 == 0) goto B14;
        if (ArmCondition.NE) goto B11;

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    public void PlayAnimation(string animationName, float normalizedStartTime, bool isLoop)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B11;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B11;

    B6:
        if (x0 == 0) goto B25;
        UnityEngine.Animator.GetCurrentAnimatorStateInfo(/* … */);
        _ = UnityEngine.AnimatorStateInfo.loop;
        if (w0 == 0) goto B9;
        UnityEngine.AnimatorStateInfo.IsName(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;

    B9:
        if (x0 == 0) goto B25;
        UnityEngine.Animator.Play(/* … */);

    B11:
        if (x22 == 0) goto B24;
        // cmp w8, #1
        if (ArmCondition.LT) goto B24;
        goto B15;

    B22:
        SpineModel.ChangeAnimation(/* … */);
        if (x0 == 0) goto B25;

    B14:
        // cmp w23, w8
        if (ArmCondition.GE) goto B24;

    B15:
        if (x21 == 0) goto B25;
        SpineModel.FindAnimation(/* … */);
        if (x0 == 0) goto B14;
        if (x0 == 0) goto B25;
        Spine.AnimationState.GetCurrent(/* … */);
        if (x0 == 0) goto B22;
        // cmp w8, #1
        if (ArmCondition.NE) goto B22;
        if (x8 == 0) goto B25;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B22;
        goto B14;

    B24:
        return;

    B25:
        UnresolvedCall();
    }

    public void ResumuAnimation(float timeScale = 1)
    {
        if ((w8 & (1UL << 0)) == 0) goto B17;
        if (w9 == 0) goto B18;

    B16:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B7;

    B3:
        if (x9 != 0) goto B9;
        goto B13;

    B17:
        UnresolvedCall();
        if (w9 != 0) goto B16;

    B18:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B7:
        if (x0 == 0) goto B14;
        UnityEngine.Animator.set_speed(/* … */);
        if (x9 == 0) goto B13;

    B9:
        // cmp w8, #1
        if (ArmCondition.LT) goto B13;

    B11:
        if (x10 == 0) goto B14;
        if (ArmCondition.NE) goto B11;

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    public void SetDrawOrder(int orderInLayer)
    {
        if (x21 == 0) goto B5;
        // cmp w8, #1
        if (ArmCondition.LT) goto B5;

    B3:
        if (x0 == 0) goto B16;
        AreaSpriteRenderer.SetOrderInLayerOfGroup(/* … */);
        // cmp w22, w8
        if (ArmCondition.LT) goto B3;

    B5:
        if (x21 == 0) goto B10;
        // cmp w8, #1
        if (ArmCondition.LT) goto B10;

    B8:
        if (x0 == 0) goto B16;
        SpineModel.set_SortingOrder(/* … */);
        // cmp w22, w8
        if (ArmCondition.LT) goto B8;

    B10:
        if (x20 == 0) goto B15;
        // cmp w8, #1
        if (ArmCondition.LT) goto B15;

    B13:
        if (x0 == 0) goto B16;
        CP.OrderInLayerSetter.set_OrderInLayer(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B13;

    B15:
        return;

    B16:
        UnresolvedCall();
    }

    public void SpawnAnimationLanding()
    {
        return;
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
