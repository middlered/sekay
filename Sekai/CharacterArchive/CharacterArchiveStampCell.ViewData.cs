// Sekai.CharacterArchive.CharacterArchiveStampCell.ViewData
namespace Sekai.CharacterArchive;

class CharacterArchiveStampCell.ViewData
{
    public ViewData(int stampId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<MasterStampModel>(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        UserDataManager.GetStamp(/* … */);
        UnresolvedCall();
        // cmp x8, #0
        if (x8 == 0) goto B5;
        goto B12;

    B5:
        if (x0 == 0) goto B19;
        _ = MasterStampModel.ArchivePublishedAt;
        if (w9 == 0) goto B22;
        TimeUtility.IsPassedCurrentTime(/* … */);
        if (w0 == 0) goto B11;

    B8:
        if (x8 == 0) goto B19;
        // cmp w8, #1
        goto B12;

    B22:
        UnresolvedCall();
        TimeUtility.IsPassedCurrentTime(/* … */);
        if (w0 != 0) goto B8;

    B11:

    B12:
        if (x0 == 0) goto B19;
        // cmp w8, #2
        if (ArmCondition.NE) goto B23;

    B23:
        _ = MasterStampModel.AssetBundleName;
        if (w9 != 0) goto B25;
        UnresolvedCall();

    B25:
        AssetBundleNames.GetStampBundleName(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B19;
        _ = MasterStampModel.AssetBundleName;
        TailCall(Unresolved);

    B19:
        UnresolvedCall();
    }

    public string get_FileName()
    {
        return Result();
    }

    public bool get_IsHaving()
    {
        return Result();
    }

    public MasterStampModel get_MasterStampModel()
    {
        return Result();
    }

    public string get_StampAssetBundleName()
    {
        return Result();
    }

    public CharacterArchiveStampCell.ViewData.ViewMode get_StampViewMode()
    {
        return Result();
    }

    public UserStamp get_UserStamp()
    {
        return Result();
    }

}
