// Sekai.Sandbox.StreamingLiveSuperChatBot.StreamingLiveSuperChatBotPlayerInteractionView
namespace Sekai.Sandbox.StreamingLiveSuperChatBot;

class StreamingLiveSuperChatBotPlayerInteractionView
{
    public StreamingLiveSuperChatBotPlayerInteractionView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void LockView()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B5:
        UnresolvedCall();
    }

    public void UnlockView()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B5:
        UnresolvedCall();
    }

    public CustomButton get_ExecuteButton()
    {
        return Result();
    }

    public bool get_IncludePaidUserGroup()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public int get_NumOfGroups()
    {
        if (x8 == 0) goto B2;
        System.Int32.TryParse(/* … */);
        // cmp w0, #0
        return Result();

    B2:
        UnresolvedCall();
    }

    public int get_ScheduleId()
    {
        if (x8 == 0) goto B2;
        System.Int32.TryParse(/* … */);
        // cmp w0, #0
        return Result();

    B2:
        UnresolvedCall();
    }

}
