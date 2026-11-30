// Sekai.Core.Streaming.CharacterLoaderBase
namespace Sekai.Core.Streaming;

class CharacterLoaderBase
{
    protected CharacterLoaderBase()
    {
        TailCall(System.Object..ctor);
    }

    public virtual CharacterModel CreateCharacterModel(int formationId, CharacterModelPartsGroup partsGroup, StreamingLiveData.CharacterCostumeData costumeData, Transform parent)
    {
        return Result();
    }

    protected UnitType GetUnitType(int unitType)
    {
        return Result();
    }

    public virtual CharacterModelPartsGroup LoadCharacterModelPartsGroup(StreamingLiveData.CharacterCostumeData costumeData)
    {
        return Result();
    }

}
