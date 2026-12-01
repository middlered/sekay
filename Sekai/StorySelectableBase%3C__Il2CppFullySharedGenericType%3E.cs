// Sekai.StorySelectableBase<__Il2CppFullySharedGenericType>
namespace Sekai;

class StorySelectableBase<__Il2CppFullySharedGenericType>
{
    protected StorySelectableBase()
    {
        TailCall(System.Object..ctor);
    }

    System_Collections_Generic_List_T__o* Sekai_StorySelectableBase___Il2CppFullySharedGenericType___CreateStoryList (Sekai_StorySelectableBase_T__o* __this, const MethodInfo_46A33CC* method) // Native signature
    {
        return Result();
    }

    System_Collections_Generic_List_T__o* Sekai_StorySelectableBase___Il2CppFullySharedGenericType___CreateStoryList (Sekai_StorySelectableBase_T__o* __this, int32_t episodeCategoryType, const MethodInfo_46A33D4* method) // Native signature
    {
        return Result();
    }

    public virtual void Unload()
    {
        return;
    }

    public virtual string get_BackgroundImageBundleName()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public virtual Color get_ShadowColor()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x0 == 0) goto B6;

    B3:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        return Result();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public virtual ScreenLayerStorySelect.StorySelectType get_StorySelectType()
    {
        return Result();
    }

    public virtual string get_TitleImageBundleName()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

}
