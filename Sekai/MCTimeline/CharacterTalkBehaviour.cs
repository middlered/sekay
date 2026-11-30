// Sekai.MCTimeline.CharacterTalkBehaviour
namespace Sekai.MCTimeline;

class CharacterTalkBehaviour
{
    public CharacterTalkBehaviour()
    {
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
    }

    public override void OnBehaviourPause(Playable playable, FrameData info)
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B3:
        if (x0 == 0) goto B9;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B9;
        TailCall(UnityEngine.GameObject.SetActive);

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    public override void OnBehaviourPlay(Playable playable, FrameData info)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;

    B3:
        TailCall(Sekai.MCTimeline.CharacterTalkBehaviour.TalkCharacter);

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B6:
        if (x0 == 0) goto B9;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.SetActive(/* … */);
        TailCall(Sekai.MCTimeline.CharacterTalkBehaviour.TalkCharacter);

    B9:
        UnresolvedCall();
    }

    public override void ProcessFrame(Playable playable, FrameData info, object playerData)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B9;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B9;

    B6:
        if (x0 == 0) goto B13;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B13;
        _ = UnityEngine.GameObject.activeSelf;
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B9:
        return;

    B10:
        if (x0 == 0) goto B13;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B13;
        TailCall(UnityEngine.GameObject.SetActive);

    B13:
        UnresolvedCall();
    }

    public void TalkCharacter()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B6:
        if (x0 == 0) goto B10;
        CallIndirect(x9);

    B8:
        if (x0 == 0) goto B10;
        TailCall(Sekai.Core.VirtualLive.PerformerModel.PlayVoice);

    B10:
        UnresolvedCall();
    }

    public PerformerModel get_Character()
    {
        return Result();
    }

    public string get_CueName()
    {
        return Result();
    }

    public PlayableDirector get_Director()
    {
        return Result();
    }

    public float get_Offset()
    {
        return Result();
    }

    public string get_Serif()
    {
        return Result();
    }

    public Text get_SerifText()
    {
        return Result();
    }

    public void set_Character(PerformerModel value)
    {
        TailCall(Unresolved);
    }

    public void set_CueName(string value)
    {
        TailCall(Unresolved);
    }

    public void set_Director(PlayableDirector value)
    {
        TailCall(Unresolved);
    }

    public void set_Offset(float value)
    {
        return;
    }

    public void set_Serif(string value)
    {
        TailCall(Unresolved);
    }

    public void set_SerifText(Text value)
    {
        TailCall(Unresolved);
    }

}
