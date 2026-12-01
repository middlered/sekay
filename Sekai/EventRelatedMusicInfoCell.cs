// Sekai.EventRelatedMusicInfoCell
namespace Sekai;

class EventRelatedMusicInfoCell
{
    public EventRelatedMusicInfoCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void LoadJacket()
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

    B2:
        if (w8 == 0) goto B22;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B26;
        MasterDataManager.GetMasterMusicAll(/* … */);
        UnresolvedCall();
        CallConstructor<MasterMusicAllModel>(/* … */);
        if (x22 == 0) goto B14;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        MusicUtility.GetJacketResourceInfo(/* … */);
        _ = MasterMusicAllModel.Music;
        if (x0 == 0) goto B26;
        _ = MasterMusicModel.Title;
        if (x23 == 0) goto B26;
        CallIndirect(x9);
        if (w8 == 0) goto B32;
        if ((w8 & (1UL << 0)) == 0) goto B24;

    B11:
        if (w8 == 0) goto B25;

    B12:
        if (x19 == 0) goto B26;

    B13:
        TailCall(Sekai.UI.UITextureLoader.Load);

    B14:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B27;
        if ((w8 & (1UL << 0)) == 0) goto B28;

    B16:
        if (w8 == 0) goto B29;

    B17:
        if ((w8 & (1UL << 0)) != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        CP.LogUtility.LogError(/* … */);

    B22:
        return;

    B32:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B24:
        UnresolvedCall();
        if (w8 != 0) goto B12;

    B25:
        UnresolvedCall();
        if (x19 != 0) goto B13;

    B26:
        UnresolvedCall();

    B27:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B28:
        UnresolvedCall();
        if (w8 != 0) goto B17;

    B29:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B18;
        goto B19;
    }

    private void OnClickCell()
    {
        if (x8 == 0) goto B5;
        CallIndirect(x9);

    B5:
        return;
    }

    private void OnDisable()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.UITextureLoader.Unload);

    B5:
        UnresolvedCall();
    }

    private void OnEnable()
    {
        TailCall(Sekai.EventRelatedMusicInfoCell.LoadJacket);
    }

    public void Setup(int musicId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        EventRelatedMusicInfoCell.LoadJacket(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B7;
        TailCall(UnityEngine.Events.UnityEvent.AddListener);

    B7:
        UnresolvedCall();
    }

    public void add_CellClicked(Action<int> value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        goto B5;

    B3:

    B4:
        UnresolvedCall();
        // cmp x0, x21
        if (ArmCondition.EQ) goto B8;

    B5:
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B3;
        UnresolvedCall();
        if (x0 != 0) goto B4;
        UnresolvedCall();

    B8:
        return;
    }

    public void remove_CellClicked(Action<int> value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        goto B5;

    B3:

    B4:
        UnresolvedCall();
        // cmp x0, x21
        if (ArmCondition.EQ) goto B8;

    B5:
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B3;
        UnresolvedCall();
        if (x0 != 0) goto B4;
        UnresolvedCall();

    B8:
        return;
    }

}
