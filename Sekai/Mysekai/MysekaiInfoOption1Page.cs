// Sekai.Mysekai.MysekaiInfoOption1Page
namespace Sekai.Mysekai;

class MysekaiInfoOption1Page
{
    public MysekaiInfoOption1Page()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void SetVoiceDLButtonState(bool isDLFinish)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        // cmp w19, #0
        WordingManager.Get(/* … */);
        if (x21 == 0) goto B7;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B7;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B7:
        UnresolvedCall();
    }

    public void Setup(Action onClickVoiceDL, Action<int> onMysekaiVisitSettingToggleGroupOnSelectedIndexChanged, int mysekaiRoomAcceptUserType)
    {
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x0 == 0) goto B4;
        UI.CustomIndexToggleGroup.set_SelectedIndex(/* … */);
        if (x0 == 0) goto B4;
        UI.CustomIndexToggleGroup.SetSelectedIndexWithoutNotify(/* … */);
        if (x0 == 0) goto B4;
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
    }

    public void SetupBulkHarvestTargetSetting(bool isVisible, Action onClickBulkHarvestTargetSetting)
    {
        if (x0 == 0) goto B4;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w21 == 0) goto B3;
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    public void SetupConvertFixtureNotificationToogle(Action<int> onConvertFixtureNotificationToggleGroupOnSelectedIndexChanged, int index)
    {
        if (x0 == 0) goto B4;
        UI.CustomIndexToggleGroup.set_SelectedIndex(/* … */);
        if (x0 == 0) goto B4;
        UI.CustomIndexToggleGroup.SetSelectedIndexWithoutNotify(/* … */);
        if (x0 == 0) goto B4;
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
    }

    public void SetupImageQualityToogle(Action<int> onMysekaiImageQualityToggleGroupOnSelectedIndexChanged, int index)
    {
        if (x0 == 0) goto B4;
        UI.CustomIndexToggleGroup.set_SelectedIndex(/* … */);
        if (x0 == 0) goto B4;
        UI.CustomIndexToggleGroup.SetSelectedIndexWithoutNotify(/* … */);
        if (x0 == 0) goto B4;
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
    }

    public void SetupMysekaiFpsQualityToogle(Action<int> onMysekaiFpsQualityToggleGroupOnSelectedIndexChanged, int index)
    {
        if (x0 == 0) goto B4;
        UI.CustomIndexToggleGroup.set_SelectedIndex(/* … */);
        if (x0 == 0) goto B4;
        UI.CustomIndexToggleGroup.SetSelectedIndexWithoutNotify(/* … */);
        if (x0 == 0) goto B4;
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
    }

}
