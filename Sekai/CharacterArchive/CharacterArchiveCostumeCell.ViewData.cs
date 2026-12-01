// Sekai.CharacterArchive.CharacterArchiveCostumeCell.ViewData
namespace Sekai.CharacterArchive;

class CharacterArchiveCostumeCell.ViewData
{
    public ViewData(MasterCostume3DDataModel masterCostume, UnitType targetUnit, List<MasterCostume3DDataModel> group)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B32;
        _ = MasterCostume3DDataModel.CostumePartType;
        if (x21 == 0) goto B32;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;
        if ((w9 & (1UL << 0)) != 0) goto B45;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B46;

    B45:
        if ((w9 & (1UL << 0)) != 0) goto B46;

    B10:
        UnresolvedCall();

    B46:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x22 == 0) goto B29;
        _ = MasterCostume3DDataModel.Id;
        if (x21 == 0) goto B30;
        UserDataManager.GetCostume3DStatus(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B5;
        _ = UserCostume3DStatus.Status;
        // cmp w0, #2
        goto B5;

    B15:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B49:
        if ((w8 & (1UL << 0)) == 0) goto B51;
        _ = MasterCostume3DDataModel.ArchiveDisplayType;
        // cmp w0, #2
        if (ArmCondition.NE) goto B50;

    B18:

    B50:
        return Result();

    B51:
        _ = MasterCostume3DDataModel.ArchivePublishedAt;
        if (w9 == 0) goto B53;
        TimeUtility.IsPassedCurrentTime(/* … */);
        if (w0 == 0) goto B25;
        goto B24;

    B53:
        UnresolvedCall();
        TimeUtility.IsPassedCurrentTime(/* … */);
        if (w0 == 0) goto B25;

    B24:
        _ = MasterCostume3DDataModel.ArchiveDisplayType;
        // cmp w0, #1
        if (ArmCondition.NE) goto B27;

    B25:
        _ = MasterCostume3DDataModel.ArchiveDisplayType;
        // cmp w0, #2
        if (ArmCondition.NE) goto B50;
        goto B18;

    B27:
        _ = MasterCostume3DDataModel.ArchiveDisplayType;
        // cmp w0, #2
        if (ArmCondition.EQ) goto B18;
        goto B50;

    B29:
        UnresolvedCall();
        goto B31;

    B30:
        UnresolvedCall();

    B31:

    B32:
        UnresolvedCall();
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;

    B54:
        // cmp w1, #1
        if (ArmCondition.NE) goto B57;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B49;
        UnresolvedCall();

    B57:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

}
