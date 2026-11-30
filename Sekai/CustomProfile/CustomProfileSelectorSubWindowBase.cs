// Sekai.CustomProfile.CustomProfileSelectorSubWindowBase
namespace Sekai.CustomProfile;

class CustomProfileSelectorSubWindowBase
{
    protected CustomProfileSelectorSubWindowBase()
    {
        TailCall(Sekai.SubWindowDialog..ctor);
    }

    protected override void CloseProcess()
    {
        if (x8 == 0) goto B2;
        CallIndirect(x9);

    B2:
        return;
    }

    public Action<SelectContentInfo> get_OnSelected()
    {
        return Result();
    }

    public void set_OnSelected(Action<SelectContentInfo> value)
    {
        TailCall(Unresolved);
    }

}
