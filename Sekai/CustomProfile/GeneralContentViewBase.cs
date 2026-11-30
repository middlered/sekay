// Sekai.CustomProfile.GeneralContentViewBase
namespace Sekai.CustomProfile;

class GeneralContentViewBase
{
    protected GeneralContentViewBase()
    {
        TailCall(Sekai.CustomProfile.ProfileContentViewBase..ctor);
    }

    public override float get_Alpha()
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.CanvasGroup.get_alpha);

    B2:
        UnresolvedCall();
    }

    public override bool get_Editable()
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.CanvasGroup.get_blocksRaycasts);

    B2:
        UnresolvedCall();
    }

    public virtual bool get_Interactable()
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.CanvasGroup.get_interactable);

    B2:
        UnresolvedCall();
    }

    public int get_PlayerInfoResourceId()
    {
        return Result();
    }

    public override bool get_Scalable()
    {
        return Result();
    }

    public override ContentType get_Type()
    {
        return Result();
    }

    public override void set_Alpha(float value)
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.CanvasGroup.set_alpha);

    B2:
        UnresolvedCall();
    }

    public override void set_Editable(bool value)
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.CanvasGroup.set_blocksRaycasts);

    B2:
        UnresolvedCall();
    }

    public virtual void set_Interactable(bool value)
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.CanvasGroup.set_interactable);

    B2:
        UnresolvedCall();
    }

    public void set_PlayerInfoResourceId(int value)
    {
        return;
    }

}
