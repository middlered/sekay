// Sekai.Timeline.Streaming.MobAvatarColorBehaviour
namespace Sekai.Timeline.Streaming;

class MobAvatarColorBehaviour
{
    public MobAvatarColorBehaviour()
    {
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
    }

    public override void OnGraphStart(Playable playable)
    {
        // Generated implementations: 1, 8 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B6;
        if (w8 == 0) goto B7;
        if (x21 != 0) goto B11;
        goto B8;

    B6:
        return;

    B7:
        UnresolvedCall();
        if (x21 != 0) goto B11;

    B8:
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B11:
        System.Linq.Enumerable.Sum<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    public float get_ColorMapSum()
    {
        return Result();
    }

    private void set_ColorMapSum(float value)
    {
        return;
    }

}
