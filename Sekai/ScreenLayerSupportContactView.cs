// Sekai.ScreenLayerSupportContactView
namespace Sekai;

class ScreenLayerSupportContactView
{
    public ScreenLayerSupportContactView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Setup(SupportContactForm.Type type, Action<string, string> onReadySendMail)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.SupportContactForm.Initialize);

    B5:
        UnresolvedCall();
    }

}
