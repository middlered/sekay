// Sekai.JudgmentDescriptionView
namespace Sekai;

class JudgmentDescriptionView
{
    public JudgmentDescriptionView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Excute(ValueTuple<NoteResult, NoteResultDescription> judgeInfo)
    {
        if ((w8 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();
        UnresolvedCall();

    B30:
        // cmp w8, #1
        // ccmp w9, #3, #2, eq
        if (ArmCondition.HI) goto B28;
        if (x0 == 0) goto B29;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B35;
        if (x0 == 0) goto B29;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x20 == 0) goto B29;
        UnityEngine.SpriteRenderer.set_sprite(/* … */);
        if (x0 == 0) goto B29;
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B33;
        UnresolvedCall();

    B33:
        if (x0 == 0) goto B29;
        UnityEngine.Transform.set_localScale(/* … */);

    B35:
        // cmp w23, #4
        if (ArmCondition.EQ) goto B40;
        // cmp w23, #2
        if (ArmCondition.EQ) goto B38;
        // cmp w23, #1
        if (ArmCondition.NE) goto B42;
        if (x0 == 0) goto B29;
        goto B23;

    B38:
        if (x0 == 0) goto B29;
        goto B23;

    B40:
        if (x0 == 0) goto B29;
        goto B23;

    B42:
        if (x0 == 0) goto B29;

    B23:
        UnityEngine.SpriteRenderer.set_sprite(/* … */);
        if (x0 == 0) goto B29;
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B45;
        UnresolvedCall();

    B45:
        if (x0 == 0) goto B29;
        UnityEngine.Transform.set_localScale(/* … */);

    B28:
        return;

    B29:
        UnresolvedCall();
    }

    private void Start()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B7;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B7;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B7;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        LiveSettingData.LoadFromStorage(/* … */);
        if (x0 == 0) goto B7;
        return;

    B7:
        UnresolvedCall();
    }

    private void Update()
    {
        // fcmp s0, s1
        if (ArmCondition.LE) goto B16;
        if (x0 == 0) goto B11;
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        if (x0 == 0) goto B11;
        TailCall(UnityEngine.Transform.set_localScale);

    B16:
        // fcmp s0, s8
        // fcmp s0, #0.0
        if (x0 == 0) goto B11;
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        if (x0 == 0) goto B11;
        UnityEngine.Transform.set_localScale(/* … */);
        _ = UnityEngine.Time.deltaTime;
        return;

    B11:
        UnresolvedCall();
    }

}
