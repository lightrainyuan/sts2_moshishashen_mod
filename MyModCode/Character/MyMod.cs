using BaseLib.Abstracts;
using BaseLib.Utils.NodeFactories;
using MyMod.MyModCode.Extensions;
using Godot;
using MegaCrit.Sts2.Core.Entities.Characters;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Relics;

using MyMod.MyModCode.Cards;
using BaseLib.Hooks;
using BaseLib.Utils;
using BaseLib.Common.Rewards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Rewards;
using MegaCrit.Sts2.Core.Factories;


namespace MyMod.MyModCode.Character;

  
  
public class MyMod : PlaceholderCharacterModel
{
    public const string CharacterId = "moshishashen";

    public static readonly Color Color = new("ffffff");

    

    public override Color NameColor => Color;
    public override CharacterGender Gender => CharacterGender.Neutral;
    public override int StartingHp => 99999;
    
    

    public override IEnumerable<CardModel> StartingDeck =>
    [
        ModelDb.Card<ShuiShouYiPaoCard>(),
        ModelDb.Card<ShuiShouYiPaoCard>(),
        ModelDb.Card<ShuiShouYiPaoCard>(),
        
        ModelDb.Card<KillAllCard>(),
        ModelDb.Card<KillAllCard>(),
        ModelDb.Card<KillAllCard>(),
        ModelDb.Card<KillAllCard>(),
        
        ModelDb.Card<FangXuCard>(),
        ModelDb.Card<FangXuCard>(),
        ModelDb.Card<FangXuCard>(),

        
    ];

    public override IReadOnlyList<RelicModel> StartingRelics =>
    [
        ModelDb.Relic<BurningBlood>()
    ];

    public override CardPoolModel CardPool => ModelDb.CardPool<MyModCardPool>();
    public override RelicPoolModel RelicPool => ModelDb.RelicPool<MyModRelicPool>();
    public override PotionPoolModel PotionPool => ModelDb.PotionPool<MyModPotionPool>();

    /*  PlaceholderCharacterModel will utilize placeholder basegame assets for most of your character assets until you
        override all the other methods that define those assets.
        These are just some of the simplest assets, given some placeholders to differentiate your character with.
        You don't have to, but you're suggested to rename these images. */
    public override Control CustomIcon
    {
        get
        {
            var icon = NodeFactory<Control>.CreateFromResource(CustomIconTexturePath);
            icon.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
            return icon;
        }
    }

    public override string CustomIconTexturePath => "character_icon_char_name.png".CharacterUiPath();
    public override string CustomCharacterSelectIconPath => "char_select_char_name.png".CharacterUiPath();
    public override string CustomCharacterSelectLockedIconPath => "char_select_char_name_locked.png".CharacterUiPath();
    public override string CustomMapMarkerPath => "map_marker_char_name.png".CharacterUiPath();
    public override string CustomCharacterSelectBg => "control.tscn".CharacterUiPath();

}