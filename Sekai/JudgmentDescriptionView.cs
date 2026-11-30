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
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #0
        // ccmp w20, #3, #8, ne
        // ccmp w20, #6, #0, ge
        if (ArmCondition.GT) goto B28;
        if (x0 == 0) goto B29;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B12;
        if (x0 == 0) goto B29;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x20 == 0) goto B29;
        UnityEngine.SpriteRenderer.set_sprite(/* … */);
        if (x0 == 0) goto B29;
        _ = UnityEngine.Component.transform;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x20 == 0) goto B29;
        UnityEngine.Transform.set_localScale(/* … */);

    B12:
        // cmp w23, #4
        if (ArmCondition.EQ) goto B17;
        // cmp w23, #2
        if (ArmCondition.EQ) goto B19;
        // cmp w23, #1
        if (ArmCondition.NE) goto B21;
        if (x0 == 0) goto B29;
        goto B23;

    B17:
        if (x0 == 0) goto B29;
        goto B23;

    B19:
        if (x0 == 0) goto B29;
        goto B23;

    B21:
        if (x0 == 0) goto B29;

    B23:
        UnityEngine.SpriteRenderer.set_sprite(/* … */);
        if (x0 == 0) goto B29;
        _ = UnityEngine.Component.transform;
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        if (x19 == 0) goto B29;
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
        if (ArmCondition.LE) goto B6;
        if (x0 == 0) goto B11;
        _ = UnityEngine.Component.transform;
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x19 == 0) goto B11;
        TailCall(UnityEngine.Transform.set_localScale);

    B6:
        // fcmp s0, s8
        // fcmp s0, #0.0
        if (x0 == 0) goto B11;
        _ = UnityEngine.Component.transform;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x20 == 0) goto B11;
        UnityEngine.Transform.set_localScale(/* … */);
        _ = UnityEngine.Time.deltaTime;
        return;

    B11:
        UnresolvedCall();
    }

}
