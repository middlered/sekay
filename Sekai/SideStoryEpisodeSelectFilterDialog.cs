// Sekai.SideStoryEpisodeSelectFilterDialog
namespace Sekai;

class SideStoryEpisodeSelectFilterDialog
{
    public SideStoryEpisodeSelectFilterDialog()
    {
        TailCall(Sekai.CharacterFilterDialog..ctor);
    }

    public SideStoryFilteredData GetFilteredData()
    {
        if (x0 == 0) goto B4;
        _ = PublishFilterContent.FilteredData;
        if (x20 == 0) goto B4;
        UnresolvedCall();
        CharacterFilterDialog.GetCheckedIds(/* … */);
        if (x20 == 0) goto B4;
        Story.SideStory.SideStoryFilteredData.SetSelectedCharacterIds(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    private void SetReadStatus(int index)
    {
        if (x8 == 0) goto B2;
        return;

    B2:
        UnresolvedCall();
    }

    public void Setup(SideStoryFilteredData filteredData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        SideStoryEpisodeSelectFilterDialog.SetupReadStatus(/* … */);
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        PublishFilterContent.Setup(/* … */);
        if (x20 == 0) goto B8;
        UnresolvedCall();
        if (x0 == 0) goto B8;
        if (w8 == 0) goto B9;
        TailCall(Sekai.CharacterFilterDialog.Setup);

    B8:
        UnresolvedCall();

    B9:
        UnresolvedCall();
    }

    private void SetupPublished()
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.PublishFilterContent.Setup);

    B3:
        UnresolvedCall();
    }

    private void SetupReadStatus()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B7;
        UnresolvedCall();
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        UI.CustomIndexToggleGroup.set_SelectedIndex(/* … */);
        if (x8 == 0) goto B7;
        return;

    B7:
        UnresolvedCall();
    }

}
