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
        if (x0 == 0) goto B4;
        UnresolvedCall();
        TailCall(Sekai.ApplicationLocalSettings.SaveToStorage);

    B4:
        UnresolvedCall();
    }

}
