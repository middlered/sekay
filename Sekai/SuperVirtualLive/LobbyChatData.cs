// Sekai.SuperVirtualLive.LobbyChatData
namespace Sekai.SuperVirtualLive;

class LobbyChatData
{
    public LobbyChatData()
    {
        TailCall(System.Object..ctor);
    }

    public string get_Message()
    {
        return Result();
    }

    public string get_Nickname()
    {
        return Result();
    }

    public long get_SpeakTime()
    {
        return Result();
    }

    public void set_Message(string value)
    {
        TailCall(Unresolved);
    }

    public void set_Nickname(string value)
    {
        TailCall(Unresolved);
    }

    public void set_SpeakTime(long value)
    {
        return;
    }

}
