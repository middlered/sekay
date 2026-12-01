// Sekai.UnitStoryCell
namespace Sekai;

class UnitStoryCell
{
    public UnitStoryCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void OnClick()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>);
    }

    public void Setup(UnitStoryCell.ViewData viewData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B35;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B35:
        UnresolvedCall();
        if (x21 == 0) goto B21;
        if (x8 == 0) goto B21;
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        if (w9 != 0) goto B38;
        UnresolvedCall();

    B38:
        AssetBundleNames.GetStoryChapterImageName(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B21;
        if (x9 == 0) goto B21;
        if (x0 == 0) goto B21;
        UI.UITextureLoader.Load(/* … */);
        if (x8 == 0) goto B21;
        if (x0 == 0) goto B21;
        MasterUnitStoryChapter.GetUnitStoryEpisodeGroupId(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        MasterDataManager.GetMasterUnitStoryEpisodeGroup(/* … */);
        if (x0 == 0) goto B21;
        _ = MasterUnitStoryEpisodeGroup.UnitType;
        if (x0 == 0) goto B21;
        CallIndirect(x9);
        if (x8 == 0) goto B21;
        if (x0 == 0) goto B21;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B21;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B21;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 == 0) goto B22;
        StoryUtility.HasNewEpisodeIn(/* … */);
        if (x19 == 0) goto B23;
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
        goto B31;

    B23:
        UnresolvedCall();
        goto B31;
        goto B25;

    B25:
        // cmp w1, #1
        if (ArmCondition.NE) goto B32;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B30;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        TailCall(CP.LogUtility.LogException);

    B30:
        UnresolvedCall();
        UnresolvedCall();

    B31:
        UnresolvedCall();

    B32:
        UnresolvedCall();
        UnresolvedCall();
    }

    public UnitStoryCell.ViewData get_Data()
    {
        return Result();
    }

    public Action<UnitStoryCell> get_OnClickCell()
    {
        return Result();
    }

    public void set_OnClickCell(Action<UnitStoryCell> value)
    {
        TailCall(Unresolved);
    }

}
