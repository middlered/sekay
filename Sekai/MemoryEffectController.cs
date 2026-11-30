// Sekai.MemoryEffectController
namespace Sekai;

class MemoryEffectController
{
    public MemoryEffectController()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Hide()
    {
        if (x20 == 0) goto B7;
        // cmp w8, #1
        if (ArmCondition.LT) goto B5;

    B3:
        if (x0 == 0) goto B7;
        UnityEngine.ParticleSystem.Stop(/* … */);
        // cmp x21, x8
        if (ArmCondition.LT) goto B3;

    B5:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B7;
        TailCall(UnityEngine.GameObject.SetActive);

    B7:
        UnresolvedCall();
    }

    private void Play()
    {
        if (x19 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.LT) goto B5;

    B3:
        if (x0 == 0) goto B6;
        UnityEngine.ParticleSystem.Play(/* … */);
        // cmp w20, w8
        if (ArmCondition.LT) goto B3;

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    public void Show()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B7;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x19 == 0) goto B7;
        // cmp w8, #1
        if (ArmCondition.LT) goto B6;

    B4:
        if (x0 == 0) goto B7;
        UnityEngine.ParticleSystem.Play(/* … */);
        // cmp x20, x8
        if (ArmCondition.LT) goto B4;

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    private void Stop()
    {
        if (x19 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.LT) goto B5;

    B3:
        if (x0 == 0) goto B6;
        UnityEngine.ParticleSystem.Stop(/* … */);
        // cmp w20, w8
        if (ArmCondition.LT) goto B3;

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    public void UpdateEffect()
    {
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B4;
        // cmp w8, #1
        if (ArmCondition.NE) goto B3;
        TailCall(Sekai.MemoryEffectController.Show);

    B3:
        TailCall(Sekai.MemoryEffectController.Hide);

    B4:
        UnresolvedCall();
    }

    public void UpdateEffect(AreaTimeType areaTimeType)
    {
        // cmp w1, #1
        if (ArmCondition.NE) goto B2;
        TailCall(Sekai.MemoryEffectController.Show);

    B2:
        TailCall(Sekai.MemoryEffectController.Hide);
    }

}
