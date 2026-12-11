// Sekai.DeckListView
namespace Sekai;

class DeckListView
{
    public DeckListView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void ChangeDeck(int offsetIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.MathUtility.Wrap(/* … */);
        DeckListView.SetDeck(/* … */);
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        UIPartsSelector.UpdateSelector(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        DeckUtility.GetMainDeckId(/* … */);
        if (x19 == 0) goto B8;
        TailCall(Sekai.DeckSelector.UpdateMain);

    B8:
        UnresolvedCall();
    }

    public void ChangeDeckBack()
    {
        TailCall(Sekai.DeckListView.ChangeDeck);
    }

    public void ChangeDeckNext()
    {
        TailCall(Sekai.DeckListView.ChangeDeck);
    }

    public DeckCardView[] GetDeckCardViews()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    private int GetStartTabIndexByLivePlayMode(Nullable<LivePlayMode> livePlayMode)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B16;
        if ((w9 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B20:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #4
        if (ArmCondition.NE) goto B16;
        if ((w8 & (1UL << 0)) == 0) goto B14;

    B13:
        return Result();

    B14:
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B18;
        if ((w0 & (1UL << 31)) == 0) goto B13;

    B16:
        if (x8 == 0) goto B18;
        return Result();

    B18:
        UnresolvedCall();
    }

    public void Hide()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B8;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B8;
        if (x19 == 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.LT) goto B7;

    B5:
        if (x0 == 0) goto B8;
        DeckCardView.SetActive(/* … */);
        // cmp w20, w8
        if (ArmCondition.LT) goto B5;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void Initialize(DeckListView.DeckListData data, Nullable<LivePlayMode> livePlayMode, TotalPowerDataModel totalPowerData, Action<int> onSelectDeck, bool isAvailableCostumeSelection = false, bool isMVOnlyDeck = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B24:
        UnresolvedCall();
        UnresolvedCall();
        if ((w23 & (1UL << 0)) != 0) goto B25;
        if (x8 == 0) goto B19;
        if (x8 == 0) goto B19;
        // cmp w8, #9
        if (ArmCondition.LE) goto B7;

    B25:
        DeckListView.GetStartTabIndexByLivePlayMode(/* … */);
        DeckListView.InitializeDeckTabList(/* … */);
        if (x22 == 0) goto B19;
        UnresolvedCall();
        EventUtility.CreateCurrentEventTotalPowerDataModel(/* … */);
        UnresolvedCall();
        DeckListView.SetDeck(/* … */);
        TailCall(Sekai.DeckListView.SetCallback);

    B7:
        UnresolvedCall();
        if (x8 == 0) goto B19;
        if (x8 == 0) goto B19;
        UnresolvedCall();
        if (x19 == 0) goto B19;
        if (x0 == 0) goto B12;
        UnresolvedCall();
        if (x0 == 0) goto B21;

    B12:
        if (w8 == 0) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B15;
        UnresolvedCall();
        if (x0 == 0) goto B21;

    B15:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B20;
        UnresolvedCall();
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        CP.LogUtility.LogError(/* … */);
        return;

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void InitializeDeckTabList(int startTabIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B10;
        if (x0 == 0) goto B10;
        UnresolvedCall();
        if (x20 == 0) goto B10;
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);

    B3:
        return;

    B10:
        UnresolvedCall();
    }

    private void OnSelectDeckTabList(int deckNum)
    {
        // cmp w8, w19
        if (ArmCondition.EQ) goto B5;
        DeckListView.SetDeck(/* … */);

    B5:
        if (x8 == 0) goto B7;
        CallIndirect(x9);

    B7:
        return;
    }

    private void SetCallback()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B11;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B11;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 == 0) goto B11;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B11;
        TailCall(UnityEngine.Events.UnityEvent.AddListener);

    B11:
        UnresolvedCall();
    }

    private void SetDeck(int deckIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B14;
        if (x8 == 0) goto B14;
        // cmp w9, w21
        if (ArmCondition.LS) goto B15;
        if ((w9 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B16:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        if (x20 == 0) goto B14;
        // cmp w25, #4
        DeckView.Setup(/* … */);
        CP.SystemUtility.SafeCallback(/* … */);
        return;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
    }

    public void SetDeckSelectorCellButtonEnable(bool enable)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.DeckSelector.SetButtonEnable);

    B5:
        UnresolvedCall();
    }

