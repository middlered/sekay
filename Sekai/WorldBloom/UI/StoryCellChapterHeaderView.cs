// Sekai.WorldBloom.UI.StoryCellChapterHeaderView
namespace Sekai.WorldBloom.UI;

class StoryCellChapterHeaderView
{
    public StoryCellChapterHeaderView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Setup(int characterId, Nullable<int> chapterNo)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        WorldBloomChapterUtility.GetSDCharacterSpriteName(/* … */);
        if (x21 == 0) goto B10;
        AtlasImage.set_SpriteName(/* … */);
        if (x0 == 0) goto B10;
        UI.CustomTextMesh.SetWordingKey(/* … */);
        System.Nullable<__Il2CppFullySharedGenericStructType>.ToString(/* … */);
        if (x21 == 0) goto B10;
        CallIndirect(x9);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        ColorUtility.GetCharacterColor(/* … */);
        if (x0 == 0) goto B10;
        CallIndirect(x9);
        if (x0 == 0) goto B10;
        CallIndirect(x9);
        return;

    B10:
        UnresolvedCall();
    }

}
