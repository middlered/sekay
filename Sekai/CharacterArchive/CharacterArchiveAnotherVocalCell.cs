// Sekai.CharacterArchive.CharacterArchiveAnotherVocalCell
namespace Sekai.CharacterArchive;

class CharacterArchiveAnotherVocalCell
{
    public CharacterArchiveAnotherVocalCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void OnClick()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x3);

    B2:
        return;
    }

    private void OnDownloadFinish(AssetManager.BundleElement el)
    {
        // Generated implementations: 1, 12 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x20 == 0) goto B11;
        if (x0 == 0) goto B11;
        if (x1 == 0) goto B10;
        // cmp x9, x8
        if (ArmCondition.NE) goto B12;

    B10:
        UnityEngine.UI.RawImage.set_texture(/* … */);
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        TailCall(DG.Tweening.TweenSettingsExtensions.OnComplete<object>);

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
    }

    public void Setup(CharacterArchiveAnotherVocalCell.ViewData viewData)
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

    B2:
        if (x0 == 0) goto B53;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x21 == 0) goto B53;
        CallIndirect(x9);
        if ((w8 & (1UL << 0)) != 0) goto B10;
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B53;
        AssetManager.AbortDownload(/* … */);

    B10:
        if (x19 == 0) goto B38;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x24 == 0) goto B53;
        AssetManager.LoadAssetBundleAndDownload(/* … */);
        CP.GameObjectUtility.DestroyInTransform(/* … */);
        if (x0 == 0) goto B53;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x22 == 0) goto B53;
        // cmp w8, #1
        if (ArmCondition.LT) goto B26;
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if (x0 == 0) goto B53;
        UIPartsCharacterIcon.Setup(/* … */);
        // cmp w8, #1
        if (ArmCondition.LE) goto B26;
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if (x0 == 0) goto B53;
        UIPartsCharacterIcon.Setup(/* … */);
        // cmp w8, #3
        if (ArmCondition.LT) goto B26;
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if (x0 == 0) goto B53;
        UIPartsCharacterIcon.Setup(/* … */);
        // cmp w8, #4
        if (ArmCondition.LT) goto B26;
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if (x0 == 0) goto B53;
        UIPartsCharacterIcon.Setup(/* … */);
        // cmp w8, #5
        if (ArmCondition.LT) goto B26;
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if (x0 == 0) goto B53;
        UIPartsCharacterIcon.Setup(/* … */);
        if (x0 == 0) goto B53;
        UnityEngine.GameObject.SetActive(/* … */);

    B26:
        if (x8 == 0) goto B53;
        if (x0 == 0) goto B53;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B53;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x21 == 0) goto B53;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 == 0) goto B53;
        if (x8 == 0) goto B53;
        if (x0 == 0) goto B53;
        CallIndirect(x9);
        if (x0 == 0) goto B53;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B53;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B39;
        // cmp x9, x8
        if (x0 != 0) goto B40;
        goto B53;

    B38:
        return;

    B39:
        if (x0 == 0) goto B53;

    B40:
        CallIndirect(x9);
        if (x21 == 0) goto B53;
        _ = UnityEngine.RectTransform.sizeDelta;
        // fcmp s8, s0
        if (ArmCondition.LE) goto B51;
        if (w8 != 0) goto B44;
        UnresolvedCall();

    B44:
        WordingManager.Get(/* … */);
        System.String.Concat(/* … */);
        if (x0 == 0) goto B53;

    B56:
        if ((w23 & (1UL << 31)) != 0) goto B51;
        if (x22 == 0) goto B53;
        System.String.Remove(/* … */);
        if (x0 == 0) goto B53;
        CallIndirect(x9);
        if (x0 == 0) goto B53;
        CallIndirect(x9);
        _ = UnityEngine.RectTransform.sizeDelta;
        // fcmp s8, s0
        if (ArmCondition.HI) goto B56;

    B51:
        if (x0 == 0) goto B53;
        // cmp w8, #0
        TailCall(UnityEngine.GameObject.SetActive);

    B53:
        UnresolvedCall();
    }

    public CustomBookButton get_Button()
    {
        return Result();
    }

    public bool get_LoadFinished()
    {
        return Result();
    }

    private void set_LoadFinished(bool value)
    {
        return;
    }

}
