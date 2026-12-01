// Sekai.Core.Streaming.MobAvatarTimelineController
namespace Sekai.Core.Streaming;

class MobAvatarTimelineController
{
    public MobAvatarTimelineController()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void OnPauseColor()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    public void OnPauseMotion(float time, MobAvatarMotionBehaviour.EventData eventData)
    {
        if (x8 == 0) goto B5;
        CallIndirect(x9);

    B5:
        return;
    }

    public void OnStartColor(StreamingLiveData.PenlightColorMap[] colorMaps, float rateSum)
    {
        if (x8 == 0) goto B5;
        CallIndirect(x9);

    B5:
        return;
    }

    public void OnStartColorById(int colorID)
    {
        if (x8 == 0) goto B2;
        CallIndirect(x9);

    B2:
        return;
    }

    public void OnStartMotion(float time, float fade, MobAvatarMotionBehaviour.EventData eventData)
    {
        if (x8 == 0) goto B5;
        CallIndirect(x9);

    B5:
        return;
    }

    public void OnStartStamp(IMobAvatarStampEventData eventData)
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x3);

    B2:
        return;
    }

    public void OnUpdateMotion(float time, MobAvatarMotionBehaviour.EventData eventData)
    {
        if (x8 == 0) goto B5;
        CallIndirect(x9);

    B5:
        return;
    }

}
