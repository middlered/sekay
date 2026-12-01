// Sekai.CustomProfile.IconShapeCommand
namespace Sekai.CustomProfile;

class IconShapeCommand
{
    public IconShapeCommand(IconShapeContentView content, GenerateIconShapeData prevData, GenerateIconShapeData newData)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public override void Dispose()
    {
        return;
    }

    public override void Execute()
    {
        return;
    }

    public override void Redo()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.CustomProfile.IconShapeContentView.Refresh);

    B2:
        UnresolvedCall();
    }

    public override void Undo()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.CustomProfile.IconShapeContentView.Refresh);

    B2:
        UnresolvedCall();
    }

}
