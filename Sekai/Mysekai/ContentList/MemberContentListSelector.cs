// Sekai.Mysekai.ContentList.MemberContentListSelector
namespace Sekai.Mysekai.ContentList;

class MemberContentListSelector
{
    public MemberContentListSelector()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void SelectFirstItem()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Mysekai.ContentList.ContentListSelector.GetContentList<object>(/* … */);
        if (x0 == 0) goto B5;
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.ListView.SetContentFirstIndex);

    B5:
        UnresolvedCall();
    }

}
