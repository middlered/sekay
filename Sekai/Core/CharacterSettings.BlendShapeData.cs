// Sekai.Core.CharacterSettings.BlendShapeData
namespace Sekai.Core;

class CharacterSettings.BlendShapeData
{
    public BlendShapeData(string deformerName, string targetShapeName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public string get_DeformerName()
    {
        return Result();
    }

    public string get_TargetShapeName()
    {
        return Result();
    }

}
