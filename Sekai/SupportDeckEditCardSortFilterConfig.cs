// Sekai.SupportDeckEditCardSortFilterConfig
namespace Sekai;

class SupportDeckEditCardSortFilterConfig
{
    public SupportDeckEditCardSortFilterConfig(int gameCharacterId)
    {
        CallConstructor<System.Object>(/* … */);
        CharacterUtility.GetMasterGameCharacter(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailJumpIndirect(x2);
    }

    public sealed override void Load()
    {
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B4;
        UnresolvedCall();
        if (x8 == 0) goto B4;
        CharacterUtility.UnitTypeToFilterType(/* … */);
        if (x19 == 0) goto B4;
        return;

    B4:
        UnresolvedCall();
    }

    public override void Save()
    {
        if (x0 == 0) goto B6;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B3:
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        PersistentDataUtility.Save<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(Unresolved);

    B6:
        UnresolvedCall();
    }

    private MasterGameCharacter get_GameCharacter()
    {
        return Result();
    }

}
