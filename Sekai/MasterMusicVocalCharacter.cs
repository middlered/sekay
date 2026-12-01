// Sekai.MasterMusicVocalCharacter
namespace Sekai;

class MasterMusicVocalCharacter
{
    public MasterMusicVocalCharacter()
    {
        TailCall(System.Object..ctor);
    }

    public UnitType GetUnitType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        if (w8 == 0) goto B6;

    B5:
        return Result();

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (x0 == 0) goto B5;
        return Result();

    B9:
        UnresolvedCall();
    }

    public void OnAfterDeserialize()
    {
        if (x8 == 0) goto B5;
        System.String.Intern(/* … */);
        TailCall(Unresolved);

    B5:
        TailCall(Unresolved);
    }

    public void OnBeforeSerialize()
    {
        return;
    }

    public CharacterType get_CharacterType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return Result();
    }

}
