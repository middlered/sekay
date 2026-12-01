// Sekai.CharacterArchive.CharacterArchiveCostumeColorCell.ViewData
namespace Sekai.CharacterArchive;

class CharacterArchiveCostumeColorCell.ViewData
{
    public ViewData(int costumeId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<MasterCostume3DDataModel>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B16;
        _ = MasterCostume3DDataModel.CostumePartType;
        if (x0 == 0) goto B16;
        _ = MasterCostume3DDataModel.ColorName;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        _ = MasterCostume3DDataModel.Id;
        if (x21 == 0) goto B16;
        UserDataManager.GetCostume3DStatus(/* … */);
        if (x0 == 0) goto B9;
        _ = UserCostume3DStatus.Status;
        // cmp w0, #2
        if (x0 != 0) goto B10;
        goto B16;

    B9:
        if (x0 == 0) goto B16;

    B10:
        _ = MasterCostume3DDataModel.ArchiveDisplayType;
        // cmp w0, #2
        if (ArmCondition.NE) goto B17;
        return Result();

    B17:
        if ((w8 & (1UL << 0)) == 0) goto B14;
        return Result();

    B14:
        if (x0 == 0) goto B16;
        _ = MasterCostume3DDataModel.ArchiveDisplayType;
        // cmp w0, #1
        return Result();

    B16:
        UnresolvedCall();
    }

}
