// Sekai.Core.ShaderProperty
namespace Sekai.Core;

class ShaderProperty
{
    public ShaderProperty()
    {
        // Generated implementations: 1, 4 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 == 0) goto B5;
        if (x20 != 0) goto B9;
        goto B6;

    B5:
        UnresolvedCall();
        if (x20 != 0) goto B9;

    B6:
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        UnresolvedCall();

    B9:
        UnresolvedCall();
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        // Generated implementations: 1, 52 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B13;
        UnresolvedCall();
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        Core.ShaderProperty.OnUpdate(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B13;
        UnityEngine.GameObject.TryGetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B6;
        if (w8 == 0) goto B7;

    B6:
        return;

    B7:
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B11;
        // cmp x9, x1
        if (ArmCondition.NE) goto B10;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B12;

    B10:
        UnresolvedCall();

    B11:

    B12:
        UnresolvedCall();
        return;

    B13:
        UnresolvedCall();
    }

    public bool IsUpdate()
    {
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B12;
        _ = UnityEngine.Transform.up;
        System.Single.Equals(/* … */);
        if (w0 == 0) goto B10;
        System.Single.Equals(/* … */);
        if (w0 == 0) goto B10;
        System.Single.Equals(/* … */);
        if (w0 == 0) goto B10;
        System.Single.Equals(/* … */);
        if (w0 == 0) goto B10;
        System.Single.Equals(/* … */);
        if (w0 == 0) goto B10;
        // fcmp s8, s0
        if (ArmCondition.NE) goto B10;
        // fcmp s9, s0
        if (ArmCondition.NE) goto B10;
        // fcmp s10, s0
        if (ArmCondition.NE) goto B10;
        goto B11;

    B10:

    B11:
        return Result();

    B12:
        UnresolvedCall();
    }

    private void OnDisable()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = UnityEngine.Application.isPlaying;
        if (w0 == 0) goto B6;

    B3:
        TailCall(CP.Updatable.UpdatableManager.Unregister);

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = UnityEngine.Application.isPlaying;
        if (w0 != 0) goto B3;

    B6:
        return;
    }

    private void OnEnable()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        _ = UnityEngine.Application.isPlaying;
        if (w0 == 0) goto B7;

    B3:
        CP.Updatable.UpdatableManager.Register(/* … */);
        Core.ShaderProperty.IsUpdate(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B4:
        return;

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        _ = UnityEngine.Application.isPlaying;
        if (w0 != 0) goto B3;

    B7:
        Core.ShaderProperty.IsUpdate(/* … */);
        if (w0 == 0) goto B4;

    B8:
        TailCall(Sekai.Core.ShaderProperty.OnUpdate);
    }

    public void OnUpdate()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B15;
        _ = UnityEngine.Renderer.materials;
        if (x0 == 0) goto B15;
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x21 == 0) goto B15;
        UnityEngine.Material.SetColor(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B15;
        _ = UnityEngine.Transform.up;
        UnityEngine.Material.SetVector(/* … */);
        // cmp w23, w8
        if (ArmCondition.LT) goto B6;

    B11:
        if (x0 == 0) goto B15;
        // fcmp s8, s0
        // ccmp w8, #0, #4, le
        UnityEngine.Renderer.set_enabled(/* … */);
        if (x8 == 0) goto B14;
        TailJumpIndirect(x2);

    B14:
        return;

    B15:
        UnresolvedCall();
    }

    private void RegisterUpdatableManager()
    {
        TailCall(CP.Updatable.UpdatableManager.Register);
    }

    private void UnregisterUpdatableManager()
    {
        TailCall(CP.Updatable.UpdatableManager.Unregister);
    }

    public Color get_Color()
    {
        return Result();
    }

    public float get_Intensity()
    {
        return Result();
    }

    public UpdateType get_UpdateType()
    {
        return Result();
    }

    public void set_Color(Color value)
    {
        return;
    }

    public void set_Intensity(float value)
    {
        return;
    }

}
