// Sekai.CustomProfile.NoInputState
namespace Sekai.CustomProfile;

class NoInputState
{
    public NoInputState(EditContentState parent)
    {
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    public void OnEnter()
    {
        if (x0 == 0) goto B7;
        _ = CustomProfile.EditContentState.FrameViewController;
        if (x0 == 0) goto B7;
        CustomProfile.FrameViewController.Refresh(/* … */);
        if (x0 == 0) goto B7;
        _ = CustomProfile.EditContentState.EditButtonGroup;
        if (x0 == 0) goto B7;
        CustomProfile.EditTargetUtilityButtonGroup.Refresh(/* … */);
        if (x0 == 0) goto B7;
        CustomProfile.EditContentState.UpdateSelectStatus(/* … */);
        if (x0 == 0) goto B7;
        TailCall(Sekai.CustomProfile.EditContentState.UpdateCachedFontSizeIfEditTargetIsText);

    B7:
        UnresolvedCall();
    }

    public void OnExit()
    {
        return;
    }

    public void OnUpdate()
    {
        return;
    }

}
