// Sekai.Mysekai.MysekaiConvertFurnitureSlotAnimation
namespace Sekai.Mysekai;

class MysekaiConvertFurnitureSlotAnimation
{
    public MysekaiConvertFurnitureSlotAnimation()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Pause()
    {
        if (x0 == 0) goto B3;
        UnityEngine.Animator.GetCurrentAnimatorStateInfo(/* … */);
        _ = UnityEngine.AnimatorStateInfo.normalizedTime;
        if (x0 == 0) goto B3;
        UnityEngine.Behaviour.set_enabled(/* … */);
        return;

    B3:
        UnresolvedCall();
    }

    public void Play()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Animator.Play);

    B5:
        UnresolvedCall();
    }

    public void Setup()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        return;
    }

}
