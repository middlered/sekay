// Sekai.LivePerformance.SekaiAtomClip
namespace Sekai.LivePerformance;

class SekaiAtomClip
{
    public SekaiAtomClip()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<UnityEngine.Playables.PlayableBehaviour>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.Playables.PlayableAsset..ctor);
    }

    public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Playables.ScriptPlayable<object>.Create(/* … */);
        TailCall(UnityEngine.Playables.ScriptPlayable<object>.op_Implicit);
    }

    public void SetClipDuration(double clipDuration)
    {
        return;
    }

    public void SetResolver(IAtomResolver resolver)
    {
        TailCall(Unresolved);
    }

    public IAtomResolver get_Resolver()
    {
        return Result();
    }

    public ClipCaps get_clipCaps()
    {
        return Result();
    }

    public override double get_duration()
    {
        // fcmp d0, #0.0
        return Result();
    }

    private void set_Resolver(IAtomResolver value)
    {
        TailCall(Unresolved);
    }

}
