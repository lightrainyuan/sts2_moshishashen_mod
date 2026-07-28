using BaseLib.Utils;
using Godot;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MyMod.MyModCode.Cards;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Models.Powers;
using MyMod.MyModCode.Character;
using MyMod.MyModCode.Extensions;


namespace MyMod.MyModCode.Cards;

[Pool(typeof(MyModCardPool))]
public class ShuiShouYiPaoCard() : MyModCard(0,
    CardType.Attack, CardRarity.Ancient,
    TargetType.AllEnemies)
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

        // var myCardPool = ModelDb.AllCards;
        
        

        // 3. 遍历打印测试
        // foreach (var card in myCardPool)
        // {
        //     // 处理单张卡牌
        //     if (card.CanPlay() == false)
        //     {
        //         
        //     }
        //     GD.Print(card.ToString());
        // }


        

    }
    
    

    protected override void OnUpgrade()
    {

    }
}