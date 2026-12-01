// Sekai.DefaultMusicSelectDialog
namespace Sekai;

class DefaultMusicSelectDialog
{
    public DefaultMusicSelectDialog()
    {
        TailCall(Sekai.Common1ButtonDialog..ctor);
    }

    public override void Close()
    {
        CallIndirect(x9);
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B2;
        TailCall(Sekai.ApplicationLocalSettings.SaveToStorage);

    B2:
        UnresolvedCall();
    }

    private void OnClickOriginalButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        _ = UnityEngine.Component.transform;
        DefaultMusicSelectDialog.SetCheckMark(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        TailCall(AdjustManager.TrackEvent);

    B5:
        UnresolvedCall();
    }

    private void OnClickSekaiButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        _ = UnityEngine.Component.transform;
        DefaultMusicSelectDialog.SetCheckMark(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        TailCall(AdjustManager.TrackEvent);

    B5:
        UnresolvedCall();
    }

    public override void Open()
    {
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B13:
        Common1ButtonDialog.Open(/* … */);
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B11;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B11;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B11;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B11;
        TailCall(UnityEngine.Events.UnityEvent.AddListener);

    B11:
        UnresolvedCall();
    }

    private void SaveLocalStrage()
    {
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B2;
        TailCall(Sekai.ApplicationLocalSettings.SaveToStorage);

    B2:
        UnresolvedCall();
    }

    private void SetCheckMark(Transform parent)
    {
        if (x0 == 0) goto B11;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B11;
        _ = UnityEngine.Transform.localPosition;
        if (x0 == 0) goto B11;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B11;
        UnityEngine.Transform.SetParent(/* … */);
        if (x0 == 0) goto B11;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B11;
        UnityEngine.Transform.set_localPosition(/* … */);
        if (x0 == 0) goto B11;
        _ = UnityEngine.GameObject.transform;
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        if (x0 == 0) goto B11;
        TailCall(UnityEngine.Transform.set_localScale);

    B11:
        UnresolvedCall();
    }

}
