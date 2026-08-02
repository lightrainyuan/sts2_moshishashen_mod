using BaseLib.Utils;
using Godot;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MyMod.MyModCode.Cards;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Rooms;
using MyMod.MyModCode.Character;
using MyMod.MyModCode.Extensions;


namespace MyMod.MyModCode.Cards;

[Pool(typeof(MyModCardPool))]
public class ShuiShouYiPaoCard() : MyModCard(0,
    CardType.Power, CardRarity.Ancient,
    TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [];
    
    public override string CustomPortraitPath => $"suishouyipao.png".BigCardImagePath();
    public override string PortraitPath =>  $"suishouyipao.png".BigCardImagePath();
    public override string BetaPortraitPath =>  $"suishouyipao.png".BigCardImagePath();

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await PowerCmd.Apply<ForbiddenGrimoirePower>(choiceContext, base.Owner.Creature, 10m, base.Owner.Creature, this);
        //丢弃手中所有指定卡牌
        //1、获取手中所有卡牌
        GD.Print("日志里有吗？");

        //var room = CombatRoom
        
        // var player = Owner;
        //
        // //手牌集合
        // var cards0 = player.Piles.ElementAt(0).Cards;
        // var cards1 = player.Piles.ElementAt(1).Cards;
        //
        // GD.Print(cards0.ToString());
        // GD.Print(cards1.ToString());
        //
        // string[] mycardsarr =
        // {
        //     "CARD.MYMOD-KILL_ALL_CARD",
        //     "CARD.MYMOD-FANG_XU_CARD",
        //     "CARD.MYMOD-SHUI_SHOU_YI_PA0_CARD",
        //     "CARD.MYMOD-QIAN_SHI_AI_REN"
        // };
        
        // 3. 遍历打印测试
        // for (int i = 0; i < cards0.Count; i++)
        // {
        //     var card = cards0[i];
        //     var hasContain = mycardsarr.Any(item => item.Contains(card.ToString()));
        //     if (true)
        //     {
        //         card.RemoveFromCurrentPile();
        //     }
        // }

        // for (int i = 0; i < cards1.Count; i++)
        // {
        //     var card = cards1[i];
        //     var hasContain = mycardsarr.Any(item => item.Contains(card.ToString()));
        //     if (true)
        //     {
        //         card.RemoveFromCurrentPile();
        //     }
        // }
        
        // foreach (var card in cards1)
        // {
        //     var hasContain = mycardsarr.Any(item => item.Contains(card.ToString()));
        //     if (!hasContain)
        //     {
        //         card.RemoveFromCurrentPile();
        //     }
        //     GD.Print(card.ToString());
        // }




    }
    
    

    protected override void OnUpgrade()
    {

    }
}