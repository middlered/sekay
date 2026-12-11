// Sekai.ScreenLayerDeckEditBase
namespace Sekai;

class ScreenLayerDeckEditBase
{
    protected ScreenLayerDeckEditBase()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    protected void ApplyMemorializationPublishBaseTime()
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B9;

    B3:
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        TimeUtility.GetCurrentTimestamp(/* … */);
        if (x19 == 0) goto B10;
        TailCall(Sekai.DeckEditCardSelector.SetMemorializationPublishBaseTime);

    B7:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    protected void DisposeCacheLoadAssetBundleMasterCard()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.DeckListEditController.DisposeCacheLoadAssetBundleMasterCard);

    B5:
        UnresolvedCall();
    }

    protected UniTask<bool> ExecuteEditAPI(bool checkChangedMainDeck = true)
    {
        // Async MoveNext: 668 bytes, 28 blocks, 9 conditional branches.
        // Async call: Sekai.DeckListEditController.ExecuteEditAPI x1
        // Generated implementations: 2, 760 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    protected virtual IDeckEditCardSelectViewModel GetCardSelectDataShip(CardDeckCutOutViewDataBase data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B14;
        _ = DeckListEditController.CurrentDeckData;
        if (x8 == 0) goto B14;
        UnresolvedCall();
        CallConstructor<DeckEditCardSelectViewModel>(/* … */);
        if (x0 == 0) goto B14;
        _ = DeckListEditController.CurrentDeckData;
        if (x0 == 0) goto B14;
        if (x22 == 0) goto B14;
        if (x8 == 0) goto B14;
        // cmp w9, w8
        if (ArmCondition.NE) goto B11;
        if (x21 == 0) goto B14;
        // cmp w8, #5
        goto B12;

    B11:

    B12:
        if (x20 == 0) goto B14;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        return Result();

    B14:
        UnresolvedCall();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        ScreenLayerDeckEditBase.ApplyMemorializationPublishBaseTime(/* … */);
        TailCall(Sekai.ScreenLayer.ScreenBootDone);
    }

    private void OnClickDeckEditCardSelectDecide(CardDeckCutOutViewDataBase data)
    {
        // Generated implementations: 2, 264 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B26;
        UnresolvedCall();
        UnresolvedCall();
        _ = EventUtility.DisplayableWorldBloomEvent;
        WorldBloomChapterUtility.IsFinalChapterEvent(/* … */);
        if (w0 == 0) goto B15;
        if (x0 == 0) goto B26;
        DeckListEditController.IsMainDeckLeaderChange(/* … */);
        if (w0 == 0) goto B15;
        if (x0 == 0) goto B26;
        _ = DeckListEditController.CurrentSupportDeckData;
        if (x0 == 0) goto B26;
        SupportDeckData.IsEmptyDeck(/* … */);
        if (w0 == 0) goto B23;
        if (x0 == 0) goto B26;
        DeckEditCardSelector.Close(/* … */);
        if (x0 == 0) goto B26;
        DeckListEditController.OnClickDeckEditCardSelectDecide(/* … */);
        if (x0 == 0) goto B26;
        DeckListEditController.ResetSupportDeckData(/* … */);
        if (x0 == 0) goto B26;
        DeckListEditController.UpdateSupportDeckView(/* … */);
        if (x0 == 0) goto B26;
        TailCall(Sekai.DeckListEditController.UpdateView);

    B15:
        if (x0 == 0) goto B26;
        DeckListEditController.IsValidDeckEditCardSelect(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B20;
        if (x0 == 0) goto B26;
        DeckEditCardSelector.Close(/* … */);
        if (x0 == 0) goto B26;
        TailCall(Sekai.DeckListEditController.OnClickDeckEditCardSelectDecide);

    B20:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        TailCall(Sekai.DeckUtility.ShowConfirmRemoveSupportDeckMemberDialog);

    B23:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        TailCall(Sekai.DeckUtility.ShowConfirmChangeLeaderDialog);

    B26:
        UnresolvedCall();
    }

    protected virtual ScreenLayerHeader.MenuStateType OnClickMenu()
    {
        // Generated implementations: 2, 76 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        DeckListView.DeckListData.DisabledSaveDeck(/* … */);
        if (w0 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        DeckUtility.ShowNotSavedDeckDialog(/* … */);
        return Result();

    B8:
        CallIndirect(x9);
        return Result();

    B9:
        UnresolvedCall();
    }

    protected override void OnExitStart()
    {
        if (x8 == 0) goto B5;
        TailCall(Unresolved);

    B5:
        UnresolvedCall();
    }

    protected virtual void OnFlick(PointerGestureData gestureData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B12;
        _ = PointerGestureData.IsFlickLeft;
        if (w0 == 0) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        SoundManager.PlaySEOneShot(/* … */);
        if (x0 == 0) goto B12;
        TailCall(Sekai.DeckListEditController.ChangeDeckNext);

    B7:
        _ = PointerGestureData.IsFlickRight;
        if (w0 == 0) goto B11;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        SoundManager.PlaySEOneShot(/* … */);
        if (x0 == 0) goto B12;
        TailCall(Sekai.DeckListEditController.ChangeDeckBack);

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    protected override void OnInitComponent()
    {
        CallIndirect(x9);
        UnresolvedCall();
        // cmp w8, #0
        TailJumpIndirect(x2);
    }

    private void OnLongPressCard(CardDeckCutOutViewDataBase data)
    {
        return;
    }

    protected void OnResetData(CardDeckCutOutViewDataBase memberData)
    {
        if (x0 == 0) goto B4;
        _ = DeckListEditController.CurrentDeckData;
        if (x20 == 0) goto B4;
        if (x0 == 0) goto B4;
        DeckView.DeckData.ResetDeckData(/* … */);
        TailJumpIndirect(x2);

    B4:
        UnresolvedCall();
    }

    private void OnSelectDeck(int deckIndex)
    {
        if (x0 == 0) goto B5;
        _ = DeckListEditController.CurrentDeckData;
        if (x20 == 0) goto B5;
        TotalPowerDataModel.UpdateDeckData(/* … */);
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        TailCall(Sekai.DeckListView.SetTotalPower);

    B5:
        UnresolvedCall();
    }

    private void OnSelectedMemberDefault(CardDeckCutOutViewDataBase data)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 == 0) goto B8;
        TailCall(Sekai.DeckEditCardSelector.Open);

    B8:
        UnresolvedCall();
    }

    protected virtual void OnSwitchMemberSwapCheckBox(bool isOn)
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    public override void OnWillExit()
    {
        if (x0 == 0) goto B2;
        DeckListEditController.ResetState(/* … */);
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);

    B2:
        UnresolvedCall();
    }

    protected virtual void PreOpenHeader()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        ScreenLayerDeckEditBase.ExecuteEditAPI(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    protected virtual void SetCallback()
    {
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B20;
        UnresolvedCall();
        if (w9 == 0) goto B23;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B12;

    B8:
        if (w8 == 0) goto B17;

    B9:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B18;
        goto B20;

    B23:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B12:
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B20;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B20;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);
        if (w8 != 0) goto B9;

    B17:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B20;

    B18:
        ScreenManager.GetLayerComponent<object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B20;
        TailCall(Unresolved);

    B20:
        UnresolvedCall();
    }

    private void SetDeckEditCardSelect(CardDeckCutOutViewDataBase data)
    {
        if (x0 == 0) goto B3;
        DeckEditCardSelector.Close(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.DeckListEditController.OnClickDeckEditCardSelectDecide);

    B3:
        UnresolvedCall();
    }

    protected virtual void SetInteractive(bool interactive)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.DeckListEditController.SetInteractive);

    B5:
        UnresolvedCall();
    }

    private void Setup()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B12;
        DeckListEditController.CreateData(/* … */);
        CallIndirect(x9);
        CallIndirect(x9);
        if (x0 == 0) goto B12;
        DeckListEditController.SetCallback(/* … */);
        CallIndirect(x9);
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B12;
        DeckListEditController.Initialize(/* … */);
        if (w9 == 0) goto B19;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B20;

    B7:
        if (x0 == 0) goto B12;
        DeckEditCardSelector.Initialize(/* … */);
        if (x0 == 0) goto B12;
        TailCall(Sekai.DeckEditCardSelector.CloseImmediate);

    B19:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B7;

    B20:
        return;

    B12:
        UnresolvedCall();
    }

    protected virtual void SetupView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        ScreenLayerDeckEditBase.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B4;
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
    }

    protected virtual void SwapMember(DeckView.DeckData deckData, CardDeckCutOutViewDataBase data, int editMemberIndex)
    {
        return;
    }

    protected virtual void UpdateView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B9;
        DeckListEditController.UpdateView(/* … */);
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B5:
        if (x0 == 0) goto B9;
        TailCall(Sekai.DeckEditCardSelector.Initialize);

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B5;

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    protected DeckView.DeckData get_CurrentDeckData()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.DeckListEditController.get_CurrentDeckData);

    B5:
        UnresolvedCall();
    }

    protected DeckListView.DeckListData get_DeckListData()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    protected DeckListView get_DeckListView()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    protected virtual bool get_IsAvailableCostumeSelection()
    {
        return Result();
    }

    protected bool get_IsMemberSwapMode()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.DeckListEditController.get_IsMemberSwapMode);

    B5:
        UnresolvedCall();
    }

    protected virtual Nullable<LivePlayMode> get_LivePlayMode()
    {
        return Result();
    }

}