    public void SetDeckView()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.DeckView.SetCardViews);

    B5:
        UnresolvedCall();
    }

    public void SetInteractive(bool interactive, int mainDeckId)
    {
        if ((w8 & (1UL << 0)) == 0) goto B2;
        return;

    B2:
        if (x0 == 0) goto B6;
        DeckSelector.SetInteractive(/* … */);
        if (x0 == 0) goto B6;
        UI.CustomButton.SetActive(/* … */);
        if (x0 == 0) goto B6;
        TailCall(Sekai.UI.CustomButton.SetActive);

    B6:
        UnresolvedCall();
    }

    public void SetMainDeck(int deckIndex)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.DeckSelector.UpdateMain);

    B5:
        UnresolvedCall();
    }

    public void SetTotalPower(TotalPowerDataModel totalPowerData)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.DeckView.SetTotalPowerData);

    B2:
        UnresolvedCall();
    }

    public void Show(bool has6thMember = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B21;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B21;
        if (x20 == 0) goto B21;
        // cmp w8, #1
        if ((w19 & (1UL << 0)) == 0) goto B11;
        if (ArmCondition.LT) goto B71;
        if (w8 == 0) goto B22;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B23;

    B9:
        // cmp w8, #2
        if (ArmCondition.GE) goto B26;
        goto B71;

    B11:
        if (ArmCondition.LT) goto B71;
        goto B15;

    B89:
        // cmp x21, #5
        DeckCardView.SetActive(/* … */);

    B14:
        // cmp x21, x8
        if (ArmCondition.GE) goto B71;

    B15:
        if (w8 == 0) goto B18;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B14;
        goto B19;

    B18:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B14;

    B19:
        // cmp x21, x8
        if (ArmCondition.HS) goto B72;
        if (x0 != 0) goto B89;

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;

    B23:
        if (w8 == 0) goto B72;
        if (x0 == 0) goto B21;
        DeckCardView.SetActive(/* … */);
        // cmp w8, #2
        if (ArmCondition.LT) goto B71;

    B26:
        if (w8 == 0) goto B30;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B31;

    B28:
        // cmp w8, #3
        if (ArmCondition.GE) goto B34;
        goto B71;

    B30:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B28;

    B31:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B72;
        if (x0 == 0) goto B21;
        DeckCardView.SetActive(/* … */);
        // cmp w8, #3
        if (ArmCondition.LT) goto B71;

    B34:
        if (w8 != 0) goto B36;
        UnresolvedCall();

    B36:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B40;
        // cmp x8, #3
        if (ArmCondition.LO) goto B72;
        if (x0 == 0) goto B21;
        DeckCardView.SetActive(/* … */);

    B40:
        // cmp w8, #4
        if (ArmCondition.LT) goto B71;
        if (w8 != 0) goto B43;
        UnresolvedCall();

    B43:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B47;
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B72;
        if (x0 == 0) goto B21;
        DeckCardView.SetActive(/* … */);

    B47:
        // cmp w8, #5
        if (ArmCondition.LT) goto B71;
        if (w8 != 0) goto B50;
        UnresolvedCall();

    B50:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B54;
        // cmp x8, #5
        if (ArmCondition.LO) goto B72;
        if (x0 == 0) goto B21;
        DeckCardView.SetActive(/* … */);

    B54:
        // cmp w8, #6
        if (ArmCondition.LT) goto B71;
        if (w8 != 0) goto B57;
        UnresolvedCall();

    B57:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B61;
        // cmp x8, #6
        if (ArmCondition.LO) goto B72;
        if (x0 == 0) goto B21;
        DeckCardView.SetActive(/* … */);

    B61:
        // cmp w8, #7
        if (ArmCondition.LT) goto B71;
        goto B85;

    B96:
        DeckCardView.SetActive(/* … */);

    B84:
        // cmp x22, x8
        if (ArmCondition.GE) goto B71;

    B85:
        if (w9 != 0) goto B87;
        UnresolvedCall();

    B87:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B84;
        // cmp x22, x8
        if (ArmCondition.HS) goto B72;
        if (x0 != 0) goto B96;
        goto B21;

    B71:
        return;

    B72:
        UnresolvedCall();
    }

    public void UpdateName()
    {
        if (x8 == 0) goto B7;
        if (x8 == 0) goto B7;
        // cmp w9, w10
        if (ArmCondition.HS) goto B8;
        if (x10 == 0) goto B7;
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        TailJumpIndirect(x3);

    B7:
        UnresolvedCall();

    B8:
        UnresolvedCall();
    }

    public void UpdateView()
    {
        TailCall(Sekai.DeckListView.SetDeck);
    }

    public int get_CurrentDeckIndex()
    {
        return Result();
    }

    private bool get_IsAvailableCostumeSelection()
    {
        return Result();
    }

    public DeckCardView get_MvDeckCardView()
    {
        if (x8 == 0) goto B5;
        if (x8 == 0) goto B5;
        // cmp w9, #6
        if (ArmCondition.GE) goto B4;
        return Result();

    B4:
        return Result();

    B5:
        UnresolvedCall();
    }

    private void set_IsAvailableCostumeSelection(bool value)
    {
        return;
    }

}
