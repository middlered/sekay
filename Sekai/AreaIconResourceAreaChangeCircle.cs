// Sekai.AreaIconResourceAreaChangeCircle
namespace Sekai;

class AreaIconResourceAreaChangeCircle
{
    public AreaIconResourceAreaChangeCircle()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Active()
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
        TailCall(Sekai.AreaChangeIconHUD.FadeIn);

    B8:
        UnresolvedCall();
    }

    public void Deactive()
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
        TailCall(Sekai.AreaChangeIconHUD.FadeOut);

    B8:
        UnresolvedCall();
    }

    public void FadeIn(float duration)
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
        TailCall(Sekai.AreaChangeIconHUD.FadeIn);

    B8:
        UnresolvedCall();
    }

    public void FadeOut(float duration)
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
        TailCall(Sekai.AreaChangeIconHUD.FadeOut);

    B8:
        UnresolvedCall();
    }

    private void LateUpdate()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B26;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B26;

    B6:
        if (x8 == 0) goto B27;
        if (x0 == 0) goto B27;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B27;
        _ = UnityEngine.Transform.position;
        if (x20 == 0) goto B27;
        UnityEngine.Camera.WorldToScreenPoint(/* … */);
        _ = UnityEngine.Screen.width;
        // fcmp s8, s1
        if (ArmCondition.MI) goto B14;
        if (x0 == 0) goto B27;
        // cmp w8, #1
        if (ArmCondition.NE) goto B17;
        AreaChangeIconHUD.Close(/* … */);
        goto B17;

    B14:
        if (x0 == 0) goto B27;
        // cmp w8, #3
        if (ArmCondition.NE) goto B17;
        AreaChangeIconHUD.Open(/* … */);

    B17:
        if (x8 == 0) goto B27;
        // cmp w8, #2
        if (ArmCondition.HI) goto B26;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B27;
        _ = UnityEngine.Transform.position;
        if (x8 == 0) goto B27;
        if (x0 == 0) goto B27;
        UnityEngine.Camera.WorldToScreenPoint(/* … */);
        if (x0 == 0) goto B27;
        UnityEngine.Camera.ScreenToWorldPoint(/* … */);
        if (x0 == 0) goto B27;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B27;
        TailCall(UnityEngine.Transform.set_position);

    B26:
        return;

    B27:
        UnresolvedCall();
    }

    public void Setup(AreaIconAreaChange iconAreaChange, AreaCamera areaCamera, Camera uiCamera, Transform uiTransform, Action onClickHUD)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnityEngine.Resources.Load<object>(/* … */);
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B6;
        if (x0 == 0) goto B6;
        AreaChangeIconHUD.Setup(/* … */);
        if (x0 == 0) goto B6;
        TailCall(Unresolved);

    B6:
        UnresolvedCall();
    }

    public bool get_Enabled()
    {
        return Result();
    }

    public void set_Enabled(bool value)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B9;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B9;

    B6:
        if (x0 == 0) goto B11;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.SetActive(/* … */);

    B9:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B11;
        TailCall(UnityEngine.GameObject.SetActive);

    B11:
        UnresolvedCall();
    }

}
