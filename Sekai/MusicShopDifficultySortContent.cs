// Sekai.MusicShopDifficultySortContent
namespace Sekai;

class MusicShopDifficultySortContent
{
    public MusicShopDifficultySortContent()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Hide()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    private void OnChanged(int index)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        MusicUtility.GetMusicDifficultyByDisplayIndex(/* … */);
        if (x8 == 0) goto B4;

    B3:
        CallIndirect(x9);

    B4:
        return;

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        MusicUtility.GetMusicDifficultyByDisplayIndex(/* … */);
        if (x8 != 0) goto B3;
        goto B4;
    }

    public void Setup(MusicDifficulty difficulty, Action<MusicDifficulty> onChanged)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B7;
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        MusicUtility.GetDisplayIndexByMusicDifficulty(/* … */);
        if (x20 == 0) goto B7;
        TailCall(Sekai.UI.CustomIndexToggleGroup.set_SelectedIndex);

    B7:
        UnresolvedCall();
    }

    public void Show()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

}
