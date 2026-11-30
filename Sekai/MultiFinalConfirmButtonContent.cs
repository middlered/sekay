// Sekai.MultiFinalConfirmButtonContent
namespace Sekai;

class MultiFinalConfirmButtonContent
{
    public MultiFinalConfirmButtonContent()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void ChangeEnableDecideButton(bool enable)
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B2:
        UnresolvedCall();
    }

    public void SetMusicData(MasterMusicAll musicAll, MusicDifficulty difficulty)
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B2:
        UnresolvedCall();
    }

    public void Setup(MasterMusicAll musicAll, MusicDifficulty difficulty)
    {
        // Generated implementations: 2, 56 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B4:
        UnresolvedCall();
    }

    public void SwitchButtonState(MultiFinalConfirmButtonContent.ButtonState state)
    {
        if (x0 == 0) goto B3;
        // cmp w1, #0
        UI.CustomButton.SetActive(/* … */);
        if (x0 == 0) goto B3;
        // cmp w19, #1
        TailCall(Sekai.UI.CustomButton.SetActive);

    B3:
        UnresolvedCall();
    }

}
