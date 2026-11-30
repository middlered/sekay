// Sekai.StoryFavoriteCommentSettingDialog
namespace Sekai;

class StoryFavoriteCommentSettingDialog
{
    public StoryFavoriteCommentSettingDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    public static StoryFavoriteCommentSettingDialog Create(Action onClickOK)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;

    B3:
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        return Result();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public ValueTuple<string, bool> GetCommentData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    private void OnEndEdit(string text)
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
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B38;
        // cmp w8, #1
        if (x21 == 0) goto B17;
        if (ArmCondition.LT) goto B23;
        goto B9;

    B6:

    B7:
        UnresolvedCall();

    B8:
        // cmp w22, w8
        if (ArmCondition.GE) goto B22;

    B9:
        _ = System.String.Chars;
        if (x8 == 0) goto B38;
        // cmp w25, w8
        if (ArmCondition.GE) goto B8;
        // cmp w24, #0x31
        if (ArmCondition.GT) goto B8;
        // cmp w0, #0xa
        if (ArmCondition.EQ) goto B6;
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        System.Char.ToString(/* … */);
        _ = System.Environment.NewLine;
        System.String.op_Equality(/* … */);
        if (w0 != 0) goto B6;
        goto B7;

    B17:
        if (ArmCondition.LT) goto B38;

    B19:
        _ = System.String.Chars;
        if (x8 == 0) goto B38;
        // cmp w8, #1
        if (ArmCondition.GE) goto B34;
        // cmp w22, w8
        if (ArmCondition.LT) goto B19;

    B22:
        if (x21 == 0) goto B38;

    B23:
        // cmp w8, #1
        if (ArmCondition.LT) goto B27;

    B25:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp w8, #0xa
        if (ArmCondition.NE) goto B27;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveAt(/* … */);
        // cmp w8, #1
        if (ArmCondition.GE) goto B25;

    B27:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        System.String.CreateString(/* … */);
        if (x0 == 0) goto B38;
        TMPro.TMP_InputField.set_text(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B30;
        goto B32;

    B30:
        if (x0 == 0) goto B38;
        StoryFavorite.StoryFavoriteCommentInputField.IsValidTextAreaHeight(/* … */);

    B32:
        if (x20 == 0) goto B38;
        UnityEngine.Behaviour.set_enabled(/* … */);
        return;

    B34:
        // cmp w0, #0xa
        if (ArmCondition.EQ) goto B38;
        if (w8 != 0) goto B37;
        UnresolvedCall();

    B37:
        System.Char.ToString(/* … */);
        _ = System.Environment.NewLine;
        System.String.op_Equality(/* … */);

    B38:
        UnresolvedCall();
    }

    public void ResetVerticalNormalizedPosition()
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.UI.ScrollRect.set_verticalNormalizedPosition);

    B2:
        UnresolvedCall();
    }

    public void Setup(StoryFavoriteCommentSettingDialog.ViewData viewData)
    {
        // Generated implementations: 3, 188 bytes total.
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
        if (x0 == 0) goto B18;
        UnityEngine.UI.Selectable.set_interactable(/* … */);
        if (x20 == 0) goto B18;
        if (x0 == 0) goto B18;
        StoryFavorite.StoryFavoriteListCell.Setup(/* … */);
        if (x0 == 0) goto B18;
        StoryFavorite.StoryFavoriteListCell.HideOptions(/* … */);
        if (x0 == 0) goto B18;
        // cmp w8, #0
        UI.CustomIndexToggleGroup.SetSelectedIndexWithoutNotify(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B18;
        UnresolvedCall();
        if (x0 == 0) goto B18;
        TMPro.TMP_InputField.SetTextWithoutNotify(/* … */);
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B18;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B18;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B18;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B18;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B18:
        UnresolvedCall();
    }

    private bool ValidateComment(string comment)
    {
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B2;
        return Result();

    B2:
        if (x0 == 0) goto B4;
        TailCall(Sekai.StoryFavorite.StoryFavoriteCommentInputField.IsValidTextAreaHeight);

    B4:
        UnresolvedCall();
    }

    public string get_Comment()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public bool get_IsSpoiler()
    {
        return Result();
    }

    private void set_IsSpoiler(bool value)
    {
        return;
    }

}
