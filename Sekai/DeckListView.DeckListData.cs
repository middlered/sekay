// Sekai.DeckListView.DeckListData
namespace Sekai;

class DeckListView.DeckListData
{
    public DeckListData(bool isOnlyMV = false)
    {
        CallConstructor<System.Object>(/* … */);
        if (w20 == 0) goto B2;
        TailCall(Sekai.DeckListView.DeckListData.SetupForMVOnly);

    B2:
        TailCall(Sekai.DeckListView.DeckListData.Setup);
    }

    public bool DisabledSaveDeck()
    {
        // Generated implementations: 1, 80 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B15;
        // cmp w9, w10
        if (ArmCondition.HS) goto B16;
        if (x0 == 0) goto B15;
        DeckView.DeckData.IsEmptyDeck(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        return Result();

    B7:
        if (w8 == 0) goto B10;
        if (x20 != 0) goto B14;
        goto B11;

    B10:
        UnresolvedCall();
        if (x20 != 0) goto B14;

    B11:
        if (w9 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B14:
        TailCall(ImprovedLinq.Any<__Il2CppFullySharedGenericType>);

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
    }

    public CardDeckCutOutViewDataBase GetMemberData(int deckIndex, int memberIndex)
    {
        if (x8 == 0) goto B6;
        // cmp w9, w1
        if (ArmCondition.LS) goto B7;
        if (x8 == 0) goto B6;
        if (x8 == 0) goto B6;
        // cmp w9, w2
        if (ArmCondition.LS) goto B7;
        return Result();

    B6:
        UnresolvedCall();

    B7:
        UnresolvedCall();
    }

    private void Setup()
    {
        // Generated implementations: 1, 44 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        if (x8 == 0) goto B25;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        if (x8 == 0) goto B24;
        if (x8 == 0) goto B25;
        if (w8 == 0) goto B37;
        DeckUtility.GetMainDeck(/* … */);
        if (x0 == 0) goto B38;

    B9:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B24;
        if (x9 == 0) goto B24;

    B12:
        // cmp w8, w9
        if (ArmCondition.GE) goto B36;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        if (x8 == 0) goto B24;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        System.Array.Find<__Il2CppFullySharedGenericType>(/* … */);
        if (x23 == 0) goto B19;
        UnresolvedCall();
        CallConstructor<DeckView.DeckData>(/* … */);
        if (x24 == 0) goto B24;
        if (x22 != 0) goto B21;
        goto B22;

    B19:
        DeckView.DeckData.CreateEmptyDeckData(/* … */);
        if (x24 == 0) goto B24;
        if (x0 == 0) goto B22;

    B21:
        UnresolvedCall();
        if (x0 == 0) goto B55;

    B22:
        // cmp w21, w8
        if (ArmCondition.HS) goto B54;
        UnresolvedCall();
        if (x9 != 0) goto B12;

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        if (x8 == 0) goto B24;
        if (x8 == 0) goto B24;
        UnresolvedCall();
        if (x19 == 0) goto B24;
        if (x0 == 0) goto B31;
        UnresolvedCall();
        if (x0 == 0) goto B55;

    B31:
        if (w8 == 0) goto B54;
        UnresolvedCall();
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:

    B35:
        CP.LogUtility.LogError(/* … */);

    B36:
        return;

    B37:
        UnresolvedCall();
        DeckUtility.GetMainDeck(/* … */);
        if (x0 != 0) goto B9;

    B38:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        if (x8 == 0) goto B24;
        if (x8 == 0) goto B24;
        UnresolvedCall();
        if (x19 == 0) goto B24;
        if (x0 == 0) goto B44;
        UnresolvedCall();
        if (x0 == 0) goto B55;

    B44:
        if (w8 == 0) goto B54;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        if (x8 == 0) goto B24;
        if (x8 == 0) goto B24;
        UnresolvedCall();
        if (x0 == 0) goto B50;
        UnresolvedCall();
        if (x0 == 0) goto B55;

    B50:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B54;
        UnresolvedCall();
        if (w8 != 0) goto B53;
        UnresolvedCall();

    B53:
        goto B35;

    B54:
        UnresolvedCall();

    B55:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetupForMVOnly()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        MVOnlyDeckCacheData.LoadFromStorage(/* … */);
        if (x0 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<DeckView.DeckData>(/* … */);
        if (x19 == 0) goto B8;
        if (x20 == 0) goto B6;
        UnresolvedCall();
        if (x0 == 0) goto B10;

    B6:
        if (w8 == 0) goto B9;
        TailCall(Unresolved);

    B8:
        UnresolvedCall();

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SwapMember(int deckIndex, int sourceIndex, int targetIndex)
    {
        if (x8 == 0) goto B4;
        // cmp w9, w1
        if (ArmCondition.LS) goto B5;
        if (x0 == 0) goto B4;
        TailCall(Sekai.DeckView.DeckData.SwapMember);

    B4:
        UnresolvedCall();

    B5:
        UnresolvedCall();
    }

    public void UpdateData()
    {
        if (x8 == 0) goto B10;
        goto B3;

    B2:
        if (x8 == 0) goto B10;

    B3:
        // cmp w20, w9
        if (ArmCondition.GE) goto B11;
        if (x21 == 0) goto B10;
        if (x8 == 0) goto B10;

    B7:
        // cmp x22, x9
        if (ArmCondition.GE) goto B2;
        if (x0 == 0) goto B10;
        CardViewDataBase.SetupUserCardData(/* … */);
        if (x8 != 0) goto B7;

    B10:
        UnresolvedCall();

    B11:
        return;
    }

    public DeckView.DeckData[] get_DeckDatas()
    {
        return Result();
    }

    public DeckView.DeckData get_MainDeck()
    {
        if (x8 == 0) goto B3;
        // cmp w9, w10
        if (ArmCondition.HS) goto B4;
        return Result();

    B3:
        UnresolvedCall();

    B4:
        UnresolvedCall();
    }

    public int get_MainDeckIndex()
    {
        return Result();
    }

    public void set_DeckDatas(DeckView.DeckData[] value)
    {
        TailCall(Unresolved);
    }

    public void set_MainDeckIndex(int value)
    {
        return;
    }

}
