// Sekai.MasterPanelMissionCampaign
namespace Sekai;

class MasterPanelMissionCampaign
{
    public MasterPanelMissionCampaign()
    {
        TailCall(System.Object..ctor);
    }

    public void OnAfterDeserialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return;
    }

    public void OnBeforeSerialize()
    {
        return;
    }

    public PanelMissionSelectionType get_PanelMissionSelectionType()
    {
        return Result();
    }

    private void set_PanelMissionSelectionType(PanelMissionSelectionType value)
    {
        return;
    }

}
