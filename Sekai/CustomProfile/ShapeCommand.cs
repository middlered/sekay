// Sekai.CustomProfile.ShapeCommand
namespace Sekai.CustomProfile;

class ShapeCommand
{
    public ShapeCommand(ColorShapeContentViewBase content, GenerateShapeData prevData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<CustomProfile.GenerateShapeData>(/* … */);
        TailCall(Unresolved);
    }

    public ShapeCommand(ColorShapeContentViewBase content, GenerateShapeData prevData, GenerateShapeData newData)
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
        if (x0 == 0) goto B5;
        TailCall(Sekai.CustomProfile.ColorShapeContentViewBase.Refresh);

    B5:
        UnresolvedCall();
    }

    public override void Undo()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.CustomProfile.ColorShapeContentViewBase.Refresh);

    B5:
        UnresolvedCall();
    }

}
