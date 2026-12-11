// Sekai.CardDeckCutOutViewDataBase
namespace Sekai;

class CardDeckCutOutViewDataBase
{
    protected CardDeckCutOutViewDataBase()
    {
        TailCall(System.Object..ctor);
    }

    public CardDeckCutOutViewDataBase(AnotherUserCard userCard, int deckIndex, int memberIndex, MasterCard[] deckInfo)
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<UserCard>(/* … */);
        CallConstructor<CardViewDataBase>(/* … */);
        return Result();
    }

    public CardDeckCutOutViewDataBase(CardDeckCutOutViewDataBase data)
    {
        CallConstructor<CardViewDataBase>(/* … */);
        if (x20 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public CardDeckCutOutViewDataBase(MultiLivePartyMember multiLivePartyMember)
    {
        CallConstructor<CardViewDataBase>(/* … */);
        return Result();
    }

    public CardDeckCutOutViewDataBase(PlayerInfo playerInfo)
    {
        CallConstructor<CardViewDataBase>(/* … */);
        return Result();
    }

    public CardDeckCutOutViewDataBase(UserCard userCard, bool isSpecialTraining)
    {
        CallConstructor<CardViewDataBase>(/* … */);
        return Result();
    }

    public CardDeckCutOutViewDataBase(UserCard userCard, int deckIndex, int memberIndex, MasterCard[] deckInfo, CardUtility.MultiUnitBonusEvaluation multiUnitEval = (CardUtility.MultiUnitBonusEvaluation)0)
    {
        CallConstructor<CardViewDataBase>(/* … */);
        return Result();
    }

    public CardDeckCutOutViewDataBase(int cardId, int deckIndex, int memberIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        UserDataManager.GetCard(/* … */);
        CallConstructor<CardViewDataBase>(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    public static CardDeckCutOutViewDataBase CreateEmptyCardData(int deckIndex, int memberIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B4;
        return Result();

    B4:
        UnresolvedCall();
    }

    public static CardDeckCutOutViewDataBase CreateOtherUserCardDeckCutOutViewData(UserCard userCard, bool isSpecialTraining, UserCardMemorialization[] memorializations)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<CardViewDataBase>(/* … */);
        CardViewDataBase.ApplyOtherUserMemorialization(/* … */);
        return Result();
    }

    public void DisposeAssetBundle()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B9;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        AssetBundleNames.GetMemberCutOutName(/* … */);
        if (x19 == 0) goto B9;
        TailCall(Sekai.AssetManager.Dispose);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    public int get_DeckIndex()
    {
        return Result();
    }

    public bool get_IsNot6thMember()
    {
        // cmp w8, #5
        return Result();
    }

    public bool get_IsSelected()
    {
        return Result();
    }

    public int get_MemberIndex()
    {
        return Result();
    }

    public void set_DeckIndex(int value)
    {
        return;
    }

    public void set_IsSelected(bool value)
    {
        return;
    }

    public void set_MemberIndex(int value)
    {
        return;
    }

}
