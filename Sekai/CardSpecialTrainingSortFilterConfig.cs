// Sekai.CardSpecialTrainingSortFilterConfig
namespace Sekai;

class CardSpecialTrainingSortFilterConfig
{
    public CardSpecialTrainingSortFilterConfig()
    {
        CallConstructor<System.Object>(/* … */);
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
        if (x8 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        UnresolvedCall();
    }

    public override void Save()
    {
        if (x0 == 0) goto B15;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B13:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        PersistentDataUtility.Save<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(Unresolved);

    B15:
        UnresolvedCall();
    }

}
