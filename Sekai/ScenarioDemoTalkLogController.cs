// Sekai.ScenarioDemoTalkLogController
namespace Sekai;

class ScenarioDemoTalkLogController
{
    public ScenarioDemoTalkLogController()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        // Generated implementations: 1, 104 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);
    }

    public void Init(List<DebugTalkLogWindowCell.ViewData> viewDatas, Action<int> onClickJump)
    {
        // Generated implementations: 1, 92 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B5;
        DebugTalkLogWindowDialog.Initialize(/* … */);
        if (x0 == 0) goto B5;
        TailCall(Sekai.DebugTalkLogWindowDialog.SetLogs);

    B5:
        UnresolvedCall();
    }

}
