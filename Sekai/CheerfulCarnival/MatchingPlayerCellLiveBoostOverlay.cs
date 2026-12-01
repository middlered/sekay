// Sekai.CheerfulCarnival.MatchingPlayerCellLiveBoostOverlay
namespace Sekai.CheerfulCarnival;

class MatchingPlayerCellLiveBoostOverlay
{
    public MatchingPlayerCellLiveBoostOverlay()
    {
        TailCall(Sekai.CheerfulCarnival.MultilivePlayerCellOverlay..ctor);
    }

    public void DeleteMasterCache()
    {
        TailCall(Unresolved);
    }

    private void EmitPresentEffect()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B9;
        _ = UnityEngine.Transform.parent;
        CP.GameObjectUtility.Instantiate(/* … */);
        if (x0 == 0) goto B10;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        if (x0 == 0) goto B11;
        CP.DestroyAtTime.Setup(/* … */);
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B12;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B13;
        _ = UnityEngine.Transform.position;
        if (x20 == 0) goto B14;
        UnityEngine.Transform.set_position(/* … */);
        return;

    B9:
        UnresolvedCall();
        goto B30;

    B10:
        UnresolvedCall();
        goto B30;

    B11:
        UnresolvedCall();
        goto B30;

    B12:
        UnresolvedCall();
        goto B30;

    B13:
        UnresolvedCall();
        goto B30;

    B14:
        UnresolvedCall();
        goto B30;
        goto B24;
        goto B24;
        goto B24;
        goto B24;
        goto B24;
        goto B24;
        goto B24;
        goto B24;
        goto B24;

    B24:
        // cmp w1, #1
        if (ArmCondition.NE) goto B31;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B29;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        TailCall(CP.LogUtility.LogException);

    B29:
        UnresolvedCall();
        UnresolvedCall();

    B30:
        UnresolvedCall();

    B31:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Hide()
    {
        CheerfulCarnival.MatchingPlayerCellLiveBoostOverlay.SetActive(/* … */);
        if (x0 == 0) goto B2;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);

    B2:
        UnresolvedCall();
    }

    public override void Initialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();

    B9:
        CheerfulCarnival.MultilivePlayerCellOverlay.Initialize(/* … */);
        CheerfulCarnival.MatchingPlayerCellLiveBoostOverlay.SetActive(/* … */);
        if (x0 == 0) goto B8;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B8;
        TailCall(UnityEngine.Events.UnityEvent.AddListener);

    B8:
        UnresolvedCall();
    }

    private void OnClickPresentButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        CallIndirect(x9);

    B4:
        if (x0 == 0) goto B7;
        UnityEngine.GameObject.SetActive(/* … */);
        CheerfulCarnival.MatchingPlayerCellLiveBoostOverlay.EmitPresentEffect(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        TailCall(Sekai.SoundManager.PlaySEOneShot);

    B7:
        UnresolvedCall();
    }

    public void ResetView()
    {
        CheerfulCarnival.MatchingPlayerCellLiveBoostOverlay.SetActive(/* … */);
        if (x0 == 0) goto B2;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);

    B2:
        UnresolvedCall();
    }

    private void SetActive(bool isActive)
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B7;
        UnityEngine.GameObject.SetActive(/* … */);
        if ((w20 & (1UL << 0)) == 0) goto B3;
        return;

    B3:
        if (x0 == 0) goto B7;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B7;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B7;
        TailCall(UnityEngine.GameObject.SetActive);

    B7:
        UnresolvedCall();
    }

    public override void Setup(string userId)
    {
        CheerfulCarnival.MultilivePlayerCellOverlay.Setup(/* … */);
        CheerfulCarnival.MatchingPlayerCellLiveBoostOverlay.SetActive(/* … */);
        if (x0 == 0) goto B2;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);

    B2:
        UnresolvedCall();
    }

    public void Show()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        UnityEngine.GameObject.SetActive(/* … */);
        TailCall(Sekai.CheerfulCarnival.MatchingPlayerCellLiveBoostOverlay.UpdateView);

    B2:
        UnresolvedCall();
    }

    public void Show(int liveBonus, int receiveCount)
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        UnityEngine.GameObject.SetActive(/* … */);
        TailCall(Sekai.CheerfulCarnival.MatchingPlayerCellLiveBoostOverlay.UpdateView);

    B2:
        UnresolvedCall();
    }

    public void ShowPresentButton(MasterBoostPresent masterBoostPresent, Action<string, MasterBoostPresent> presentCallback)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        CheerfulCarnival.MatchingPlayerCellLiveBoostOverlay.UpdateView(/* … */);
        if (x8 == 0) goto B5;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x20 == 0) goto B7;
        CallIndirect(x9);

    B5:
        if (x0 == 0) goto B7;
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

    public void UpdateView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B36;
        if (x8 == 0) goto B36;
        if (x8 == 0) goto B36;
        System.Int64.ToString(/* … */);
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B7;
        goto B12;

    B7:
        if (x8 == 0) goto B12;
        if ((w8 & (1UL << 0)) != 0) goto B12;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B36;
        MasterDataManager.GetMasterConfigToInt(/* … */);
        // cmp w8, w0
        if (ArmCondition.LT) goto B12;

    B12:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B36;
        MasterDataManager.GetMasterConfigToInt(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x22 == 0) goto B36;
        CallIndirect(x9);
        // cmp w8, w21
        if (ArmCondition.GE) goto B42;
        if ((w8 & (1UL << 0)) == 0) goto B44;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B36;
        _ = UnityEngine.GameObject.activeSelf;
        if (x21 != 0) goto B45;
        goto B36;

    B42:
        if (x0 != 0) goto B45;
        goto B36;

    B44:
        if (x0 == 0) goto B36;

    B45:
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B36;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B36;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B49;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B36;
        _ = UnityEngine.GameObject.activeSelf;
        goto B50;

    B49:

    B50:
        if (x21 == 0) goto B36;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B53;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B36;
        _ = UnityEngine.GameObject.activeSelf;
        goto B54;

    B53:

    B54:
        if (x21 == 0) goto B36;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B36;
        UIPartsBalloon.set_Enable(/* … */);
        return;

    B36:
        UnresolvedCall();
    }

    public void UpdateView(int liveBonus, int receiveCount)
    {
        TailCall(Sekai.CheerfulCarnival.MatchingPlayerCellLiveBoostOverlay.UpdateView);
    }

    public bool get_EnablePresent()
    {
        return Result();
    }

    public bool get_IsPresentLimit()
    {
        return Result();
    }

    public MasterBoostPresent get_MasterBoostPresent()
    {
        return Result();
    }

    public Action<string, MasterBoostPresent> get_OnExecutePresent()
    {
        return Result();
    }

    private void set_EnablePresent(bool value)
    {
        return;
    }

    private void set_IsPresentLimit(bool value)
    {
        return;
    }

    protected void set_MasterBoostPresent(MasterBoostPresent value)
    {
        TailCall(Unresolved);
    }

    protected void set_OnExecutePresent(Action<string, MasterBoostPresent> value)
    {
        TailCall(Unresolved);
    }

}
