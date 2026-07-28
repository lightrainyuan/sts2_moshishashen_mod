using BaseLib.Abstracts;
using MyMod.MyModCode.Extensions;
using Godot;
using MegaCrit.Sts2.Core.Models;

using MyMod.MyModCode.Cards;
using MegaCrit.Sts2.Core.Models.Cards;

namespace MyMod.MyModCode.Character;

public class MyModCardPool : CustomCardPoolModel
{
    public override string Title => MyMod.CharacterId; //This is not a display name.

    public override string BigEnergyIconPath => "charui/big_energy.png".ImagePath();
    public override string TextEnergyIconPath => "charui/text_energy.png".ImagePath();
    
    
    

    /* These HSV values will determine the color of your card back.
    They are applied as a shader onto an already colored image,
    so it may take some experimentation to find a color you like.
    Generally they should be values between 0 and 1. */
    public override float H => 1f; //Hue; changes the color.
    public override float S => 1f; //Saturation
    public override float V => 1f; //Brightness
    
    protected override CardModel[] GenerateAllCards()
	{
		return new CardModel[87]
		{
			ModelDb.Card<Aggression>(),
			ModelDb.Card<Anger>(),
			ModelDb.Card<Armaments>(),
			ModelDb.Card<AshenStrike>(),
			ModelDb.Card<Barricade>(),
			ModelDb.Card<Bash>(),
			ModelDb.Card<BattleTrance>(),
			
			ModelDb.Card<BloodWall>(),
			ModelDb.Card<Bloodletting>(),
			ModelDb.Card<Bludgeon>(),
			ModelDb.Card<BodySlam>(),
			ModelDb.Card<Brand>(),
			ModelDb.Card<Break>(),
			ModelDb.Card<Breakthrough>(),
			ModelDb.Card<Bully>(),
			ModelDb.Card<BurningPact>(),
			ModelDb.Card<Cascade>(),
			ModelDb.Card<Cinder>(),
			ModelDb.Card<Colossus>(),
			ModelDb.Card<Conflagration>(),
			ModelDb.Card<Corruption>(),
			ModelDb.Card<CrimsonMantle>(),
			ModelDb.Card<Cruelty>(),
			ModelDb.Card<DarkEmbrace>(),
			ModelDb.Card<DefendIronclad>(),
			ModelDb.Card<DemonForm>(),
			ModelDb.Card<DemonicShield>(),
			ModelDb.Card<Dismantle>(),
			ModelDb.Card<Dominate>(),
			ModelDb.Card<DrumOfBattle>(),
			ModelDb.Card<EvilEye>(),
			ModelDb.Card<ExpectAFight>(),
			ModelDb.Card<Feed>(),
			ModelDb.Card<FeelNoPain>(),
			ModelDb.Card<FiendFire>(),
			ModelDb.Card<FightMe>(),
			ModelDb.Card<FlameBarrier>(),
			ModelDb.Card<ForgottenRitual>(),
			ModelDb.Card<Havoc>(),
			ModelDb.Card<Headbutt>(),
			ModelDb.Card<Hellraiser>(),
			ModelDb.Card<Hemokinesis>(),
			ModelDb.Card<HowlFromBeyond>(),
			ModelDb.Card<Impervious>(),
			ModelDb.Card<InfernalBlade>(),
			ModelDb.Card<Inferno>(),
			ModelDb.Card<Inflame>(),
			ModelDb.Card<IronWave>(),
			ModelDb.Card<Juggernaut>(),
			ModelDb.Card<Juggling>(),
			ModelDb.Card<Mangle>(),
			
			ModelDb.Card<MoltenFist>(),
			ModelDb.Card<NotYet>(),
			ModelDb.Card<Offering>(),
			ModelDb.Card<OneTwoPunch>(),
			
			ModelDb.Card<PactsEnd>(),
			ModelDb.Card<PerfectedStrike>(),
			ModelDb.Card<Pillage>(),
			ModelDb.Card<PommelStrike>(),
			ModelDb.Card<PrimalForce>(),
			ModelDb.Card<Pyre>(),
			ModelDb.Card<Rage>(),
			ModelDb.Card<Rampage>(),
			ModelDb.Card<Rupture>(),
			ModelDb.Card<SecondWind>(),
			ModelDb.Card<SetupStrike>(),
			ModelDb.Card<ShrugItOff>(),
			ModelDb.Card<Spite>(),
			ModelDb.Card<Stampede>(),
			ModelDb.Card<Stoke>(),
			ModelDb.Card<Stomp>(),
			ModelDb.Card<StoneArmor>(),
			ModelDb.Card<StrikeIronclad>(),
			ModelDb.Card<SwordBoomerang>(),
			ModelDb.Card<Tank>(),
			ModelDb.Card<Taunt>(),
			ModelDb.Card<TearAsunder>(),
			ModelDb.Card<Thrash>(),
			ModelDb.Card<Thunderclap>(),
			ModelDb.Card<Tremble>(),
			ModelDb.Card<TrueGrit>(),
			ModelDb.Card<TwinStrike>(),
			ModelDb.Card<Unmovable>(),
			ModelDb.Card<Unrelenting>(),
			ModelDb.Card<Uppercut>(),
			ModelDb.Card<Vicious>(),
			ModelDb.Card<Whirlwind>()
		};
	}

    //Alternatively, leave these values at 1 and provide a custom frame image.
    /*public override Texture2D CustomFrame(CustomCardModel card)
    {
        //This will attempt to load MyMod/images/cards/frame.png
        return PreloadManager.Cache.GetTexture2D("cards/frame.png".ImagePath());
    }*/

    //Color of small card icons
    public override Color DeckEntryCardColor => new("ffffff");

    public override bool IsColorless => false;
}