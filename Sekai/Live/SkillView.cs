// Sekai.Live.SkillView
namespace Sekai.Live;

class SkillView
{
    public SkillView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void AddSkill(ActiveSkill activeSkill)
    {
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        if (x0 == 0) goto B11;
        CallIndirect(x9);
        // cmp w0, #2
        if (ArmCondition.GT) goto B17;
        if (w0 == 0) goto B8;
        // cmp w0, #1
        if (ArmCondition.EQ) goto B5;
        // cmp w0, #2
        if (ArmCondition.NE) goto B7;
        if (x0 != 0) goto B21;
        goto B11;

    B17:
        // cmp w8, #1
        if (ArmCondition.HI) goto B7;

    B5:
        if (x0 == 0) goto B11;

    B21:
        UnresolvedCall();

    B7:
        return;

    B8:
        if (x0 != 0) goto B21;

    B11:
        UnresolvedCall();
    }

    public void Clear()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B18;
        UnresolvedCall();
        if (w0 == 0) goto B6;
        // cmp w2, #1
        if (ArmCondition.LT) goto B7;
        System.Array.Clear(/* … */);
        goto B7;

    B6:

    B7:
        if (x21 == 0) goto B18;
        UnresolvedCall();
        if (w0 == 0) goto B11;
        // cmp w2, #1
        if (ArmCondition.LT) goto B12;
        System.Array.Clear(/* … */);
        goto B12;

    B11:

    B12:
        if (x19 == 0) goto B18;
        UnresolvedCall();
        if (w0 == 0) goto B16;
        // cmp w2, #1
        if (ArmCondition.LT) goto B17;
        TailCall(System.Array.Clear);

    B16:

    B17:
        return;

    B18:
        UnresolvedCall();
    }

    public void Load()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Live.SkillView.LoadSkillParticle(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.ParticleSystem.Stop);

    B4:
        UnresolvedCall();
    }

    private ParticleSystem LoadSkillParticle(string name)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        if (w8 == 0) goto B7;

    B3:
        AssetBundleUtility.LoadGameObject(/* … */);
        _ = UnityEngine.Component.transform;
        CP.GameObjectUtility.Instantiate(/* … */);
        if (x0 == 0) goto B8;
        UnityEngine.GameObject.GetComponentInChildren<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B7:
        UnresolvedCall();
        goto B3;

    B8:
        UnresolvedCall();
    }

    public void OnUpdate(float time)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B41;
        goto B5;

    B4:
        if (x0 == 0) goto B41;

    B5:
        // cmp w20, w8
        if (ArmCondition.GE) goto B9;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        // fcmp s0, s8
        if (ArmCondition.HI) goto B4;
        if (x0 == 0) goto B41;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveAt(/* … */);
        goto B4;

    B9:
        if (x0 == 0) goto B41;
        goto B12;

    B11:
        if (x0 == 0) goto B41;

    B12:
        // cmp w20, w8
        if (ArmCondition.GE) goto B16;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        // fcmp s0, s8
        if (ArmCondition.HI) goto B11;
        if (x0 == 0) goto B41;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveAt(/* … */);
        goto B11;

    B16:
        if (x0 == 0) goto B41;
        goto B20;

    B19:
        if (x0 == 0) goto B41;

    B20:
        // cmp w20, w8
        if (ArmCondition.GE) goto B24;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        // fcmp s0, s8
        if (ArmCondition.HI) goto B19;
        if (x0 == 0) goto B41;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveAt(/* … */);
        goto B19;

    B24:
        if (x8 == 0) goto B41;
        if (x0 == 0) goto B41;
        // cmp w8, #0
        UnityEngine.Renderer.set_enabled(/* … */);
        if (x8 == 0) goto B41;
        if (x0 == 0) goto B41;
        // cmp w8, #0
        UnityEngine.Renderer.set_enabled(/* … */);
        if (x0 == 0) goto B41;
        _ = UnityEngine.ParticleSystem.isPlaying;
        if ((w0 & (1UL << 0)) != 0) goto B34;
        if (x8 == 0) goto B41;
        // cmp w8, #1
        if (ArmCondition.LT) goto B34;
        if (x0 == 0) goto B41;
        UnityEngine.ParticleSystem.Play(/* … */);

    B34:
        if (x0 == 0) goto B41;
        _ = UnityEngine.ParticleSystem.isPlaying;
        if (w0 == 0) goto B40;
        if (x8 == 0) goto B41;
        if (w8 != 0) goto B40;
        if (x0 == 0) goto B41;
        UnityEngine.ParticleSystem.Stop(/* … */);

    B40:
        return;

    B41:
        UnresolvedCall();
    }

    public void Setup()
    {
        if (x0 == 0) goto B3;
        UnityEngine.Renderer.set_enabled(/* … */);
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.Renderer.set_enabled);

    B3:
        UnresolvedCall();
    }

    public void Unload()
    {
        if ((w8 & (1UL << 0)) == 0) goto B10;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w9 == 0) goto B11;

    B8:
        if (x0 == 0) goto B6;

    B9:
        TailCall(Sekai.AssetManager.Dispose);

    B10:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w9 != 0) goto B8;

    B11:
        UnresolvedCall();
        if (x20 != 0) goto B9;

    B6:
        UnresolvedCall();
    }

    public void UpdateSkill(SkillData skillData, float time)
    {
        if (x1 == 0) goto B5;
        if (x8 == 0) goto B5;

    B3:
        // cmp x21, x9
        if (ArmCondition.GE) goto B6;
        CallConstructor<Core.Live.ActiveSkill>(/* … */);
        Live.SkillView.AddSkill(/* … */);
        if (x8 != 0) goto B3;

    B5:
        UnresolvedCall();

    B6:
        return;
    }

}
