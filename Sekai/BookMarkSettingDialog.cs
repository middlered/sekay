// Sekai.BookMarkSettingDialog
namespace Sekai;

class BookMarkSettingDialog
{
    public BookMarkSettingDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    public void Setup(Action<string, BookmarkNameEditStatusType> onTapCreateBookMark, Action onTapBookMarkListButton, string scenarioText, bool enabledCreateBookMark)
    {
        // Generated implementations: 3, 564 bytes total.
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
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B13;
        System.String.Replace(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B13;
        // cmp w8, #0x15
        if (ArmCondition.LT) goto B9;
        System.String.Remove(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        WordingManager.Get(/* … */);
        System.String.Concat(/* … */);
        UnresolvedCall();

    B9:
        if (x0 == 0) goto B13;
        EditBookMarkNameView.Setup(/* … */);
        if (x0 == 0) goto B13;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B13;
        UnityEngine.Behaviour.set_enabled(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B13:
        UnresolvedCall();
    }

    public override bool get_EnableBlur()
    {
        return Result();
    }

}
