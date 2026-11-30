// Sekai.MVOnlyDeckCharacterLocalData
namespace Sekai;

class MVOnlyDeckCharacterLocalData
{
    public MVOnlyDeckCharacterLocalData()
    {
        TailCall(System.Object..ctor);
    }

    public MVOnlyDeckCharacterLocalData(int memberIndex)
    {
        CallConstructor<System.Object>(/* … */);
        return Result();
    }

}
