// Sekai.MCTimeline.CheerBehaviour
namespace Sekai.MCTimeline;

class CheerBehaviour
{
    public CheerBehaviour()
    {
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
    }

    public string get_AisacKey()
    {
        return Result();
    }

    public AvatarManager get_AvatarManager()
    {
        return Result();
    }

    public PlayableDirector get_Director()
    {
        return Result();
    }

    public float get_FadeInTime()
    {
        return Result();
    }

    public float get_FadeOutTime()
    {
        return Result();
    }

    public float get_Volume()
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

    public void set_Director(PlayableDirector value)
    {
        TailCall(Unresolved);
    }

    public void set_FadeInTime(float value)
    {
        return;
    }

    public void set_FadeOutTime(float value)
    {
        return;
    }

    public void set_Volume(float value)
    {
        return;
    }

}
