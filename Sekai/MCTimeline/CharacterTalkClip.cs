// Sekai.MCTimeline.CharacterTalkClip
namespace Sekai.MCTimeline;

class CharacterTalkClip
{
    public CharacterTalkClip()
    {
        TailCall(UnityEngine.Playables.PlayableAsset..ctor);
    }

    public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Playables.ScriptPlayable<object>.Create(/* … */);
        UnityEngine.Playables.ScriptPlayable<object>.GetBehaviour(/* … */);
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B10;

    B6:
        if (x0 == 0) goto B15;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B15;
        UnresolvedCall();
        goto B11;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;

    B10:
        if (x21 == 0) goto B15;

    B11:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B15;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnityEngine.Playables.ScriptPlayable<object>.op_Implicit(/* … */);
        return Result();

    B15:
        UnresolvedCall();
    }

}
