// Sekai.CharacterArchive.CharacterArchiveAnotherVocalCell.ViewData
namespace Sekai.CharacterArchive;

class CharacterArchiveAnotherVocalCell.ViewData
{
    public ViewData(int musicVocalId)
    {
        // Generated implementations: 2, 76 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B31;
        MasterDataManager.GetMasterMusicVocal(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B31;
        if (x0 == 0) goto B31;
        MasterDataManager.GetMasterMusicAll(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B31;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x23 != 0) goto B12;
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B12:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        MusicUtility.GetJacketVariableResourceInfo(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B31;
        if (x0 == 0) goto B31;
        UserDataManager.GetUserMusicVocals(/* … */);
        if (x0 == 0) goto B19;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B20;
        goto B27;

    B19:

    B20:
        if (x8 == 0) goto B31;
        if (w8 == 0) goto B25;
        TimeUtility.IsPassedCurrentTime(/* … */);
        if (w0 == 0) goto B26;

    B23:
        if (x0 == 0) goto B31;
        _ = MasterMusicVocal.ArchiveDisplayType;
        // cmp w0, #1
        goto B27;

    B25:
        UnresolvedCall();
        TimeUtility.IsPassedCurrentTime(/* … */);
        if (w0 != 0) goto B23;

    B26:

    B27:
        if (x0 == 0) goto B31;
        _ = MasterMusicVocal.ArchiveDisplayType;
        // cmp w0, #2
        if (ArmCondition.NE) goto B30;

    B30:
        return Result();

    B31:
        UnresolvedCall();
    }

}
