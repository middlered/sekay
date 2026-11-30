// Sekai.LoginRewardScreen
namespace Sekai;

class LoginRewardScreen
{
    public LoginRewardScreen()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void OnClickButton()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    public void Setup(int resourceBoxId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;
        LoginBonusCell.Setup(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        WordingManager.Get(/* … */);
        if (x8 == 0) goto B8;
        System.String.Format(/* … */);
        if (x20 == 0) goto B8;
        TailJumpIndirect(x3);

    B8:
        UnresolvedCall();
    }

    public Action get_OnClickEvent()
    {
        return Result();
    }

    public void set_OnClickEvent(Action value)
    {
        TailCall(Unresolved);
    }

}
