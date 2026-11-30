// Sekai.MasterCollaborationModeModel
namespace Sekai;

class MasterCollaborationModeModel
{
    public MasterCollaborationModeModel(MasterCollaborationMode master)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B7;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        AssetBundleNames.GetMusicCollaborationRhythmGameAssetBundleName(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B7;
        AssetBundleNames.GetMusicCollaborationOutGameAssetBundleName(/* … */);
        TailCall(Unresolved);

    B7:
        UnresolvedCall();
    }

    public string get_OutGameAssetBundleName()
    {
        return Result();
    }

    public string get_RhythmGameAssetBundleName()
    {
        return Result();
    }

}
