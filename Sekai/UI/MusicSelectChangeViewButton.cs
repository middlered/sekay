// Sekai.UI.MusicSelectChangeViewButton
namespace Sekai.UI;

class MusicSelectChangeViewButton
{
    public MusicSelectChangeViewButton()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void OnChangeMode()
    {
        // cmp w8, #1
        if (x0 == 0) goto B5;
        // cmp w8, #1
        UI.CustomImage.SetActive(/* … */);
        if (x0 == 0) goto B5;
        // cmp w8, #1
        UI.CustomImage.SetActive(/* … */);
        if (x8 == 0) goto B4;
        CallIndirect(x9);

    B4:
        return;

    B5:
        UnresolvedCall();
    }

    public void Setup(MusicListViewMode viewMode, Action<MusicListViewMode> onChangeMode)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x0 == 0) goto B5;
        // cmp w8, #0
        UI.CustomImage.SetActive(/* … */);
        if (x0 == 0) goto B5;
        // cmp w8, #1
        TailCall(Sekai.UI.CustomImage.SetActive);

    B5:
        UnresolvedCall();
    }

    private void SetupContents()
    {
        if (x0 == 0) goto B3;
        // cmp w8, #0
        UI.CustomImage.SetActive(/* … */);
        if (x0 == 0) goto B3;
        // cmp w8, #1
        TailCall(Sekai.UI.CustomImage.SetActive);

    B3:
        UnresolvedCall();
    }

}
