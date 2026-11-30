// Sekai.Timeline.Common.ShaderProperty.ShaderPropertyControlGroupClipBase<__Il2CppFullySharedGenericType>
namespace Sekai.Timeline.Common.ShaderProperty;

class ShaderPropertyControlGroupClipBase<__Il2CppFullySharedGenericType>
{
    protected ShaderPropertyControlGroupClipBase()
    {
        TailCall(Sekai.Timeline.Common.ReferenceClipBase..ctor);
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

    public TValue get_Default()
    {
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public bool get_IsApplyDefault()
    {
        UnresolvedCall();
        return Result();
    }

    public override ClipCaps get_clipCaps()
    {
        return Result();
    }

}
