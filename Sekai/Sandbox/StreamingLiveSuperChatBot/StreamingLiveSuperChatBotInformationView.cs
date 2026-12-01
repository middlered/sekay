// Sekai.Sandbox.StreamingLiveSuperChatBot.StreamingLiveSuperChatBotInformationView
namespace Sekai.Sandbox.StreamingLiveSuperChatBot;

class StreamingLiveSuperChatBotInformationView
{
    public StreamingLiveSuperChatBotInformationView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void ShowConnectingGroupsLogMessage(string message, bool isClear = false)
    {
        if (w2 == 0) goto B3;
        if (x19 != 0) goto B9;
        goto B6;

    B3:
        if (x19 == 0) goto B6;
        CallIndirect(x9);
        System.String.Concat(/* … */);

    B9:
        TailJumpIndirect(x3);

    B6:
        UnresolvedCall();
    }

    public void ShowCurrentConnectingGroupsCount(int count)
    {
        System.Int32.ToString(/* … */);
        if (x19 == 0) goto B2;
        CallIndirect(x9);
        return;

    B2:
        UnresolvedCall();
    }

    public void ShowProcessLogMessage(string message, bool isClear = false)
    {
        if (w2 == 0) goto B3;
        if (x19 != 0) goto B9;
        goto B6;

    B3:
        if (x19 == 0) goto B6;
        CallIndirect(x9);
        System.String.Concat(/* … */);

    B9:
        TailJumpIndirect(x3);

    B6:
        UnresolvedCall();
    }

}
