// Sekai.EffectPool
namespace Sekai;

class EffectPool
{
    public EffectPool()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Setup(GameObject prefab, int poolCount)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        // cmp w19, #1
        if (ArmCondition.LT) goto B13;

    B4:
        _ = UnityEngine.Component.transform;
        CP.GameObjectUtility.Instantiate(/* … */);
        if (x0 == 0) goto B20;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        if (x27 == 0) goto B20;
        if (x0 == 0) goto B8;
        UnresolvedCall();
        if (x0 == 0) goto B22;

    B8:
        // cmp w24, w8
        if (ArmCondition.HS) goto B21;
        UnresolvedCall();
        if (x8 == 0) goto B20;
        // cmp w24, w9
        if (ArmCondition.HS) goto B21;
        if (x0 == 0) goto B20;
        _ = UnityEngine.Component.transform;
        // cmp w19, w24
        if (ArmCondition.NE) goto B4;

    B13:
        if (x8 == 0) goto B20;
        if (w9 == 0) goto B21;
        if (x0 == 0) goto B20;
        ParticleSystemController.Play(/* … */);
        if (x8 == 0) goto B20;
        if (w9 == 0) goto B21;
        if (x0 == 0) goto B20;
        TailCall(Sekai.ParticleSystemController.Stop);

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
        UnresolvedCall();
    }

    public ParticleSystemController Spawn()
    {
        if (x8 == 0) goto B3;
        // cmp w9, w10
        if (ArmCondition.HS) goto B4;
        // cmp w11, w10
        return Result();

    B3:
        UnresolvedCall();

    B4:
        UnresolvedCall();
    }

}
