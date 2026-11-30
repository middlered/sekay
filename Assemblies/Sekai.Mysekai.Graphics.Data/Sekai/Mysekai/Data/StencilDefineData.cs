// Sekai.Mysekai.Data.StencilDefineData
namespace Sekai.Mysekai.Data;

class StencilDefineData
{
    public static int GetCharacterStencilId(int characterIndex)
    {
        return Result();
    }

    public static int GetStencilId(StencilIdReference reference)
    {
        // cmp w0, #6
        if (ArmCondition.HS) goto B2;
        return Result();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

}
