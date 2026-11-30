// Sekai.Mysekai.MysekaiAreaJunkView
namespace Sekai.Mysekai;

class MysekaiAreaJunkView
{
    public MysekaiAreaJunkView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void BoostOrEnhanceStaminaDamageEffect()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B5;
        _ = UnityEngine.Transform.position;
        if (x19 == 0) goto B5;
        TailCall(Sekai.Mysekai.EffectManager.Emit);

    B5:
        UnresolvedCall();
    }

    public override UniTask ChangeAfterObject()
    {
        // Async MoveNext: 1028 bytes, 64 blocks, 29 conditional branches.
        // Async call: UnityEngine.GameObject.SetActive x1
        // Async call: UnityEngine.ParticleSystem.Stop x1
        // Generated implementations: 2, 1040 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public override void ForceChangeAfterObject()
    {
        CallIndirect(x9);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);
    }

    public void OnCollisionEnter()
    {
        return;
    }

    public void OnCollisionExit()
    {
        return;
    }

    public override UniTask OnPlayerActionStart(float animationSpeed)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        SoundManager.PlaySEOneShot(/* … */);
        if (w8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
        return Result();

    B6:
        UnresolvedCall();
    }

    public void PlayDamageEffect()
    {
        return;
    }

    public void PlaySE()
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
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        TailCall(Sekai.SoundManager.PlaySEOneShot);

    B8:
        UnresolvedCall();
    }

    public UniTask PostStartAction()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        return Result();

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        return Result();
    }

    public override void Setup(MysekaiUniqueID uid, bool isRareFixture, Action<ICollisionObject> onPlayerCollisionEnterFunction, Action<ICollisionObject> onPlayerCollisionExitFunction)
    {
        Mysekai.HarvestBaseView.Setup(/* … */);
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.ParticleSystem.Play);

    B2:
        UnresolvedCall();
    }

    public GameObject get_JunkPrefab()
    {
        return Result();
    }

    public ParticleSystem get_JunkStayEffect()
    {
        return Result();
    }

    public void set_JunkPrefab(GameObject value)
    {
        TailCall(Unresolved);
    }

    public void set_JunkStayEffect(ParticleSystem value)
    {
        TailCall(Unresolved);
    }

}
