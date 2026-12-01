// Sekai.Sandbox.Multiplay.DebugPartyLiveInformationView
namespace Sekai.Sandbox.Multiplay;

class DebugPartyLiveInformationView
{
    public DebugPartyLiveInformationView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void SetTitleText(string content)
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        System.String.Concat(/* … */);
        if (x19 == 0) goto B4;
        TailJumpIndirect(x3);

    B4:
        UnresolvedCall();
    }

    public void UpdateText(int playerIndex, string content)
    {
        if (x8 == 0) goto B4;
        // cmp w9, w1
        if (ArmCondition.LS) goto B5;
        if (x0 == 0) goto B4;
        TailJumpIndirect(x3);

    B4:
        UnresolvedCall();

    B5:
        UnresolvedCall();
    }

}
