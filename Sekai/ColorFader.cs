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
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    private void Awake()
    {
        ColorFader.Initialize(/* … */);
        if (w0 == 0) goto B5;
        if (w8 == 0) goto B4;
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
        if (ArmCondition.LS) goto B13;
        goto B19;

    B12:
        CallIndirect(x8);
        // fcmp s3, #0.0
        if (ArmCondition.HI) goto B19;

    B13:
        if (w8 == 0) goto B19;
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
        goto B12;

    B10:
        return Result();

    B11:

    B12:
        // cmp w21, #0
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
        if (x0 == 0) goto B49;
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
        goto B27;

    B8:
        if (x0 == 0) goto B49;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B12;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B13;
        goto B14;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B14;

    B13:
        goto B26;

    B14:
        if (x0 == 0) goto B49;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B18;
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B20;
        goto B19;

    B18:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B20;

    B19:
        goto B27;

    B20:
        if (x0 == 0) goto B49;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B24;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B25;
        goto B29;

    B24:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B29;

    B25:

    B26:
        // cmp w8, #0

    B27:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);

    B28:
        return Result();

    B29:
        if (w8 == 0) goto B46;
        if (x0 == 0) goto B49;
        UnityEngine.GameObject.GetComponentInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        if (x0 == 0) goto B49;
        UnityEngine.GameObject.GetComponentInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B37;
        UnresolvedCall();

    B37:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B13;
        if (x0 == 0) goto B49;
        UnityEngine.GameObject.GetComponentInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B41;
        UnresolvedCall();

    B41:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B19;
        if (x0 == 0) goto B49;
        UnityEngine.GameObject.GetComponentInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B47;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B25;
        goto B28;

    B46:
        return Result();

    B47:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B25;
        goto B28;

    B49:
        UnresolvedCall();
    }

    public bool Initialize(bool isForce = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.ExistsInstance;
        if (w0 == 0) goto B4;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        goto B10;

    B4:
        if (w8 == 0) goto B8;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B9;

    B6:
        if (x8 != 0) goto B15;
        goto B11;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B6;

    B9:

    B10:
        UnresolvedCall();
        if (x8 != 0) goto B15;

    B11:
        if (w8 == 0) goto B17;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B18;

    B13:
        if (x0 == 0) goto B19;

    B14:
        UnityEngine.GameObject.SetActive(/* … */);
        ColorFader.FindFadeTarget(/* … */);
        if (w8 == 0) goto B16;

    B15:

    B16:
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
        if (w8 == 0) goto B3;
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
        if (x0 != 0) goto B6;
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

    B6:
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        // fcmp s13, #0.0
        // fcmp s3, s1
        // fcmp s3, s2
        if (ArmCondition.PL) goto B16;
        // fcmp s12, #0.0
        // fcmp s2, s1
        // fcmp s0, s1
        if (ArmCondition.PL) goto B16;
        if (x20 == 0) goto B22;
        if (x9 == 0) goto B15;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B20;
        if (ArmCondition.NE) goto B13;

    B15:
        UnresolvedCall();
        goto B21;

    B16:
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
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
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        // fcmp s10, #0.0
        // fcmp s3, s1
        // fcmp s3, s2
        if (ArmCondition.PL) goto B22;
        // fcmp s9, #0.0
        // fcmp s2, s1
        // fcmp s0, s1
        if (ArmCondition.PL) goto B22;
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
        if (x20 != 0) goto B27;
        goto B34;

    B22:
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();

    B24:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B34;
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

    B26:
        CallIndirect(x8);
        if (x20 == 0) goto B34;

    B27:
        if (x9 == 0) goto B31;

    B29:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B32;
        if (ArmCondition.NE) goto B29;

    B31:
        UnresolvedCall();
        goto B33;

    B32:

    B33:
        CallIndirect(x8);
        TailCall(CP.SystemUtility.SafeCallback);

    B34:
        UnresolvedCall();
    }

    private IEnumerator PlayChainFade(Color[] targetColors, float delay, float oneFadeDuration, Action onFinish)
    {
        // Generated implementations: 6, 1500 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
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
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

    B8:
        UnresolvedCall();

    B9:
        UnresolvedCall();
    }

    private IEnumerator PlaySimpleAlphaFade(float targetAlpha, float delay, float duration, Action onFinish)
    {
        // Generated implementations: 6, 1508 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private IEnumerator PlaySimpleFade(Color targetColor, float delay, float duration, Action onFinish)
    {
        // Generated implementations: 6, 1184 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        return Result();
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
