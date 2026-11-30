// Sekai.LotteryGame.SelectOmikujiRarityButton
namespace Sekai.LotteryGame;

class SelectOmikujiRarityButton
{
    public SelectOmikujiRarityButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        CallConstructor<UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void OnDisable()
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.Events.UnityEventBase.RemoveAllListeners);

    B3:
        UnresolvedCall();
    }

    private void OnEnable()
    {
        // Generated implementations: 1, 88 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B5;
        TailCall(UnityEngine.Events.UnityEvent.AddListener);

    B5:
        UnresolvedCall();
    }

    public void Refresh(MasterOmikuji masterData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x20 == 0) goto B6;
        if (x0 == 0) goto B6;
        System.String.ToUpper(/* … */);
        System.String.Concat(/* … */);
        if (x19 == 0) goto B6;
        TailCall(Sekai.UI.CustomTextMesh.SetWordingText);

    B6:
        UnresolvedCall();
    }

    public SelectOmikujiRarityButton.ClickEvent get_OnClick()
    {
        return Result();
    }

    private void set_OnClick(SelectOmikujiRarityButton.ClickEvent value)
    {
        TailCall(Unresolved);
    }

}
