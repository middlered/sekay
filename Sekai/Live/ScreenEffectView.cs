// Sekai.Live.ScreenEffectView
namespace Sekai.Live;

class ScreenEffectView
{
    public ScreenEffectView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private ParticleSystemController CreateEffect(string effectName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = UnityEngine.Screen.width;
        _ = UnityEngine.Screen.height;
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        AssetBundleUtility.LoadGameObject(/* … */);
        _ = UnityEngine.Component.transform;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x0 == 0) goto B12;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        if (x0 == 0) goto B12;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B12;
        UnityEngine.Transform.set_localScale(/* … */);
        return Result();

    B12:
        UnresolvedCall();
    }

    public void Excute(INote note)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B33;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w0, #2
        if (ArmCondition.NE) goto B10;
        goto B32;

    B9:
        CallIndirect(x8);
        // cmp w0, #2
        if (ArmCondition.EQ) goto B32;

    B10:
        if (x9 == 0) goto B14;

    B12:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B12;

    B14:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w0, #0xd
        if (ArmCondition.NE) goto B17;
        goto B32;

    B16:
        CallIndirect(x8);
        // cmp w0, #0xd
        if (ArmCondition.EQ) goto B32;

    B17:
        if (x9 == 0) goto B21;

    B19:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B23;
        if (ArmCondition.NE) goto B19;

    B21:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w0, #1
        if (ArmCondition.NE) goto B24;
        goto B29;

    B23:
        CallIndirect(x8);
        // cmp w0, #1
        if (ArmCondition.EQ) goto B29;

    B24:
        if (x9 == 0) goto B28;

    B26:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B31;
        if (ArmCondition.NE) goto B26;

    B28:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w0, #3
        if (ArmCondition.NE) goto B32;

    B29:
        if (x0 == 0) goto B33;
        TailCall(Sekai.ParticleSystemController.Play);

    B31:
        CallIndirect(x8);
        // cmp w0, #3
        if (ArmCondition.EQ) goto B29;

    B32:
        return;

    B33:
        UnresolvedCall();
    }

    public void Setup()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        Live.ScreenEffectView.CreateEffect(/* … */);
        UnresolvedCall();
        _ = UnityEngine.Screen.width;
        _ = UnityEngine.Screen.height;
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x0 == 0) goto B8;
        // fcmp s0, s1
        TailCall(UnityEngine.Transform.set_localScale);

    B8:
        UnresolvedCall();
    }

}
