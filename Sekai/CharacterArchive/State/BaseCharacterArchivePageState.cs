// Sekai.CharacterArchive.State.BaseCharacterArchivePageState
namespace Sekai.CharacterArchive.State;

class BaseCharacterArchivePageState
{
    protected BaseCharacterArchivePageState(ScreenLayerCharacterArchive owner, Action<bool> setActiveInfoButton)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);
    }

    protected void ClearRefreshCoroutine()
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

    B2:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B19;
        if (x0 == 0) goto B24;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Keys;
        if (x0 == 0) goto B24;
        System.Collections.Generic.Dictionary.KeyCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B6:
        System.Collections.Generic.Dictionary.KeyCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;
        if ((w9 & (1UL << 0)) != 0) goto B34;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B34:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B21;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x20 == 0) goto B22;
        UnityEngine.MonoBehaviour.StopCoroutine(/* … */);
        if (x0 == 0) goto B20;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        goto B6;

    B16:
        System.Collections.Generic.Dictionary.KeyCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B17:
        if (x0 == 0) goto B24;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);

    B19:
        return;

    B20:
        UnresolvedCall();
        goto B23;

    B21:
        UnresolvedCall();
        goto B23;

    B22:
        UnresolvedCall();

    B23:

    B24:
        UnresolvedCall();
        goto B30;
        goto B30;
        goto B30;
        goto B30;
        goto B30;
        goto B30;

    B30:
        // cmp w1, #1
        if (ArmCondition.NE) goto B33;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.KeyCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B17;
        UnresolvedCall();

    B33:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    protected void DisposeAsset(string assetBundleName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        AssetManager.Exists(/* … */);
        if (w0 == 0) goto B6;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        TailCall(Sekai.AssetManager.Dispose);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    private string GetFilterDataKey(ScreenLayerCharacterArchive.PageType pageType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w20, #9
        if (ArmCondition.HI) goto B15;
        // tst w8, w9
        if (ArmCondition.EQ) goto B6;

    B4:
        System.Enum.ToString(/* … */);
        if (x0 == 0) goto B33;

    B5:
        _ = CharacterArchive.ScreenLayerCharacterArchive.CharacterId;
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        return Result();

    B6:
        // cmp w20, #5
        if (ArmCondition.NE) goto B23;
        if (x8 == 0) goto B25;
        if ((w8 & (1UL << 0)) == 0) goto B26;

    B9:
        if (w8 == 0) goto B27;

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B23:
        System.Enum.ToString(/* … */);
        if (x0 != 0) goto B5;

    B33:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B29;
        if ((w8 & (1UL << 0)) == 0) goto B30;

    B17:
        if (w8 == 0) goto B31;

    B18:
        if ((w8 & (1UL << 0)) != 0) goto B20;

    B19:
        UnresolvedCall();

    B20:
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        CP.LogUtility.LogError(/* … */);
        goto B4;

    B25:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B26:
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B27:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B29:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B30:
        UnresolvedCall();
        if (w8 != 0) goto B18;

    B31:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B19;
        goto B20;
    }

    protected CharacterArchiveSortFilterData LoadLocalData(ScreenLayerCharacterArchive.PageType pageType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B53;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B53:
        CharacterArchive.State.BaseCharacterArchivePageState.GetFilterDataKey(/* … */);
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B46;
        if (x0 != 0) goto B5;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B46;

    B5:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();
        CallConstructor<CharacterArchive.CharacterArchiveSortFilterData>(/* … */);
        if (x8 == 0) goto B12;
        if ((w8 & (1UL << 0)) == 0) goto B13;

    B8:
        if (w8 == 0) goto B14;

    B9:
        if ((w8 & (1UL << 0)) == 0) goto B15;

    B10:
        if (x22 != 0) goto B16;
        goto B46;

    B12:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B13:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B15:
        UnresolvedCall();
        if (x22 == 0) goto B46;

    B16:
        UnresolvedCall();
        if (x8 == 0) goto B33;
        if ((w8 & (1UL << 0)) == 0) goto B34;

    B18:
        if (w8 == 0) goto B35;

    B19:
        if ((w8 & (1UL << 0)) != 0) goto B21;

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
        if (x21 == 0) goto B46;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);

    B23:
        if (x0 == 0) goto B46;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x19 == 0) goto B41;
        if (x8 != 0) goto B32;
        if (x8 == 0) goto B37;
        if ((w8 & (1UL << 0)) == 0) goto B38;

    B28:
        if (w8 == 0) goto B39;

    B29:
        if ((w8 & (1UL << 0)) != 0) goto B31;

    B30:
        UnresolvedCall();

    B31:
        UnresolvedCall();

    B32:
        return Result();

    B33:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B18;

    B34:
        UnresolvedCall();
        if (w8 != 0) goto B19;

    B35:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B20;
        goto B21;

    B37:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B28;

    B38:
        UnresolvedCall();
        if (w8 != 0) goto B29;

    B39:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B30;
        goto B31;

    B41:
        if (x8 == 0) goto B47;
        if ((w8 & (1UL << 0)) == 0) goto B48;

    B43:
        if (w8 == 0) goto B49;

    B44:
        if ((w8 & (1UL << 0)) != 0) goto B46;

    B45:
        UnresolvedCall();

    B46:
        UnresolvedCall();

    B47:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B43;

    B48:
        UnresolvedCall();
        if (w8 != 0) goto B44;

    B49:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B45;
        goto B46;
    }

    public virtual void OnExit()
    {
        TailCall(Sekai.CharacterArchive.State.BaseCharacterArchivePageState.ClearRefreshCoroutine);
    }

    protected void SaveLocalData(CharacterArchiveSortFilterData setting, ScreenLayerCharacterArchive.PageType pageType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B5;
        CharacterArchive.State.BaseCharacterArchivePageState.GetFilterDataKey(/* … */);
        if (x23 == 0) goto B5;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        TailCall(Sekai.ApplicationLocalSettings.SaveToStorage);

    B5:
        UnresolvedCall();
    }

    protected void SetRefreshCoroutine(CharacterArchivePageBase page, IEnumerator enumerator)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B10;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B9;
        if (x21 == 0) goto B10;
        UnityEngine.Object.GetInstanceID(/* … */);
        CharacterArchive.State.BaseCharacterArchivePageState.StopRefreshCoroutine(/* … */);
        UnityEngine.Object.GetInstanceID(/* … */);
        if (x22 == 0) goto B10;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B10;
        UnityEngine.MonoBehaviour.StartCoroutine(/* … */);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    private void StopRefreshCoroutine(CharacterArchivePageBase page)
    {
        if (x1 == 0) goto B2;
        UnityEngine.Object.GetInstanceID(/* … */);
        TailCall(Sekai.CharacterArchive.State.BaseCharacterArchivePageState.StopRefreshCoroutine);

    B2:
        UnresolvedCall();
    }

    public void StopRefreshCoroutine(int pageInstanceId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B10;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Keys;
        System.Linq.Enumerable.Contains<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B9;
        if (x0 == 0) goto B10;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x21 == 0) goto B10;
        UnityEngine.MonoBehaviour.StopCoroutine(/* … */);
        if (x0 == 0) goto B10;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x0 == 0) goto B10;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

}
