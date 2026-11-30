// Sekai.VirtualLiveSettingCommonPage
namespace Sekai;

class VirtualLiveSettingCommonPage
{
    public VirtualLiveSettingCommonPage()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void CollectCurrentSettings(ApplicationLocalSettings settings)
    {
        if (x0 == 0) goto B3;
        _ = UI.CustomIndexToggleGroup.SelectedIndex;
        if (x19 == 0) goto B3;
        TailCall(Sekai.ApplicationLocalSettings.set_VirtualLiveQuality);

    B3:
        UnresolvedCall();
    }

    public void Initialize(ApplicationLocalSettings settings)
    {
        if (x1 == 0) goto B3;
        _ = ApplicationLocalSettings.VirtualLiveQuality;
        if (x19 == 0) goto B3;
        TailCall(Sekai.UI.CustomIndexToggleGroup.set_SelectedIndex);

    B3:
        UnresolvedCall();
    }

}
