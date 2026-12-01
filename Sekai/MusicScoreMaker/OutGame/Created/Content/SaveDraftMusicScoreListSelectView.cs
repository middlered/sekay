// Sekai.MusicScoreMaker.OutGame.Created.Content.SaveDraftMusicScoreListSelectView
namespace Sekai.MusicScoreMaker.OutGame.Created.Content;

class SaveDraftMusicScoreListSelectView
{
    public SaveDraftMusicScoreListSelectView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.Content.ContentViewBase<object>..ctor);
    }

    public override void Dispose()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Extensions.ButtonExtensions.RemoveAllListeners(/* … */);
        Extensions.ButtonExtensions.RemoveAllListeners(/* … */);
        Extensions.ButtonExtensions.RemoveAllListeners(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B4;
        UnresolvedCall();
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.Content.ContentViewBase<object>.Dispose);

    B4:
        UnresolvedCall();
    }

    private void OnCreateCell(ListViewItem cell, int index)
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
        if (x20 == 0) goto B4;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B17;

    B4:
        if (x8 == 0) goto B13;
        if ((w8 & (1UL << 0)) == 0) goto B14;

    B6:
        if (w8 == 0) goto B15;

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B8:
        UnresolvedCall();

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:

    B12:
        TailCall(CP.LogUtility.LogError);

    B13:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B14:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B8;
        goto B9;

    B17:
        if (x8 == 0) goto B48;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B25;
        if (x8 == 0) goto B38;
        if ((w8 & (1UL << 0)) == 0) goto B39;

    B21:
        if (w8 == 0) goto B40;

    B22:
        if ((w8 & (1UL << 0)) == 0) goto B41;

    B23:
        if (w8 == 0) goto B42;

    B24:
        goto B12;

    B25:
        if ((w21 & (1UL << 31)) != 0) goto B30;
        if (x8 == 0) goto B48;
        if (x8 == 0) goto B48;
        // cmp w9, w21
        if (ArmCondition.LE) goto B30;
        MusicScoreMaker.Outgame.SaveDraftMusicScoreSlotCell.Initialize(/* … */);
        TailCall(Sekai.MusicScoreMaker.Outgame.SaveDraftMusicScoreSlotCell.Refresh);

    B30:
        UnresolvedCall();
        if (x8 == 0) goto B48;
        if (x8 == 0) goto B48;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B43;
        if ((w8 & (1UL << 0)) == 0) goto B44;

    B34:
        if (w8 == 0) goto B45;

    B35:
        if ((w8 & (1UL << 0)) == 0) goto B46;

    B36:
        if (w8 == 0) goto B47;

    B37:
        CP.LogUtility.LogError(/* … */);
        return;

    B38:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B21;

    B39:
        UnresolvedCall();
        if (w8 != 0) goto B22;

    B40:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B23;

    B41:
        UnresolvedCall();
        if (w8 != 0) goto B24;

    B42:
        UnresolvedCall();
        goto B24;

    B43:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B34;

    B44:
        UnresolvedCall();
        if (w8 != 0) goto B35;

    B45:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B36;

    B46:
        UnresolvedCall();
        if (w8 != 0) goto B37;

    B47:
        UnresolvedCall();
        goto B37;

    B48:
        UnresolvedCall();
    }

    public void Refresh()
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
        MusicScoreMaker.OutGame.Created.Content.SaveDraftMusicScoreListSelectView.RefreshButton(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B31;
        _ = MusicScoreMaker.OutGame.Created.Content.SaveDraftMusicScoreListSelectViewData.SavedCount;
        UnresolvedCall();
        if (x21 == 0) goto B31;
        if (x0 == 0) goto B6;
        UnresolvedCall();
        if (x0 == 0) goto B33;

    B6:
        if (w8 == 0) goto B32;
        UnresolvedCall();
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        if (x0 == 0) goto B11;
        UnresolvedCall();
        if (x0 == 0) goto B33;

    B11:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B32;
        UnresolvedCall();
        if (x20 == 0) goto B31;
        UI.CustomTextMesh.SetWordingText(/* … */);
        if (x8 == 0) goto B31;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B23;
        if (x8 == 0) goto B27;
        if ((w8 & (1UL << 0)) == 0) goto B28;

    B17:
        if (w8 == 0) goto B29;

    B18:
        if ((w8 & (1UL << 0)) != 0) goto B20;

    B19:
        UnresolvedCall();

    B20:
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        CP.LogUtility.LogError(/* … */);
        return;

    B23:
        if (x8 == 0) goto B31;
        if (x8 == 0) goto B31;
        if (x0 == 0) goto B31;
        UI.ListView.CreateViewItem(/* … */);
        return;

    B27:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B28:
        UnresolvedCall();
        if (w8 != 0) goto B18;

    B29:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B19;
        goto B20;

    B31:
        UnresolvedCall();

    B32:
        UnresolvedCall();

    B33:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void RefreshButton()
    {
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        UI.CustomButton.SetActive(/* … */);
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        TailCall(Sekai.UI.CustomButton.SetActive);

    B11:
        UnresolvedCall();
    }

    public void RefreshSlotSelected()
    {
        // Generated implementations: 1, 108 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        if (x21 == 0) goto B7;

    B3:
        if (x20 == 0) goto B10;

    B4:
        UI.ListView.OnExcuteAllCell(/* … */);
        TailCall(Sekai.MusicScoreMaker.OutGame.Created.Content.SaveDraftMusicScoreListSelectView.RefreshButton);

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        if (x21 != 0) goto B3;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x20 != 0) goto B4;

    B10:
        UnresolvedCall();
    }

    public void Setup(Action<int> onSelectedSlot, Action onSave, Action onDelete, Action onLoad)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B4;
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
    }

}
