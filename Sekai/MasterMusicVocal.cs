// Sekai.MasterMusicVocal
namespace Sekai;

class MasterMusicVocal
{
    public MasterMusicVocal()
    {
        TailCall(System.Object..ctor);
    }

    public bool ExistsCharacterByUnitType(UnitType unitType)
    {
        // Generated implementations: 1, 56 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B4;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(ImprovedLinq.Any<__Il2CppFullySharedGenericType>);

    B4:
        UnresolvedCall();
    }

    public void OnAfterDeserialize()
    {
        if (x0 == 0) goto B3;
        System.String.Intern(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B4;

    B2:
        System.String.Intern(/* … */);
        TailCall(Unresolved);

    B3:
        UnresolvedCall();
        if (x0 != 0) goto B2;

    B4:
        TailCall(Unresolved);
    }

    public void OnBeforeSerialize()
    {
        return;
    }

    public ArchiveDisplayType get_ArchiveDisplayType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return Result();

    B4:
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return Result();
    }

    public MusicVocalType get_MusicVocalType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return Result();
    }

}
