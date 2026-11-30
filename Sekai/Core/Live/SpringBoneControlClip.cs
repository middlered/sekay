// Sekai.Core.Live.SpringBoneControlClip
namespace Sekai.Core.Live;

class SpringBoneControlClip
{
    public SpringBoneControlClip()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Timeline.Common.ReferenceFloatBlend>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Timeline.Common.ReferenceFloatBlend>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Timeline.Common.ReferenceFloatBlend>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.Playables.PlayableAsset..ctor);
    }

    public ReferenceFloatBlend get_DragForce()
    {
        return Result();
    }

    public ReferenceFloatBlend get_StiffnessForce()
    {
        return Result();
    }

    public ReferenceFloatBlend get_WindInfluence()
    {
        return Result();
    }

}
