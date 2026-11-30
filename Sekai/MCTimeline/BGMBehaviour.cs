// Sekai.MCTimeline.BGMBehaviour
namespace Sekai.MCTimeline;

class BGMBehaviour
{
    public BGMBehaviour()
    {
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
    }

    public string get_BGMKey()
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

    public void set_BGMKey(string value)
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

}
