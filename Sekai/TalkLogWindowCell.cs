// Sekai.TalkLogWindowCell
namespace Sekai;

class TalkLogWindowCell
{
    public TalkLogWindowCell()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(Sekai.UI.ListViewItem..ctor);
    }

    private void OnClickVoiceButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w21 == 0) goto B5;
        if (x0 == 0) goto B9;
        SoundManager.StopVoiceAll(/* … */);
        TailCall(Sekai.TalkLogWindowCell.UpdateVoiceIcon);

    B5:
        if (x0 == 0) goto B9;
        SoundManager.StopVoiceAll(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B9;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B9;
        SoundManager.PlayVoice(/* … */);
        TailCall(Sekai.TalkLogWindowCell.UpdateVoiceIcon);

    B9:
        UnresolvedCall();
    }

    private void OnFinishVoice()
    {
        TailCall(Sekai.TalkLogWindowCell.UpdateVoiceIcon);
    }

    public void Setup(TalkLogWindowCell.ViewData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x20 == 0) goto B28;
        if (x0 == 0) goto B28;
        CallIndirect(x9);
        if (x0 == 0) goto B28;
        CallIndirect(x9);
        if (x0 == 0) goto B28;
        CallIndirect(x9);
        if (x21 == 0) goto B28;
        CallIndirect(x9);
        if (x0 == 0) goto B28;
        CallIndirect(x9);
        if (x21 == 0) goto B28;
        CallIndirect(x9);
        if (x0 == 0) goto B28;
        UIPartsCharacterIcon.Setup(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B14;
        if (x0 == 0) goto B28;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B28;
        goto B17;

    B14:
        if (x0 == 0) goto B28;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B28;

    B17:
        UnityEngine.GameObject.SetActive(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B21;
        if (x0 == 0) goto B28;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B28;
        UnityEngine.GameObject.SetActive(/* … */);
        TailCall(Sekai.TalkLogWindowCell.UpdateVoiceIcon);

    B21:
        if (x0 == 0) goto B28;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B28;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B28;
        if (x0 == 0) goto B28;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B28;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B28;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        TailCall(Sekai.TalkLogWindowCell.UpdateVoiceIcon);

    B28:
        UnresolvedCall();
    }

    private void UpdateBodyOutlineText()
    {
        if (x0 == 0) goto B3;
        CallIndirect(x9);
        if (x19 == 0) goto B3;
        TailJumpIndirect(x3);

    B3:
        UnresolvedCall();
    }

    private void UpdateNameOutlineText()
    {
        if (x0 == 0) goto B3;
        CallIndirect(x9);
        if (x19 == 0) goto B3;
        TailJumpIndirect(x3);

    B3:
        UnresolvedCall();
    }

    public void UpdateView()
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.UIPartsCharacterIcon.Setup);

    B3:
        UnresolvedCall();
    }

    private void UpdateVoiceIcon()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B6:
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B8:
        return;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B10:
        if (w8 == 0) goto B16;
        if (x0 == 0) goto B21;
        _ = UnityEngine.GameObject.gameObject;
        if (x0 == 0) goto B21;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B21;
        _ = UnityEngine.GameObject.gameObject;
        if (x0 == 0) goto B21;
        TailCall(UnityEngine.GameObject.SetActive);

    B16:
        if (x0 == 0) goto B21;
        _ = UnityEngine.GameObject.gameObject;
        if (x0 == 0) goto B21;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B21;
        _ = UnityEngine.GameObject.gameObject;
        if (x0 == 0) goto B21;
        TailCall(UnityEngine.GameObject.SetActive);

    B21:
        UnresolvedCall();
    }

}
