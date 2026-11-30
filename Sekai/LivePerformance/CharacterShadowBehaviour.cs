// Sekai.LivePerformance.CharacterShadowBehaviour
namespace Sekai.LivePerformance;

class CharacterShadowBehaviour
{
    public CharacterShadowBehaviour()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
    }

    public override void OnBehaviourPlay(Playable playable, FrameData info)
    {
        UnityEngine.Playables.PlayableBehaviour.OnBehaviourPlay(/* … */);
        if (x0 == 0) goto B3;
        if (x8 == 0) goto B4;
        Core.CharacterShadowController.SetDirectionalShadowMaterial(/* … */);

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    public void Setup(CharacterShadowController shadowController)
    {
        TailCall(Unresolved);
    }

}
