// Sekai.Live.Model.LiveSEAssetBundleModel
namespace Sekai.Live.Model;

class LiveSEAssetBundleModel
{
    public LiveSEAssetBundleModel(LiveMusicData.CollaborationModeState collaborationModeState, MasterCollaborationModeModel collaborationMode)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        // cmp w21, #1
        if (ArmCondition.NE) goto B5;
        if (x20 == 0) goto B5;
        goto B8;

    B5:
        if (w8 == 0) goto B10;
        if (w8 == 0) goto B11;

    B7:
        AssetBundleNames.GetLiveNoteSeAssetPathName(/* … */);

    B8:
        if (x19 == 0) goto B12;
        TailCall(Unresolved);

    B10:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B11:
        UnresolvedCall();
        goto B7;

    B12:
        UnresolvedCall();
    }

    public string get_AssetBundleName()
    {
        return Result();
    }

}
