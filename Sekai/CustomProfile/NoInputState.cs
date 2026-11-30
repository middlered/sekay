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
        if (x8 == 0) goto B7;
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        CustomProfile.FrameViewController.Refresh(/* … */);
        if (x8 == 0) goto B7;
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        CustomProfile.EditTargetUtilityButtonGroup.Refresh(/* … */);
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        CustomProfile.ScreenLayerCustomProfileCardEditor.UpdateSelectContentStatus(/* … */);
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
