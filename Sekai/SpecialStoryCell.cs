// Sekai.SpecialStoryCell
namespace Sekai;

class SpecialStoryCell
{
    public SpecialStoryCell()
    {
        TailCall(Sekai.UI.ListViewItem..ctor);
    }

    private void OnClick()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>);
    }

    public void Setup(SpecialStoryCell.ViewData viewData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B80;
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

    B80:
        UnresolvedCall();
        if (x21 == 0) goto B42;
        if (x8 == 0) goto B42;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        AssetBundleNames.GetStoryChapterImageName(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B42;
        if (x9 == 0) goto B42;
        if (x0 == 0) goto B42;
        UI.UITextureLoader.Load(/* … */);
        if (x8 == 0) goto B42;
        if (x0 == 0) goto B42;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B42;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x21 == 0) goto B42;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x0 == 0) goto B42;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B42;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B43;
        UnityEngine.GameObject.SetActive(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B44;
        UnresolvedCall();
        System.Enum.ToString(/* … */);
        if (x0 == 0) goto B45;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B46;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B20:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B35;
        if ((w9 & (1UL << 0)) != 0) goto B81;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B25;
        goto B26;

    B81:
        if ((w9 & (1UL << 0)) != 0) goto B26;

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x22 == 0) goto B38;
        if (x0 == 0) goto B39;
        MasterDataManager.GetMasterSpecialStoryEpisode(/* … */);
        if (x0 == 0) goto B20;
        if (x8 == 0) goto B41;
        if (x8 == 0) goto B40;
        // cmp w9, w8
        if (ArmCondition.NE) goto B20;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B20;
        if (x0 == 0) goto B48;
        UnityEngine.GameObject.SetActive(/* … */);

    B35:

    B36:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B47;

    B37:
        return;

    B38:
        UnresolvedCall();
        goto B76;

    B39:
        UnresolvedCall();
        goto B76;

    B40:
        UnresolvedCall();
        goto B76;

    B41:
        UnresolvedCall();
        goto B76;

    B42:
        UnresolvedCall();

    B43:
        UnresolvedCall();
        goto B76;

    B44:
        UnresolvedCall();
        goto B76;

    B45:
        UnresolvedCall();
        goto B76;

    B46:
        UnresolvedCall();
        goto B76;

    B47:
        UnresolvedCall();
        goto B76;

    B48:
        UnresolvedCall();
        goto B76;
        goto B82;
        goto B57;
        goto B57;
        goto B57;
        goto B57;
        goto B57;
        goto B57;
        goto B57;

    B57:
        goto B86;
        goto B82;
        goto B82;
        goto B82;
        goto B82;
        goto B82;
        goto B82;
        goto B82;
        goto B82;

    B82:
        // cmp w19, #1
        if (ArmCondition.NE) goto B85;
        UnresolvedCall();
        UnresolvedCall();
        goto B36;

    B85:
        UnresolvedCall();

    B86:
        // cmp w19, #1
        if (ArmCondition.NE) goto B77;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B75;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B74;
        UnresolvedCall();

    B74:
        CP.LogUtility.LogException(/* … */);
        goto B37;

    B75:
        UnresolvedCall();
        UnresolvedCall();

    B76:
        UnresolvedCall();

    B77:
        UnresolvedCall();
        UnresolvedCall();
    }

    public SpecialStoryCell.ViewData get_Data()
    {
        return Result();
    }

    public bool get_IsLock()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.get_activeSelf);

    B5:
        UnresolvedCall();
    }

    public bool get_IsNew()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.get_activeSelf);

    B5:
        UnresolvedCall();
    }

    public Action<SpecialStoryCell> get_OnClickCell()
    {
        return Result();
    }

    public void set_IsLock(bool value)
    {
        if (x0 == 0) goto B3;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B3:
        UnresolvedCall();
    }

    public void set_IsNew(bool value)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
    }

    public void set_OnClickCell(Action<SpecialStoryCell> value)
    {
        TailCall(Unresolved);
    }

}
