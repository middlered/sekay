// Sekai.LoadingIndicatorAnimation
namespace Sekai;

class LoadingIndicatorAnimation
{
    public LoadingIndicatorAnimation()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void PlayAnimation(float progress)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // fcmp s8, s0
        // cmp w8, w20
        if (ArmCondition.EQ) goto B9;
        // fcmp s8, s0
        if (ArmCondition.LE) goto B6;
        if (x0 == 0) goto B10;
        goto B8;

    B6:
        if (x0 == 0) goto B10;

    B8:
        UnityEngine.Animator.Play(/* … */);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

}
