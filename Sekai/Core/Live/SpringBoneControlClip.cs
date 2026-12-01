// Sekai.Core.Live.SpringBoneControlClip
namespace Sekai.Core.Live;

class SpringBoneControlClip
{
    static SpringBoneControlClip()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public SpringBoneControlClip()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();

    B5:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<Timeline.Common.ReferenceFloatBlend>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Timeline.Common.ReferenceFloatBlend>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Timeline.Common.ReferenceFloatBlend>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Timeline.Common.ReferenceFloatBlend>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Timeline.Common.ReferenceFloatBlend>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Timeline.Common.ReferenceFloatBlend>(/* … */);
        UnresolvedCall();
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

    public ReferenceFloatBlend get_HipDragForce()
    {
        return Result();
    }

    public ReferenceFloatBlend get_HipStiffnessForce()
    {
        return Result();
    }

    public ReferenceFloatBlend get_HipWindInfluence()
    {
        return Result();
    }

    public ReferenceFloatBlend get_NeckDragForce()
    {
        return Result();
    }

    public ReferenceFloatBlend get_NeckStiffnessForce()
    {
        return Result();
    }

    public ReferenceFloatBlend get_NeckWindInfluence()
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
