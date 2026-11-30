// Sekai.AreaController.InstantiateCharacterMethod
namespace Sekai;

class AreaController.InstantiateCharacterMethod
{
    public InstantiateCharacterMethod(object object, IntPtr method)
    {
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B3;
        // cmp w22, #3
        if (ArmCondition.NE) goto B4;
        goto B5;

    B3:
        if (x20 == 0) goto B6;

    B4:

    B5:
        return Result();

    B6:
        UnresolvedCall();
        UnresolvedCall();
    }

    public virtual IAsyncResult BeginInvoke(int characterId, int costumeGroupId, AreaObjectCharacter.CharacterDirection initDirection, AsyncCallback callback, object object)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        // cmp x9, x8
        if (ArmCondition.NE) goto B4;
        return Result();

    B4:
        UnresolvedCall();
    }

    public virtual AreaObjectCharacter EndInvoke(IAsyncResult result)
    {
        TailCall(Unresolved);
    }

    public virtual AreaObjectCharacter Invoke(int characterId, int costumeGroupId, AreaObjectCharacter.CharacterDirection initDirection)
    {
        TailJumpIndirect(x5);
    }

}
