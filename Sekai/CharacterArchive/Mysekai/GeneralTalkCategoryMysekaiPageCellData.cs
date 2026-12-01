// Sekai.CharacterArchive.Mysekai.GeneralTalkCategoryMysekaiPageCellData
namespace Sekai.CharacterArchive.Mysekai;

class GeneralTalkCategoryMysekaiPageCellData
{
    public GeneralTalkCategoryMysekaiPageCellData(CharacterArchiveMysekaiCharacterTalkData talkData, IReadOnlyDictionary<int, Character2DModel> character2DModels)
    {
        // Generated implementations: 1, 184 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B19:
        UnresolvedCall();
        CallConstructor<CharacterArchive.Mysekai.GeneralTalkCategoryMysekaiPageCellData.<>c__DisplayClass20_0>(/* … */);
        if (x21 == 0) goto B16;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B16;
        UnresolvedCall();
        if (x8 == 0) goto B8;
        if (x9 == 0) goto B8;
        if (w9 == 0) goto B17;
        goto B9;

    B8:

    B9:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B14;
        if (x9 == 0) goto B14;
        if (w9 == 0) goto B17;
        if (x0 == 0) goto B14;
        _ = ApiData.MasterMysekaiCharacterTalk.AppearanceCharacterUnitIds;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
    }

    public Character2DModel[] get_AppearanceCharacter2Ds()
    {
        return Result();
    }

    public MasterMysekaiCharacterTalk get_CharacterTalk()
    {
        return Result();
    }

    public int get_DisplaySeq()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.MasterCharacterArchiveMysekaiCharacterTalkGroupModel.get_Seq);

    B5:
        UnresolvedCall();
    }

    public string get_DisplayText()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x9 == 0) goto B4;

    B4:
        // cmp x9, #0
        return Result();
    }

    public bool get_ExistsTag()
    {
        // cmp x8, #0
        return Result();
    }

    public bool get_IsAlreadyRead()
    {
        // Generated implementations: 1, 24 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x20 != 0) goto B9;
        goto B6;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x20 != 0) goto B9;

    B6:
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        TailCall(ImprovedLinq.Any<__Il2CppFullySharedGenericType>);
    }

    public string get_TagName()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x9 == 0) goto B4;

    B4:
        // cmp x9, #0
        return Result();
    }

}
