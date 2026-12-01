// Sekai.MCTimeline.CheerStopBehaviour
namespace Sekai.MCTimeline;

class CheerStopBehaviour
{
    public CheerStopBehaviour()
    {
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
    }

    public override void OnBehaviourPlay(Playable playable, FrameData info)
    {
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();

    B8:
        if (w8 != 0) goto B3;
        UnresolvedCall();

    B3:
        System.Enum.TryParse<__Il2CppFullySharedGenericStructType>(/* … */);
        if (x0 == 0) goto B5;
        Core.VirtualLive.AvatarManager.UpdateVirtualLiveAisac(/* … */);

    B5:
        return;
    }

    public string get_AisacKey()
    {
        return Result();
    }

    public AvatarManager get_AvatarManager()
    {
        return Result();
    }

    public float get_Duration()
    {
        return Result();
    }

    public void set_AisacKey(string value)
    {
        TailCall(Unresolved);
    }

    public void set_AvatarManager(AvatarManager value)
    {
        TailCall(Unresolved);
    }

    public void set_Duration(float value)
    {
        return;
    }

}
