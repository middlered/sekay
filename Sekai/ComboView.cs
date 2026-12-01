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
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        if (x0 == 0) goto B13;
        UnityEngine.Transform.set_localScale(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B13;
        UnityEngine.Transform.set_localScale(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x20 == 0) goto B13;
        UnityEngine.Transform.set_localScale(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B11;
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
        if (ArmCondition.NE) goto B105;

    B1:
        return;

    B105:
        _ = UnityEngine.Component.transform;
        // cmp w20, #0
        if (ArmCondition.LE) goto B109;
        if ((w8 & (1UL << 0)) != 0) goto B108;
        UnresolvedCall();

    B108:
        if (x0 != 0) goto B112;
        goto B103;

    B109:
        if ((w8 & (1UL << 0)) != 0) goto B111;
        UnresolvedCall();

    B111:
        if (x0 == 0) goto B103;

    B112:
        UnityEngine.Transform.set_localScale(/* … */);
        if (ArmCondition.EQ) goto B114;

    B114:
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
        // cmp w20, #1
        if (ArmCondition.LT) goto B19;
        UnresolvedCall();
        goto B117;

    B19:

    B117:
        goto B23;

    B21:
        UnityEngine.SpriteRenderer.set_sprite(/* … */);

    B118:

    B23:
        if ((w8 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();

    B25:
        if (x8 != 0) goto B121;
        if (x0 == 0) goto B103;
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B103;

    B121:
        // cmp w28, w8
        if (ArmCondition.GE) goto B1;
        // cmp w26, w28
        if (ArmCondition.LE) goto B127;
        if ((w8 & (1UL << 0)) != 0) goto B125;
        UnresolvedCall();

    B125:
        if ((w9 & (1UL << 0)) == 0) goto B31;
        goto B38;

    B127:
        if ((w8 & (1UL << 0)) != 0) goto B129;
        UnresolvedCall();

    B129:
        if ((w9 & (1UL << 0)) != 0) goto B38;

    B31:
        UnresolvedCall();

    B38:
        if ((w8 & (1UL << 0)) == 0) goto B130;
        if (x8 != 0) goto B132;
        goto B42;

    B130:
        UnresolvedCall();
        if (x8 != 0) goto B132;

    B42:
        if (x0 == 0) goto B103;
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B103;

    B132:
        // cmp w28, w9
        if (ArmCondition.HS) goto B104;
        if (x0 == 0) goto B103;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B103;
        UnityEngine.Transform.set_localScale(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B49;
        UnresolvedCall();

    B49:
        if (x8 != 0) goto B135;
        if (x0 == 0) goto B103;
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B103;

    B135:
        // cmp w28, w9
        if (ArmCondition.HS) goto B104;
        if (x0 == 0) goto B103;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B103;
        UnityEngine.Transform.set_localPosition(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B57;
        UnresolvedCall();

    B57:
        if (x8 != 0) goto B138;
        if (x0 == 0) goto B103;
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B103;

    B138:
        // cmp w28, w9
        if (ArmCondition.HS) goto B104;
        if (x23 == 0) goto B103;
        // cmp w20, w9
        if (ArmCondition.HS) goto B104;
        if (x0 == 0) goto B103;
        UnityEngine.SpriteRenderer.set_sprite(/* … */);
        if (x8 == 0) goto B103;
        // cmp w28, w9
        if (ArmCondition.GE) goto B90;
        if ((w9 & (1UL << 0)) != 0) goto B144;
        UnresolvedCall();
        if (x8 != 0) goto B144;
        if (x0 == 0) goto B103;
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B103;

    B144:
        // cmp w28, w9
        if (ArmCondition.HS) goto B104;
        if (x0 == 0) goto B103;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B103;
        UnityEngine.Transform.set_localScale(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B145;
        UnresolvedCall();

    B145:
        if (x8 != 0) goto B146;
        if (x0 == 0) goto B103;
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B103;

    B146:
        // cmp w28, w9
        if (ArmCondition.HS) goto B104;
        if (x0 == 0) goto B103;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B103;
        UnityEngine.Transform.set_localPosition(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B147;
        UnresolvedCall();

    B147:
        if (x8 != 0) goto B148;
        if (x0 == 0) goto B103;
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B103;

    B148:
        // cmp w28, w9
        if (ArmCondition.HS) goto B104;
        // cmp w20, w9
        if (ArmCondition.HS) goto B104;
        if (x0 == 0) goto B103;
        UnityEngine.SpriteRenderer.set_sprite(/* … */);

    B90:
        if (x8 == 0) goto B103;
        // cmp w28, w9
        if (ArmCondition.GE) goto B118;
        if (x0 == 0) goto B103;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B103;
        UnityEngine.Transform.set_localScale(/* … */);
        if (x8 == 0) goto B103;
        // cmp w28, w9
        if (ArmCondition.HS) goto B104;
        if (x0 == 0) goto B103;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B103;
        UnityEngine.Transform.set_localPosition(/* … */);
        if (x8 == 0) goto B103;
        // cmp w28, w9
        if (ArmCondition.HS) goto B104;
        if (x9 == 0) goto B103;
        // cmp w20, w10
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
        // fcmp s0, s1
        // fcmp s0, #0.0
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B27;
        UnityEngine.Transform.set_localScale(/* … */);
        // fcmp s1, s3
        // fcmp s1, #0.0
        // fcmp s0, s2
        if ((w8 & (1UL << 0)) != 0) goto B5;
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
        if (ArmCondition.LT) goto B30;

    B13:
        if (x0 == 0) goto B27;
        UnityEngine.SpriteRenderer.set_color(/* … */);
        // cmp w20, w8
        if (ArmCondition.LT) goto B13;

    B30:
        // cmp w8, #1
        if (ArmCondition.NE) goto B26;
        if ((w8 & (1UL << 0)) != 0) goto B18;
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
