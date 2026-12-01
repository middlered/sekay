// Sekai.ColorFader
namespace Sekai;

class ColorFader
{
    public ColorFader()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void ActiveSprite()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
    }

    private void Awake()
    {
        ColorFader.Initialize(/* … */);
        if (w0 == 0) goto B5;
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;
        if (x1 == 0) goto B4;
        // cmp w8, #2
        if (ArmCondition.GE) goto B6;

    B4:
        TailCall(Sekai.ColorFader.DeactiveSprite);

    B5:
        return;

    B6:
        TailCall(Sekai.ColorFader.PlayColorTable);
    }

    private void DeactiveSprite()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        if (x20 != 0) goto B6;
        goto B20;

    B4:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x20 == 0) goto B20;

    B6:
        if (x9 == 0) goto B10;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B12;
        if (ArmCondition.NE) goto B8;

    B10:
        UnresolvedCall();
        CallIndirect(x8);
        // fcmp s3, #0.0
        if (ArmCondition.LS) goto B21;
        goto B19;

    B12:
        CallIndirect(x8);
        // fcmp s3, #0.0
        if (ArmCondition.HI) goto B19;

    B21:
        // cmp w8, #1
        if (ArmCondition.NE) goto B19;
        if (w8 == 0) goto B18;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B19;

    B16:
        if (x0 == 0) goto B20;
        TailCall(UnityEngine.GameObject.SetActive);

    B18:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B16;

    B19:
        return;

    B20:
        UnresolvedCall();
    }

    public bool FindFadeTarget(bool isForce = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if ((w19 & (1UL << 0)) != 0) goto B4;
        if (x8 != 0) goto B13;

    B4:
        ColorFader.FindSpriteType(/* … */);
        UnresolvedCall();
        if (x19 == 0) goto B10;
        if (x9 == 0) goto B9;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B11;
        if (ArmCondition.NE) goto B7;

    B9:
        UnresolvedCall();
        goto B14;

    B10:
        return Result();

    B11:

    B14:
        CallIndirect(x8);

    B13:
        return Result();
    }

    private ColorFader.ITargetColorObj FindSpriteType()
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

    B2:
        if (x0 == 0) goto B32;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        goto B7;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;

    B7:
        goto B57;

    B8:
        if (x0 == 0) goto B32;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B12;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B25;
        goto B51;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B51;

    B25:

    B50:
        // cmp w8, #0
        goto B57;

    B51:
        if (x0 == 0) goto B32;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w9 == 0) goto B55;
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B58;
        goto B56;

    B55:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B58;

    B56:

    B57:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        return Result();

    B58:
        if (x0 == 0) goto B32;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w9 == 0) goto B62;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B13;
        goto B63;

    B62:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B63;

    B13:
        goto B50;

    B63:
        // cmp w8, #1
        if (ArmCondition.NE) goto B46;
        if (x0 == 0) goto B32;
        UnityEngine.GameObject.GetComponentInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (w9 != 0) goto B66;
        UnresolvedCall();

    B66:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        if (x0 == 0) goto B32;
        UnityEngine.GameObject.GetComponentInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (w9 != 0) goto B69;
        UnresolvedCall();

    B69:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B25;
        if (x0 == 0) goto B32;
        UnityEngine.GameObject.GetComponentInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (w9 != 0) goto B72;
        UnresolvedCall();

    B72:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B56;
        if (x0 == 0) goto B32;
        UnityEngine.GameObject.GetComponentInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (w9 != 0) goto B76;
        UnresolvedCall();

    B76:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B13;

    B46:
        return Result();

    B32:
        UnresolvedCall();
    }

    public bool Initialize(bool isForce = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B21:
        _ = CP.SingletonMonoBehaviour<object>.ExistsInstance;
        if (w0 == 0) goto B22;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        goto B10;

    B22:
        if (w8 == 0) goto B8;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B9;

    B6:
        if (x8 != 0) goto B15;
        goto B23;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B6;

    B9:

    B10:
        UnresolvedCall();
        if (x8 != 0) goto B15;

    B23:
        if (w8 == 0) goto B17;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B18;

    B13:
        if (x0 == 0) goto B19;

    B14:
        UnityEngine.GameObject.SetActive(/* … */);
        ColorFader.FindFadeTarget(/* … */);
        if (w8 == 0) goto B24;

    B15:

    B24:
        return Result();

    B17:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B13;

    B18:
        _ = UnityEngine.Component.gameObject;
        UnresolvedCall();
        if (x0 != 0) goto B14;

    B19:
        UnresolvedCall();
    }

    private void OnEnable()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B3;
        if (x1 == 0) goto B3;
        // cmp w8, #2
        if (ArmCondition.GE) goto B4;

    B3:
        return;

    B4:
        TailCall(Sekai.ColorFader.PlayColorTable);
    }

    public void Play(Color targetColor, float delay, float duration, Action onFinish)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B5;

    B2:
        if (x0 != 0) goto B23;
        goto B22;

    B4:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B2;

    B5:
        CP.SystemUtility.StopCoroutine(/* … */);
        CP.SystemUtility.SafeCallback(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B22;

    B23:
        UnityEngine.GameObject.SetActive(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();

    B25:
        // fcmp s3, s0
        // fcmp s1, s2
        if (ArmCondition.PL) goto B29;
        if ((w8 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();

    B28:
        // fcmp s1, s0
        // fcmp s1, s0
        if (ArmCondition.PL) goto B29;
        if (x20 == 0) goto B22;
        if (x9 == 0) goto B15;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B20;
        if (ArmCondition.NE) goto B13;

    B15:
        UnresolvedCall();
        goto B21;

    B29:
        if ((w8 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();

    B30:
        UnresolvedCall();
        CallConstructor<ColorFader.<PlaySimpleFade>d__62>(/* … */);
        if (x21 == 0) goto B22;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B22;
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

    B20:

    B21:
        CallIndirect(x8);
        TailCall(CP.SystemUtility.SafeCallback);

    B22:
        UnresolvedCall();
    }

    public void PlayAlpha(float targetAlpha, float delay, float duration, Action onFinish)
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
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;
        CP.SystemUtility.StopCoroutine(/* … */);
        CP.SystemUtility.SafeCallback(/* … */);
        UnresolvedCall();

    B8:
        if (x0 == 0) goto B34;
        UnityEngine.GameObject.SetActive(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B37;
        UnresolvedCall();

    B37:
        // fcmp s3, s0
        // fcmp s1, s2
        if (ArmCondition.PL) goto B41;
        if ((w8 & (1UL << 0)) != 0) goto B40;
        UnresolvedCall();

    B40:
        // fcmp s1, s0
        // fcmp s1, s0
        if (ArmCondition.PL) goto B41;
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        if (x21 == 0) goto B34;
        if (x9 == 0) goto B20;

    B18:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B26;
        if (ArmCondition.NE) goto B18;

    B20:
        UnresolvedCall();
        CallIndirect(x8);
        if (x20 != 0) goto B42;
        goto B34;

    B41:
        if ((w8 & (1UL << 0)) != 0) goto B45;
        UnresolvedCall();

    B45:
        UnresolvedCall();
        CallConstructor<ColorFader.<PlaySimpleAlphaFade>d__63>(/* … */);
        if (x21 == 0) goto B34;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B34;
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

    B26:
        CallIndirect(x8);
        if (x20 == 0) goto B34;

    B42:
        if (x9 == 0) goto B43;

    B29:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B32;
        if (ArmCondition.NE) goto B29;

    B43:
        UnresolvedCall();
        goto B44;

    B32:

    B44:
        CallIndirect(x8);
        TailCall(CP.SystemUtility.SafeCallback);

    B34:
        UnresolvedCall();
    }

    private IEnumerator PlayChainFade(Color[] targetColors, float delay, float oneFadeDuration, Action onFinish)
    {
        // Generated implementations: 6, 1504 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<ColorFader.<PlayChainFade>d__64>(/* … */);
        if (x22 == 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B5:
        UnresolvedCall();
    }

    public void PlayColorTable(Action onFinish)
    {
        TailCall(Sekai.ColorFader.PlayColorTable);
    }

    public void PlayColorTable(Color[] targetColors, float delay, float oneFadeDuration, ColorFader.Style style, Action onFinish)
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B2;
        CP.SystemUtility.StopCoroutine(/* … */);
        CP.SystemUtility.SafeCallback(/* … */);
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x21 == 0) goto B8;
        if (x8 == 0) goto B9;
        ColorFader.PlayChainFade(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

    B8:
        UnresolvedCall();

    B9:
        UnresolvedCall();
    }

    private IEnumerator PlaySimpleAlphaFade(float targetAlpha, float delay, float duration, Action onFinish)
    {
        // Generated implementations: 6, 1240 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<ColorFader.<PlaySimpleAlphaFade>d__63>(/* … */);
        if (x21 == 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B5:
        UnresolvedCall();
    }

    private IEnumerator PlaySimpleFade(Color targetColor, float delay, float duration, Action onFinish)
    {
        // Generated implementations: 6, 1188 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<ColorFader.<PlaySimpleFade>d__62>(/* … */);
        if (x21 == 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B5:
        UnresolvedCall();
    }

    public void Rebuild(bool isForce = false)
    {
        UnresolvedCall();
        TailCall(Sekai.ColorFader.Initialize);
    }

    public void Set(Color targetColor)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.SystemUtility.StopCoroutine(/* … */);
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x19 == 0) goto B11;
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        goto B10;

    B9:

    B10:
        TailJumpIndirect(x2);

    B11:
        UnresolvedCall();
    }

    public void Stop()
    {
        CP.SystemUtility.StopCoroutine(/* … */);
        return;
    }

    public Color get_CurrentColor()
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

    public ColorFader.State get_CurrentState()
    {
        return Result();
    }

    public Color get_DefaultColor()
    {
        return Result();
    }

    public Color[] get_DefaultColorTable()
    {
        return Result();
    }

    public float get_DefaultDuration()
    {
        return Result();
    }

    public Color get_FadeTargetColor()
    {
        return Result();
    }

    public bool get_IncludeChildren()
    {
        return Result();
    }

    public bool get_IsAlphaZeroDeactive()
    {
        return Result();
    }

    public bool get_IsFoundFadeTarget()
    {
        // cmp x8, #0
        return Result();
    }

    public bool get_IsPlayFading()
    {
        // cmp x8, #0
        return Result();
    }

    public void set_CurrentColor(Color value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B10;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        goto B9;

    B8:

    B9:
        TailJumpIndirect(x2);

    B10:
        UnresolvedCall();
    }

    public void set_DefaultColor(Color value)
    {
        return;
    }

    public void set_DefaultColorTable(Color[] value)
    {
        TailCall(Unresolved);
    }

    public void set_DefaultDuration(float value)
    {
        return;
    }

    public void set_IncludeChildren(bool value)
    {
        return;
    }

    public void set_IsAlphaZeroDeactive(bool value)
    {
        return;
    }

}
