// Sekai.Mysekai.ActionSelectorVisibility
namespace Sekai.Mysekai;

class ActionSelectorVisibility
{
    static ActionSelectorVisibility()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public ActionSelectorVisibility(bool isShowSelector, bool isShowDeleteButton, bool isShowRotation, bool isEnableDeleteButton, bool isEnableRotation, bool isEnableDecideButton, bool isEnableCancelButton)
    {
        return Result();
    }

    public static ActionSelectorVisibility FromFixture(FixtureController target, bool isEnableDecideButton, bool isEnableCancelButton)
    {
        if (x0 == 0) goto B2;
        Mysekai.FixtureController.CanCleanUp(/* … */);
        Mysekai.FixtureController.CanRotation(/* … */);
        // cmp w20, #0
        // cmp w0, #0
        // cmp w22, #0
        // cmp w19, #0
        return Result();

    B2:
        UnresolvedCall();
    }

    public bool get_IsEnableCancelButton()
    {
        return Result();
    }

    public bool get_IsEnableDecideButton()
    {
        return Result();
    }

    public bool get_IsEnableDeleteButton()
    {
        return Result();
    }

    public bool get_IsEnableRotation()
    {
        return Result();
    }

    public bool get_IsShowDeleteButton()
    {
        return Result();
    }

    public bool get_IsShowRotation()
    {
        return Result();
    }

    public bool get_IsShowSelector()
    {
        return Result();
    }

}
