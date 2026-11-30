// Sekai.BacktraceManager
namespace Sekai;

class BacktraceManager
{
    public BacktraceManager()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(CP.SingletonMonoBehaviour<object>..ctor);
    }

    private BacktraceData BeforeSend(BacktraceData data)
    {
        return Result();
    }

    private Dictionary<string, string> CreateAttribute(Dictionary<string, string> optionAttributes)
    {
        return Result();
    }

    public void Login()
    {
        return;
    }

    protected override void OnInitialize()
    {
        return;
    }

    public void SendError(LogReportType type, string message, Dictionary<string, string> optionAttributes, List<string> filePathes)
    {
        return;
    }

    public void SendMessage(BacktraceMessage category, string message, Dictionary<string, string> optionAttributes, List<string> filePathes)
    {
        return;
    }

    public void SendMessage(string category, string message, Dictionary<string, string> optionAttributes, List<string> filePathes)
    {
        return;
    }

    public void SetDefaultAttribute(Dictionary<string, string> basicAttribute)
    {
        return;
    }

    public void Setup()
    {
        return;
    }

}
