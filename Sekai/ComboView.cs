// Sekai.ComboView
namespace Sekai;

class ComboView
{
    public ComboView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Clear()
    {
        _ = UnityEngine.Component.transform;
        if (w8 != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B13;
        UnityEngine.Transform.set_localScale(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x20 == 0) goto B13;
        UnityEngine.Transform.set_localScale(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x20 == 0) goto B13;
        UnityEngine.Transform.set_localScale(/* … */);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x20 == 0) goto B13;
        UnityEngine.Transform.set_localScale(/* … */);
        return;

    B13:
        UnresolvedCall();
    }

    public void Excute(LiveScore score)
    {
        _ = Core.Live.LiveScore.IsAllPerfect;
        TailCall(Sekai.ComboView.Excute);
    }

    public void Excute(int combo, bool isApScore)
    {
        // cmp w8, w1
        if (ArmCondition.NE) goto B2;

    B1:
        return;

    B2:
        _ = UnityEngine.Component.transform;
        // cmp w28, #0
        if (ArmCondition.LE) goto B7;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x22 != 0) goto B10;
        goto B103;

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x22 == 0) goto B103;

    B10:
        UnityEngine.Transform.set_localScale(/* … */);
        // cmp w8, #0
        if (w8 == 0) goto B12;

    B12:
        if (x0 == 0) goto B103;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B103;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B103;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B103;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B103;
        UnityEngine.SpriteRenderer.set_sprite(/* … */);
        // cmp w28, #1
        if (ArmCondition.LT) goto B19;
        UnresolvedCall();
        // fcmp s0, s1
        goto B20;

    B19:

    B20:
        goto B23;

    B21:
        UnityEngine.SpriteRenderer.set_sprite(/* … */);

    B22:

    B23:
        if ((w8 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();

    B25:
        if (x8 != 0) goto B28;
        if (x0 == 0) goto B103;
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B103;

    B28:
        // cmp w26, w8
        if (ArmCondition.GE) goto B1;
        // cmp w27, w26
        if (ArmCondition.LE) goto B34;
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:
        if (w9 != 0) goto B38;
        goto B37;

    B34:
        if (w8 != 0) goto B36;
        UnresolvedCall();

    B36:
        if (w9 != 0) goto B38;

    B37:
        UnresolvedCall();

    B38:
        if ((w8 & (1UL << 0)) == 0) goto B41;
        if (x8 != 0) goto B44;
        goto B42;

    B41:
        UnresolvedCall();
        if (x8 != 0) goto B44;

    B42:
        if (x0 == 0) goto B103;
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B103;

    B44:
        // cmp w26, w9
        if (ArmCondition.HS) goto B104;
        if (x0 == 0) goto B103;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B103;
        UnityEngine.Transform.set_localScale(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B49;
        UnresolvedCall();

    B49:
        if (x8 != 0) goto B52;
        if (x0 == 0) goto B103;
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B103;

    B52:
        // cmp w26, w9
        if (ArmCondition.HS) goto B104;
        if (x0 == 0) goto B103;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B103;
        UnityEngine.Transform.set_localPosition(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B57;
        UnresolvedCall();

    B57:
        if (x8 != 0) goto B60;
        if (x0 == 0) goto B103;
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B103;

    B60:
        // cmp w26, w9
        if (ArmCondition.HS) goto B104;
        if (x11 == 0) goto B103;
        // cmp w28, w9
        if (ArmCondition.HS) goto B104;
        if (x0 == 0) goto B103;
        UnityEngine.SpriteRenderer.set_sprite(/* … */);
        if (x8 == 0) goto B103;
        // cmp w26, w9
        if (ArmCondition.GE) goto B90;
        if ((w9 & (1UL << 0)) != 0) goto B70;
        UnresolvedCall();
        if (x8 != 0) goto B70;
        if (x0 == 0) goto B103;
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B103;

    B70:
        // cmp w26, w9
        if (ArmCondition.HS) goto B104;
        if (x0 == 0) goto B103;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B103;
        UnityEngine.Transform.set_localScale(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B75;
        UnresolvedCall();

    B75:
        if (x8 != 0) goto B78;
        if (x0 == 0) goto B103;
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B103;

    B78:
        // cmp w26, w9
        if (ArmCondition.HS) goto B104;
        if (x0 == 0) goto B103;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B103;
        UnityEngine.Transform.set_localPosition(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B83;
        UnresolvedCall();

    B83:
        if (x8 != 0) goto B86;
        if (x0 == 0) goto B103;
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B103;

    B86:
        // cmp w26, w9
        if (ArmCondition.HS) goto B104;
        // cmp w28, w9
        if (ArmCondition.HS) goto B104;
        if (x0 == 0) goto B103;
        UnityEngine.SpriteRenderer.set_sprite(/* … */);

    B90:
        if (x8 == 0) goto B103;
        // cmp w26, w9
        if (ArmCondition.GE) goto B22;
        if (x0 == 0) goto B103;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B103;
        UnityEngine.Transform.set_localScale(/* … */);
        if (x8 == 0) goto B103;
        // cmp w26, w9
        if (ArmCondition.HS) goto B104;
        if (x0 == 0) goto B103;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B103;
        UnityEngine.Transform.set_localPosition(/* … */);
        if (x8 == 0) goto B103;
        // cmp w26, w9
        if (ArmCondition.HS) goto B104;
        if (x9 == 0) goto B103;
        // cmp w28, w10
        if (ArmCondition.HS) goto B104;
        if (x0 != 0) goto B21;

    B103:
        UnresolvedCall();

    B104:
        UnresolvedCall();
    }

    public void Setup(bool useAllPerfectEffect)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B6;
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B6;
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.ComboView.Clear);

    B6:
        UnresolvedCall();
    }

    private void Update()
    {
        // fcmp s0, s3
        // fcmp s0, #0.0
        if (w8 != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B27;
        UnityEngine.Transform.set_localScale(/* … */);
        // fcmp s1, s3
        // fcmp s1, #0.0
        // fcmp s0, s2
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x20 == 0) goto B27;
        UnityEngine.Transform.set_localScale(/* … */);
        // fcmp s0, s2
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x23 != 0) goto B11;
        if (x0 == 0) goto B27;
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x23 == 0) goto B27;

    B11:
        // cmp w8, #1
        if (ArmCondition.LT) goto B15;

    B13:
        if (x0 == 0) goto B27;
        UnityEngine.SpriteRenderer.set_color(/* … */);
        // cmp w20, w8
        if (ArmCondition.LT) goto B13;

    B15:
        if (w8 == 0) goto B26;
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        if (x20 == 0) goto B27;
        UnityEngine.Transform.set_localScale(/* … */);
        _ = UnityEngine.Time.time;
        if (x20 == 0) goto B27;
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B24;

    B22:
        if (x0 == 0) goto B27;
        UnityEngine.SpriteRenderer.set_color(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B22;

    B24:
        if (x0 == 0) goto B27;
        UnityEngine.SpriteRenderer.set_color(/* … */);

    B26:
        _ = UnityEngine.Time.deltaTime;
        return;

    B27:
        UnresolvedCall();
    }

    public SpriteRenderer[] get_EffectNumberSpriteRenderers()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        return Result();

    B4:
        if (x0 == 0) goto B6;
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        return Result();

    B6:
        UnresolvedCall();
    }

    public SpriteRenderer[] get_NumberSpriteRenderers()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        return Result();

    B4:
        if (x0 == 0) goto B6;
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        return Result();

    B6:
        UnresolvedCall();
    }

}
