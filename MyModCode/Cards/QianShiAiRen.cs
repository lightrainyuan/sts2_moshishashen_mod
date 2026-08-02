using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using MyMod.MyModCode.Cards;
using MyMod.MyModCode.Extensions;

namespace MyMod.MyModCode.Cards;

 //前世爱人,帮助移除敌人全部buff
public class QianShiAiRen() : MyModCard(0, CardType.Status,
    CardRarity.Ancient, TargetType.AllEnemies)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [];
    
    public override string CustomPortraitPath => $"qianshiairen.png".BigCardImagePath();
    public override string PortraitPath =>  $"qianshiairen.png".BigCardImagePath();
    public override string BetaPortraitPath =>  $"qianshiairen.png".BigCardImagePath();

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        //玩家本体
        var player = Owner;
        // if (player == null || player. <= 0) return;
        
        var hp = 0;
        if (player.Creature.CurrentHp % 2 > 0)
        {
            hp = (player.Creature.CurrentHp + 1) / 2;
        }
        else
        {
            hp = (player.Creature.CurrentHp) / 2;
        }
        
        //定义的减血动画
        var selfDamage = new DamageVar(hp,ValueProp.Move);
        
        await CreatureCmd.Damage(choiceContext,player.Creature,selfDamage,player.Creature);
        
        //不建议使用这种写法，不显示动画
        //player.Creature.LoseHpInternal( hp,ValueProp.Move);
        
        if (CombatState != null && CombatState.Enemies.Count > 0)
        {
            await base.OnPlay(choiceContext, play);
            
            foreach (var enemy in CombatState.Enemies)
            {
                //敌人全部增益效果移除
                enemy.RemoveAllPowersInternalExcept(null);
            }
            //当前战斗卡牌，包括全部
            //CombatState.Players[0].Deck.Cards. CreateVisuals
            //player.
        }
    }

    protected override void OnUpgrade()
    {

    }
}