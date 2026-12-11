// Sekai.MemorialCard.CardMemorialAnimationEventReceiver
namespace Sekai.MemorialCard;

class CardMemorialAnimationEventReceiver
{
    public CardMemorialAnimationEventReceiver()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void OnAnimEventEndUpCut(int upCutIndex)
    {
        if (x8 == 0) goto B2;
        CallIndirect(x9);

    B2:
        return;
    }

    public void OnAnimEventPlayMainVideo()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    public void OnAnimEventPlayMemorialVoice()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    public void OnAnimEventPlayUpCut(int upCutIndex)
    {
        if (x8 == 0) goto B2;
        CallIndirect(x9);

    B2:
        return;
    }

    public void OnAnimEventPrepareUpCut(AnimationEvent ev)
    {
        if (x1 == 0) goto B4;
        if (x21 == 0) goto B3;
        _ = UnityEngine.AnimationEvent.intParameter;
        _ = UnityEngine.AnimationEvent.floatParameter;
        CallIndirect(x8);

    B3:

    B4:
        return;
    }

    public void SetEndUpCutAction(Action<int> action)
    {
        TailCall(Unresolved);
    }

    public void SetPlayMainVideoAction(Action action)
    {
        TailCall(Unresolved);
    }

    public void SetPlayMemorialVoiceAction(Action action)
    {
        TailCall(Unresolved);
    }

    public void SetPlayUpCutAction(Action<int> action)
    {
        TailCall(Unresolved);
    }

    public void SetPrepareUpCutAction(Action<int, float> action)
    {
        TailCall(Unresolved);
    }

}
