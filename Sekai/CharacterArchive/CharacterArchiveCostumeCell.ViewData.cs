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
        if ((w9 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B9:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x23 == 0) goto B29;
        _ = MasterCostume3DDataModel.Id;
        if (x22 == 0) goto B30;
        UserDataManager.GetCostume3DStatus(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B5;
        _ = UserCostume3DStatus.Status;
        // cmp w0, #2
        goto B5;

    B15:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B16:
        if (w8 == 0) goto B20;
        _ = MasterCostume3DDataModel.ArchiveDisplayType;
        // cmp w0, #2
        if (ArmCondition.NE) goto B19;

    B18:

    B19:
        return Result();

    B20:
        _ = MasterCostume3DDataModel.ArchivePublishedAt;
        if (w8 == 0) goto B23;
        TimeUtility.IsPassedCurrentTime(/* … */);
        if (w0 == 0) goto B25;
        goto B24;

    B23:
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
        if (ArmCondition.NE) goto B19;
        goto B18;

    B27:
        _ = MasterCostume3DDataModel.ArchiveDisplayType;
        // cmp w0, #2
        if (ArmCondition.EQ) goto B18;
        goto B19;

    B29:
        UnresolvedCall();
        goto B31;

    B30:
        UnresolvedCall();

    B31:

    B32:
        UnresolvedCall();
        goto B39;
        goto B39;
        goto B39;
        goto B39;
        goto B39;
        goto B39;
        goto B39;

    B39:
        // cmp w1, #1
        if (ArmCondition.NE) goto B42;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B16;
        UnresolvedCall();

    B42:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

}
