using Dawnsbury.Audio;
using Dawnsbury.Auxiliary;
using Dawnsbury.Core;
using Dawnsbury.Core.Animations;
using Dawnsbury.Core.Animations.Movement;
using Dawnsbury.Core.CharacterBuilder;
using Dawnsbury.Core.CharacterBuilder.AbilityScores;
using Dawnsbury.Core.CharacterBuilder.Feats;
using Dawnsbury.Core.CharacterBuilder.FeatsDb.Common;
using Dawnsbury.Core.CharacterBuilder.FeatsDb.Spellbook;
using Dawnsbury.Core.CharacterBuilder.FeatsDb.TrueFeatDb.Archetypes;
using Dawnsbury.Core.CharacterBuilder.FeatsDb.TrueFeatDb.Archetypes.Multiclass;
using Dawnsbury.Core.CharacterBuilder.Selections.Options;
using Dawnsbury.Core.CharacterBuilder.Spellcasting;
using Dawnsbury.Core.CombatActions;
using Dawnsbury.Core.Coroutines.Options;
using Dawnsbury.Core.Coroutines.Requests;
using Dawnsbury.Core.Creatures;
using Dawnsbury.Core.Creatures.Parts;
using Dawnsbury.Core.Intelligence;
using Dawnsbury.Core.Mechanics;
using Dawnsbury.Core.Mechanics.Core;
using Dawnsbury.Core.Mechanics.Damage;
using Dawnsbury.Core.Mechanics.Enumerations;
using Dawnsbury.Core.Mechanics.Rules;
using Dawnsbury.Core.Mechanics.Squeezing;
using Dawnsbury.Core.Mechanics.Targeting;
using Dawnsbury.Core.Mechanics.Targeting.TargetingRequirements;
using Dawnsbury.Core.Mechanics.Targeting.Targets;
using Dawnsbury.Core.Mechanics.Treasure;
using Dawnsbury.Core.Mechanics.Zoning;
using Dawnsbury.Core.Possibilities;
using Dawnsbury.Core.Roller;
using Dawnsbury.Core.Tiles;
using Dawnsbury.Display.Illustrations;
using Dawnsbury.Display.Text;
using Dawnsbury.Modding;
using Microsoft.Xna.Framework;

namespace Shifter
{
    public static class Shifter
    {
        public readonly static QEffectId IncreasedInfluenceID = ModManager.RegisterEnumMember<QEffectId>("ShifterIncreasedInfluence");

        public readonly static QEffectId FormID = ModManager.RegisterEnumMember<QEffectId>("ShifterForm");

        public readonly static ActionId ShiftID = ModManager.RegisterEnumMember<ActionId>("ShifterShift");

        public readonly static Trait ApexTrait = ModManager.RegisterTrait("Apex");

        public readonly static Trait ShifterTrait = ModManager.RegisterTrait("Shifter");

        public readonly static Trait ShifterArchetypeTrait = ModManager.RegisterTrait("ShifterArchetype", new("Shifter", true));

        public readonly static Trait FormTrait = ModManager.RegisterTrait("Form");

        public readonly static Trait ShiftTrait = ModManager.RegisterTrait("Shift");

        public static IEnumerable<Feat> LoadAll()
        {
            ClassSelectionFeat.KeyAbilities[ShifterTrait] = [Ability.Dexterity, Ability.Strength];

            var bestialInstinctsID = ModManager.RegisterEnumMember<QEffectId>("BestialInstinctsID");
            var shifterFeat = ModManager.RegisterFeatName("ShifterFeat", "Shifter");

            var influenceTrait = ModManager.RegisterTrait("InfluenceTrait", new("Influence", false));
            var grappleTrait = ModManager.RegisterTrait("GrappleTrait", new("Grapple", true, "Your item bonus to attack rolls with this weapon applies to your grapples.", true));

            var durableInfluenceFeat = ModManager.RegisterFeatName("ShifterDurableInfluence", "Durable Influence");
            var mobileInfluenceFeat = ModManager.RegisterFeatName("ShifterMobileInfluence", "Mobile Influence");
            var skilledInfluenceFeat = ModManager.RegisterFeatName("ShifterSkilledInfluence", "Skilled Influence");

            var berryBushFormFeat = ModManager.RegisterFeatName("ShifterBerryBushForm", "Berry Bush Form");
            var catFormFeat = ModManager.RegisterFeatName("ShifterCatForm", "Cat Form");
            var dragonFormFeat = ModManager.RegisterFeatName("ShifterDragonForm", "Dragon Form");
            var frogFormFeat = ModManager.RegisterFeatName("ShifterFrogForm", "Frog Form");
            var hyenaFormFeat = ModManager.RegisterFeatName("ShifterHyenaForm", "Hyena Form");
            var octopusFormFeat = ModManager.RegisterFeatName("ShifterOctopusForm", "Octopus Form");
            var treeFormFeat = ModManager.RegisterFeatName("ShifterTreeForm", "Tree Form");

            var additionalFormFeat = ModManager.RegisterFeatName("ShifterAdditionalForm", "Additional Form");
            var animalFriendshipFeat = ModManager.RegisterFeatName("AnimalFriendship", "Animal Friendship");
            var animalRetributionFeat = ModManager.RegisterFeatName("ShifterAnimalRetribution", "Animal Retribution");
            var beastSensesFeat = ModManager.RegisterFeatName("ShifterBeastSenses", "Beast Senses");
            var birdFormFeat = ModManager.RegisterFeatName("ShifterBirdForm", "Bird Form");
            var bloodFrenzyFeat = ModManager.RegisterFeatName("ShifterBloodFrenzy", "Blood Frenzy");
            var callAnimalFeat = ModManager.RegisterFeatName("ShifterCallAnimal", "Call Animal");
            var crushingGrabFeat = ModManager.RegisterFeatName("ShifterCrushingGrab", "Crushing Grab");
            var enlargeFeat = ModManager.RegisterFeatName("ShifterEnlarge", "Enlarge");
            var ferocityFeat = ModManager.RegisterFeatName("ShifterFerocity", "Ferocity");
            var graspingClawsFeat = ModManager.RegisterFeatName("ShifterGraspingClaws", "Grasping Claws");
            var instinctiveShiftFeat = ModManager.RegisterFeatName("InstinctiveShift", "Instinctive Shift");
            var knitFleshFeat = ModManager.RegisterFeatName("ShifterKnitFlesh", "Knit Flesh");
            var knockdownFeat = ModManager.RegisterFeatName("ShifterKnockdown", "Knockdown");
            var medusaFormFeat = ModManager.RegisterFeatName("ShifterMedusaForm", "Medusa Form");
            var perfumedShiftFeat = ModManager.RegisterFeatName("ShifterPerfumedShift", "Perfumed Shift");
            var quickShiftFeat = ModManager.RegisterFeatName("ShifterQuickShift", "Quick Shift");
            var resilientShiftFeat = ModManager.RegisterFeatName("ShifterResilientShift", "Resilient Shift");
            var scorpionFormFeat = ModManager.RegisterFeatName("ShifterScorpionForm", "Scorpion Form");
            var selectPreyFeat = ModManager.RegisterFeatName("ShifterSelectPrey", "Select Prey");
            var sharedShiftFeat = ModManager.RegisterFeatName("ShifterSharedShift", "Shared Shift");
            var shifterTerrifyingHowlFeat = ModManager.RegisterFeatName("ShifterTerrifyingHowl", "Terrifying Howl");
            var smokeyShiftFeat = ModManager.RegisterFeatName("ShifterSmokeyShift", "Smokey Shift");
            var spiderFormFeat = ModManager.RegisterFeatName("ShifterSpiderForm", "Spider Form");
            var suddenChargeFeat = ModManager.RegisterFeatName("ShifterSuddenCharge", "Sudden Charge");
            var terrifyingShiftFeat = ModManager.RegisterFeatName("ShifterTerrifyingShift", "Terrifying Shift");
            var thickHideFeat = ModManager.RegisterFeatName("ShifterThickHide", "Thick Hide");
            var violentShiftFeat = ModManager.RegisterFeatName("ShifterViolentShift", "Violent Shift");

            var apexFormsFeat = ModManager.RegisterFeatName("ShifterApexForms", "Apex Forms");
            var basicInstinctsFeat = ModManager.RegisterFeatName("ShifterBasicInstincts", "Basic Instincts");
            var shifterResiliencyFeat = ModManager.RegisterFeatName("ShifterShifterResiliency", "Shifter Resiliency");

            #region Class Description Strings

            var abilityString = "{b}1. Animal Claws.{/b} You can shift your hands into claws. Your fists gain the versatile slashing trait and lose the nonlethal trait.\n\n" +
                "{b}2. Forms.{/b} You can use an action to Shift into different forms. Each form gives you an unarmed attack, a passive benefit, and an Apex activity. You know two forms.\n\n" +
                "{b}3 Animal Influence.{/b} You've spent so much time around animals that you've picked up some of their traits. You gain an animal influence, which has an effect when you Shift.\n\n" +
                "{b}4 Bestial Instincts.{/b} When you Shift, you briefly succumb to the instincts of your new form. Your unarmed attacks deal an additional 1d6 damage until your next turn.\n\nAs your level increases, so does the number of damage dice for your bestial instincts. Increase the number of dice by one at 5th, 11th, and 17th levels.\n\n" +
                "{b}5. Apex Actions.{/b} Some actions, like those granted by your forms, have the Apex trait. You must be in a form to use an Apex action, and you lose your form after that action. \n\n" +
                "{b}6. Shifter Feat.{/b} \n\n" +
                "{b}At higher levels:{/b}\n" +
                "{b}Level 2:{/b} Shifter feat\n" +
                "{b}Level 3:{/b} General feat, skill increase, animal senses {i}(You become an expert in Perception and you gain the Incredible Initiative feat){/i}\n" +
                "{b}Level 4:{/b} Shifter feat\n" +
                "{b}Level 5:{/b} Ability boosts, ancestry feat, bestial instincts 2d6, expert strikes, natural specialization {i}(You gain the {tooltip:criteffect}critical specialization effects{/} of unarmed attacks.){/i}, skill increase\n" +
                "{b}Level 6:{/b} Shifter feat\n" +
				"{b}Level 7:{/b} Additional form{i}(You gain an additional form. The additional form can be either a starting form or a form feat of your level or lower.){/i}, expert shifter {i}(Your shifter class DC increases to expert){/i}, general feat, skill increase, weapon specialization {i}(You deal 2 additional damage with weapons and unarmed attacks in which you are an expert; this damage increases to 3 if you're a master, and to 4 if you're legendary){/i}, physical malleability {i}(Your proficiency rank for Fortitude saves increases to master. When you roll a success on a Fortitude save, you get a critical success instead.){/i}\n" +
                "{b}Level 8:{/b} Shifter feat\n" +
                "{b}Level 9:{/b} Ancestry feat, animal reflex {i}(You become an expert in Reflex){/i}, increased influence {i}(Your animal influence grants an additional effect when you Shift){/i}, skill increase\n" +
				"{b}Level 10:{/b} Shifter feat\n" +
				"{b}Level 11:{/b} General feat, mental Adaptability {i}(Your proficiency rank for Will saves increases to master. When you roll a success on a Will save, you get a critical success instead.){/i}, skill increase\n" +
				"{b}Level 12:{/b} Shifter feat\n" +
				"{b}Level 13:{/b} Additional form {i}(You gain an additional form. The additional form can be either a starting form or a form feat of your level or lower.){/i}, ancestry feat, rugged hide {i}(You become an master in unarmed defense){/i}, skill increase\n" +
				"{b}Level 14:{/b} Shifter feat\n" +
				"{b}Level 15:{/b} Ability boosts, greater Physical Maleability {i}(Your proficiency rank for Fortitude saves increases to legendary. When you roll a critical failure on a Fortitude save, you get a failure instead. When you roll a failure on a Fortitude save against an effect that deals damage, you halve the damage you take.){/i}, master shifter {i}(Your shifter class DC increases to master){/i}, skill increase\n" +
				"{b}Level 16:{/b} Shifter feat\n" +
				"{b}Level 17:{/b} Feral alertness {i}(You become a master in Perception){/i}, general feat, skill increase\n" +
				"{b}Level 18:{/b} Shifter feat\n" +
				"{b}Level 19:{/b} Additional form {i}(You gain an additional form. The additional form can be either a starting form or a form feat of your level or lower.){/i}, legendary shifter {i}(Your shifter class DC increases to legendary){/i}, ancestry feat, legendary hide {i}(You become a legendary in unarmed defense){/i}, skill increase\n" +
				"{b}Level 20:{/b} Ability boosts, shifter feat";

            #endregion

            #region Influences

            var trueDurableInfluenceFeat = new Feat(durableInfluenceFeat, "Your animal influence allows you to endure more pain than a normal adventurer.", "When you Shift for the first time each turn, you gain 2 temporary Hit Points. You gain an additional 1 temporary Hit Point at level 3 and every level thereafter.\n\n{b}Increased Influence (9th){/b} When you Shift for the first time each turn, you make a flat check to recover from all sources of persistent damage, and you make a Fortitude save to recover from the sickened condition.", [influenceTrait], null)
                .WithOnCreature((Creature featUser) =>
                {
                    featUser.AddQEffect(new("Durable Influence", $"When you Shift for the first time each turn, you gain " + (featUser.Level > 1 ? featUser.Level : 2) + " temporary Hit Points.")
                    {
                        AfterYouTakeAction = async (QEffect effect, CombatAction action) =>
                        {
                            var user = effect.Owner;

                            if (action.ActionId != ShiftID || !user.QEffects.All(qEffect => qEffect.Name != "Durable Influence Immunity"))
                            {
                                return;
                            }
                            
                            user.GainTemporaryHP(featUser.Level > 1 ? featUser.Level : 2);

                            if (user.HasEffect(IncreasedInfluenceID))
                            {
                                foreach (var persistentEffect in user.QEffects.Where((QEffect qEffect) => qEffect.Id == QEffectId.PersistentDamage))
                                {
                                    persistentEffect.RollPersistentDamageRecoveryCheck(false);
                                }

                                var sickened = user.QEffects.FirstOrDefault((QEffect qEffect) => qEffect.Id == QEffectId.Sickened);
                                if (sickened != null && sickened.Tag != null)
                                {
                                    var dc = (int)sickened.Tag;
                                    var result = CommonSpellEffects.RollSavingThrow(user, new CombatAction(user, IllustrationName.Retch, "Retch", [], "", Target.Self()), Defense.Fortitude, dc);

                                    if (result == CheckResult.Success)
                                    {
                                        sickened.Value -= 1;
                                    }
                                    else if (result == CheckResult.CriticalSuccess)
                                    {
                                        sickened.Value -= 2;
                                    }

                                    if (sickened.Value <= 0)
                                    {
                                        sickened.ExpiresAt = ExpirationCondition.Immediately;
                                    }
                                }
                            }

                            user.AddQEffect(new QEffect("Durable Influence Immunity", "You can only use durable influence once per round.") { Owner = user }.WithExpirationAtStartOfOwnerTurn());
                        }
                    });
                });
            yield return trueDurableInfluenceFeat;

            var trueMobileInfluenceFeat = new Feat(mobileInfluenceFeat, "Your animal influence makes you jumpy and energetic.", "When you Shift for the first time each turn, you can Stride up to half your speed.\n\n{b}Increased Influence (9th){/b} This movement doesn't trigger reactions.", [influenceTrait], null)
                .WithOnCreature((Creature featUser) =>
                {
                    featUser.AddQEffect(new("Mobile Influence", $"When you Shift for the first time each turn, you can Stride up to half your speed.")
                    {
                        AfterYouTakeAction = async (QEffect effect, CombatAction action) =>
                        {
                            var user = effect.Owner;

                            if (action.ActionId != ShiftID || !user.QEffects.All(qEffect => qEffect.Name != "Mobile Influence Immunity"))
                            {
                                return;
                            }
                            
                            if (user.HasEffect(IncreasedInfluenceID))
                            {
                                user.AddQEffect(new(ExpirationCondition.Never)
                                {
                                    Id = QEffectId.Mobility,
                                    Name = "Temporary Mobility"
                                });
                            }

                            if (await user.StrideAsync("Stride up to half your speed.", allowCancel:true, allowPass:true, maximumHalfSpeed:true))
                            {
                                user.AddQEffect(new QEffect("Mobile Influence Immunity", "You can only use mobile influence once per round.") { Owner = user }.WithExpirationAtStartOfOwnerTurn());
                            }

                            user.RemoveAllQEffects((effect) => effect.Name == "Temporary Mobility" && effect.Id == QEffectId.Mobility);
                        }
                    });
                });
            yield return trueMobileInfluenceFeat;

            var trueSkilledInfluenceFeat = new Feat(skilledInfluenceFeat, "Your animal influence heightens your senses and strengthens your body.", "When you Shift for the first time each turn, you gain a +1 circumstance bonus to skill checks until your next turn.\n\n{b}Increased Influence (9th){/b} When you Shift for the first time each turn, you can Step as a free action.", [influenceTrait], null)
                .WithOnCreature((Creature featUser) =>
                {
                    featUser.AddQEffect(new("Skilled Influence", "When you Shift for the first time each turn, you gain a +1 circumstance bonus to skill checks until your next turn.")
                    {
                        AfterYouTakeAction = async (QEffect effect, CombatAction action) =>
                        {
                            var user = effect.Owner;

                            if (action.ActionId != ShiftID || !user.QEffects.All(qEffect => qEffect.Name != "Skilled Influence Immunity"))
                            {
                                return;
                            }                            

                            user.AddQEffect(new("Skilled Influence", "You have a +1 circumstance bonus to skill checks.", ExpirationCondition.ExpiresAtStartOfYourTurn, user, IllustrationName.Guidance)
                            {
                                BonusToSkillChecks = (Skill skill, CombatAction combatAction, Creature? target) =>
                                {
                                    return new Bonus(1, BonusType.Circumstance, "Skilled Influence", true);
                                }
                            });

                            if (user.HasEffect(IncreasedInfluenceID))
                            {
                                await user.StepAsync("Choose where to step.", true, true);
                            }

                            user.AddQEffect(new QEffect("Skilled Influence Immunity", "You can only use skilled influence once per round.") { Owner = user }.WithExpirationAtStartOfOwnerTurn());
                        }
                    });
                });
            yield return trueSkilledInfluenceFeat;

            #endregion

            #region Class Creation
            
            yield return new ClassSelectionFeat(shifterFeat, "", ShifterTrait, new LimitedAbilityBoost(Ability.Strength, Ability.Dexterity), 10,
            [
                Trait.Perception,
                Trait.Reflex,
                Trait.Unarmed,
                Trait.Simple
            ],
            [
                Trait.Fortitude,
                Trait.Will,
                Trait.UnarmoredDefense,
            ], 3, abilityString, null)
            .WithOnSheet((CalculatedCharacterSheetValues sheet) =>
            {
                sheet.SetProficiency(ShifterTrait, Proficiency.Trained);
                sheet.GrantFeat(FeatName.Nature);
                sheet.AddSelectionOption(new SingleFeatSelectionOption("AnimalInfluence", "Animal influence", 1, (Feat ft) => ft.HasTrait(influenceTrait)));
                sheet.AddSelectionOption(new MultipleFeatSelectionOption("ShifterForms1", "Shifter forms", 1, (Feat ft) => ft.HasTrait(FormTrait) && !ft.HasTrait(Trait.Dragon) && !ft.HasTrait(ShifterTrait), 2));
                sheet.AddSelectionOption(new SingleFeatSelectionOption("ShifterFeat1", "Shifter feat", 1, (Feat ft) => ft.HasTrait(ShifterTrait) && ft.HasTrait(Trait.ClassFeat)));
                sheet.AddAtLevel(3, (CalculatedCharacterSheetValues values) =>
                {
                    values.SetProficiency(Trait.Perception, Proficiency.Expert);
                    values.GrantFeat(FeatName.IncredibleInitiative);
                });
                sheet.AddAtLevel(5, (CalculatedCharacterSheetValues values) =>
                {
                    values.SetProficiency(Trait.Simple, Proficiency.Expert);
                    values.SetProficiency(Trait.Unarmed, Proficiency.Expert);
                });
                sheet.AddAtLevel(7, (CalculatedCharacterSheetValues values) =>
                {
                    values.SetProficiency(Trait.Fortitude, Proficiency.Master);
                    values.SetProficiency(ShifterTrait, Proficiency.Expert);

					values.AddSelectionOption(new SingleFeatSelectionOption("ShifterForm2", "Additional form", 7, (Feat ft) => ft.HasTrait(FormTrait) && !ft.HasTrait(Trait.Dragon)));
                });
                sheet.AddAtLevel(9, (CalculatedCharacterSheetValues values) =>
                {
                    values.SetProficiency(Trait.Reflex, Proficiency.Expert);
                });
				sheet.AddAtLevel(13, (CalculatedCharacterSheetValues values) =>
				{
					values.SetProficiency(Trait.Will, Proficiency.Master);
				});
				sheet.AddAtLevel(13, (CalculatedCharacterSheetValues values) =>
				{
					values.SetProficiency(Trait.Unarmed, Proficiency.Master);
					values.SetProficiency(Trait.UnarmoredDefense, Proficiency.Expert);

					values.AddSelectionOption(new SingleFeatSelectionOption("ShifterForm3", "Additional form", 13, (Feat ft) => ft.HasTrait(FormTrait) && !ft.HasTrait(Trait.Dragon)));
				});
				sheet.AddAtLevel(15, (CalculatedCharacterSheetValues values) =>
				{
					values.SetProficiency(Trait.Fortitude, Proficiency.Legendary);
					values.SetProficiency(ShifterTrait, Proficiency.Master);

					values.Tags["GREATER_JUGGERNAUT"] = true;
				});
				sheet.AddAtLevel(17, (CalculatedCharacterSheetValues values) =>
				{
					values.SetProficiency(Trait.Perception, Proficiency.Master);
				});
				sheet.AddAtLevel(19, (CalculatedCharacterSheetValues values) =>
				{
					values.SetProficiency(Trait.UnarmoredDefense, Proficiency.Master);

					values.SetProficiency(ShifterTrait, Proficiency.Legendary);

					values.AddSelectionOption(new SingleFeatSelectionOption("ShifterForm4", "Additional form", 19, (Feat ft) => ft.HasTrait(FormTrait) && !ft.HasTrait(Trait.Dragon)));
				});
			}).WithOnCreature((Creature creature) =>
            {
                if (creature.UnarmedStrike.Name == "fist")
                {
                    creature.UnarmedStrike.Traits.Add(Trait.VersatileS);
                }
                else if (creature.UnarmedStrike.Name != "fist")
                {
                    creature.WithAdditionalUnarmedStrike(new Item(IllustrationName.Fist, "fist", Trait.Unarmed, Trait.Agile, Trait.Finesse, Trait.VersatileS).WithWeaponProperties(new WeaponProperties("1d4", DamageKind.Bludgeoning)));
                }

                creature.AddQEffect(new("Bestial Instincts", "When you Shift, you briefly succumb to the instincts of your new form. Your unarmed attacks deal an additional " + (creature.Level >= 17 ? "4d6" : (creature.Level >= 11 ? "3d6" : (creature.Level >= 5 ? "2d6" : "1d6"))) + " damage until your next turn.")
                {
                    AfterYouTakeAction = async (QEffect effect, CombatAction action) =>
                    {
                        if (action.ActionId != ShiftID || effect.Owner.HasEffect(bestialInstinctsID))
                        {
                            return;
                        }
                        
                        var user = effect.Owner;

                        user.AddQEffect(new QEffect("Bestial Instincts", "You deal an additional " + (user.Level >= 17 ? "4d6" : (user.Level >= 11 ? "3d6" : (user.Level >= 5 ? "2d6" : "1d6"))) + " damage with unarmed attacks.", ExpirationCondition.ExpiresAtEndOfSourcesTurn, user, IllustrationName.Rage)
                        {
                            Id = bestialInstinctsID,
                            AddExtraStrikeDamage = (CombatAction attack, Creature defender) =>
                            {
                                if (attack.Item == null || !attack.Item.HasTrait(Trait.Unarmed))
                                {
                                    return null;
                                }

                                var additionalDamage = DiceFormula.FromText(user.Level >= 17 ? "4d6" : (user.Level >= 11 ? "3d6" : (user.Level >= 5 ? "2d6" : "1d6")), "Bestial Instincts");

                                var list = attack.Item.DetermineDamageKinds();
                                var damageType = defender.WeaknessAndResistance.WhatDamageKindIsBestAgainstMe(list);

                                return (additionalDamage, damageType);
                            }
                        }.WithExpirationAtStartOfSourcesTurn(user, 0));
                    }
                });

                if (creature.Level >= 5)
                {
                    creature.AddQEffect(new QEffect("Natural Specialization", "You gain the {tooltip:criteffect}critical specialization effects{/} of unarmed attacks.")
                    {
                        YouHaveCriticalSpecialization = (QEffect effect, Item item, CombatAction action, Creature defender) => item.HasTrait(Trait.Unarmed)
                    });
                }

                if (creature.Level >= 7)
                {
                    creature.AddQEffect(new QEffect("Physical Maleability", "When you roll a success on a Fortitude save, you get a critical success instead.")
                    {
                        AdjustSavingThrowCheckResult = (QEffect _, Defense defense, CombatAction _, CheckResult checkResult) => (defense != Defense.Fortitude || checkResult != CheckResult.Success) ? checkResult : CheckResult.CriticalSuccess
                    });
                    creature.AddQEffect(QEffect.WeaponSpecialization());
                }

                if (creature.Level >= 9)
                {
                    creature.AddQEffect(new QEffect()
                    {
                        Id = IncreasedInfluenceID
                    });
                }

				if (creature.Level >= 11)
				{
					creature.AddQEffect(new QEffect("Mental Adaptability", "When you roll a success on a Will save, you get a critical success instead.")
					{
						AdjustSavingThrowCheckResult = (QEffect _, Defense defense, CombatAction _, CheckResult checkResult) => (defense != Defense.Will || checkResult != CheckResult.Success) ? checkResult : CheckResult.CriticalSuccess
					});
				}

				if (creature.Level >= 15)
				{
					creature.AddQEffect(new QEffect("Greater Physical Maleability", "When you roll a critical failure on a Fortitude save, you get a failure instead. When you roll a failure on a Fortitude save against an effect that deals damage, you halve the damage you take.")
					{
						//AdjustSavingThrowCheckResult = (QEffect _, Defense defense, CombatAction _, CheckResult checkResult) => (defense != Defense.Will || checkResult != CheckResult.Success) ? checkResult : CheckResult.CriticalSuccess
					});
				}
			});

            #endregion

            #region Shift Feats

            yield return new TrueFeat(berryBushFormFeat, 1, "You grow fruits and berries along your arms.", "You can Shift into berry bush form. While in berry bush form, you gain the following benefits:\n\n    1. You can make ranged apple unarmed attacks that deal 1d4 bludgeoning damage and have the propulsive trait and a range increment of 20 feet.\n\n    2. At the end of your turn, you make an additional flat check to recover from any sources of persistent bleed damage, with the DC reduced to 10.\n\n    3. You gain the Healing Berry apex action.", [FormTrait]) { }
                .WithIllustration(IllustrationName.HappyTree256)
                .WithRulesBlockForCombatAction(HealingBerry)
                .WithOnCreature((Creature featUser) =>
                {
                    featUser.AddQEffect(new()
                    {
                        ProvideMainAction = (QEffect qEffect) =>
                        {
                            if (qEffect.Owner.QEffects.Any(effect => effect.Name == "Berry Bush Form"))
                            {
                                return null;
                            }
                            
                            return ((ActionPossibility)new CombatAction(qEffect.Owner, IllustrationName.HappyTree256, "Berry Bush Form", [ShifterTrait, Trait.Morph, ShiftTrait], "You Shift into berry bush form. While in berry bush form, you gain the following benefits:\n\n    1. You can make ranged apple unarmed attacks that deal 1d4 bludgeoning damage and have the propulsive trait and a range increment of 30 feet.\n\n    2. At the end of your turn, you make an additional flat check to recover from any sources of persistent bleed damage, with the DC reduced to 10.\n\n    3. You gain the Healing Berry apex action.", Target.Self())
                                { ShortDescription = "You grow fruits and berries along your arms." }
                                .WithActionCost(1)
                                .WithSoundEffect(Dawnsbury.Audio.SfxName.AuraExpansion)
                                .WithActionId(ShiftID)
                                .WithEffectOnSelf(async (CombatAction unstable, Creature user) =>
                                {
                                    user.RemoveAllQEffects(effect => effect.Id == FormID);
                                    user.AddQEffect(new("Berry Bush Form", "At the end of your turn, you make an additional flat check to recover from any sources of persistent bleed damage, with the DC reduced to 10.", ExpirationCondition.Never, user, IllustrationName.HappyTree256)
                                    {
                                        Id = FormID,
                                        AdditionalUnarmedStrike = new Item(IllustrationName.Apple, "apple", Trait.Unarmed, Trait.Hammer, Trait.Propulsive).WithWeaponProperties(new WeaponProperties("1d4", DamageKind.Bludgeoning).WithRangeIncrement(4)),
                                        ProvideMainAction = (QEffect actionQEffect) =>
                                        {
                                            if (actionQEffect.Owner.QEffects.FirstOrDefault((effect) => effect.Name == "Shifter Dedication") != null)
                                            {
                                                return null;
                                            }

                                            return (ActionPossibility)HealingBerry(actionQEffect.Owner);
                                        },
                                        EndOfYourTurn = async (QEffect effect, Creature user) =>
                                        {
                                            foreach (var persistentBleed in user.QEffects.Where<QEffect>(effect => effect.Id == QEffectId.PersistentDamage && effect.Key == "PersistentDamage:Bleed"))
                                            {
                                                persistentBleed.RollPersistentDamageRecoveryCheck(true);
                                            }
                                        }
                                    });

                                })).WithPossibilityGroup("Shift");
                        }
                    });
                });

            yield return new TrueFeat(catFormFeat, 1, "You become lithe and nimble, like a cat.", "You can Shift into cat form. While in cat form, you gain the following benefits:\n\n    1. You can make claw unarmed attacks that deal 1d6 slashing damage and have the agile, backstabber, and finesse traits.\n\n    2. You have a +1 circumstance bonus on Stealth checks and a +5-foot circumstance bonus to your speed. This bonus is cumulative with Skilled Influence.\n\n    3. You gain the Pounce apex action.", [FormTrait]) { }
                .WithIllustration(IllustrationName.AnimalFormCat)
                .WithRulesBlockForCombatAction(Pounce)
                .WithOnCreature((Creature featUser) =>
                {
                    featUser.AddQEffect(new()
                    {
                        ProvideMainAction = (QEffect qEffect) =>
                        {
                            if (qEffect.Owner.QEffects.Any(effect => effect.Name == "Cat Form"))
                            {
                                return null;
                            }
                            
                            return ((ActionPossibility)new CombatAction(qEffect.Owner, IllustrationName.AnimalFormCat, "Cat Form", [ShifterTrait, Trait.Morph, ShiftTrait], "You Shift into cat form. While in cat form, you gain the following benefits:\n\n    1. You can make claw unarmed attacks that deal 1d6 slashing damage and have the agile, backstabber, and finesse traits.\n\n    2. You have a +1 circumstance bonus on Stealth checks and a +5-foot circumstance bonus to your speed. This bonus is cumulative with Skilled Influence.\n\n    3. You gain the Pounce apex action.", Target.Self())
                                { ShortDescription = "You become lithe and nimble, like a cat." }
                                .WithActionCost(1)
                                .WithSoundEffect(Dawnsbury.Audio.SfxName.AuraExpansion)
                                .WithActionId(ShiftID)
                                .WithEffectOnSelf(async (CombatAction unstable, Creature user) =>
                                {
                                    user.RemoveAllQEffects(effect => effect.Id == FormID);
                                    user.AddQEffect(new("Cat Form", "You have a +1 circumstance bonus on Stealth checks and a +5-foot circumstance bonus to your speed.", ExpirationCondition.Never, user, IllustrationName.AnimalFormCat)
                                    {
                                        Id = FormID,
                                        AdditionalUnarmedStrike = new Item(IllustrationName.DragonClaws, "claw", Trait.Unarmed, Trait.Knife, Trait.Agile, Trait.Backstabber, Trait.Finesse).WithWeaponProperties(new WeaponProperties("1d6", DamageKind.Slashing)),
                                        BonusToSkillChecks = (Skill skill, CombatAction combatAction, Creature? target) =>
                                        {
                                            if (skill != Skill.Stealth)
                                            {
                                                return null;
                                            }

                                            if (combatAction.Owner.QEffects.Any(effect => effect.Name == "Skilled Influence"))
                                            {
                                                return new Bonus(2, BonusType.Circumstance, "Cat Form", true);
                                            }

                                            return new Bonus(1, BonusType.Circumstance, "Cat Form", true);
                                        },
                                        BonusToAllSpeeds = (_) => new Bonus(1, BonusType.Circumstance, "Cat Form", true),
                                        ProvideMainAction = (QEffect actionQEffect) =>
                                        {
                                            if (actionQEffect.Owner.QEffects.FirstOrDefault((effect) => effect.Name == "Shifter Dedication") != null)
                                            {
                                                return null;
                                            }

                                            return (ActionPossibility)Pounce(actionQEffect.Owner);
                                        }
                                    });

                                })).WithPossibilityGroup("Shift");
                        }
                    });
                });

            yield return GenerateDragonFormFeat(DamageKind.Cold);

            yield return GenerateDragonFormFeat(DamageKind.Electricity);

            yield return GenerateDragonFormFeat(DamageKind.Fire);

            yield return GenerateDragonFormFeat(DamageKind.Mental);

            yield return GenerateDragonFormFeat(DamageKind.Poison);

            yield return GenerateDragonFormFeat(DamageKind.Sonic);

            yield return new TrueFeat(dragonFormFeat, 1, "You take on the aspects of a mighty dragon.", "You can Shift into dragon form. While in dragon form, you gain the following benefits:\n\n    1. You can make jaws unarmed attacks that deal 1d8 piercing damage plus 1 elemental damage based on your elemental type.\n\n    2. You have resistance to your elemental type equal to half your level.\n\n    3. You gain the Breathe Element apex action.", [FormTrait])
                .WithIllustration(IllustrationName.FaerieDragon256)
                .WithRulesBlockForCombatAction(creature => BreathWeapon(creature, DamageKind.Fire))
                .WithOnSheet(sheet =>
                {
                    sheet.AddSelectionOptionRightNow(new SingleFeatSelectionOption("DragonFormType", "Dragon Form Type", 1, feat => feat.HasTrait(FormTrait) && feat.HasTrait(Trait.Dragon)));
                });
            
            yield return new TrueFeat(frogFormFeat, 1, "Your legs become strong and springy and your tongue grows to impossible lengths.", "You can Shift into frog form. While in frog form, you gain the following benefits:\n\n    1. You can make tongue unarmed attacks that deal 1d6 bludgeoning damage and have the backswing, finesse, and reach traits.\n\n    2. You have a +1 circumstance bonus on saving throws against Poison effects and you gain a swim speed equal to your normal speed.\n\n    3. You gain the Frog Slam apex action.", [FormTrait]) { }
                .WithIllustration(IllustrationName.MonitorLizard256)
                .WithRulesBlockForCombatAction(FrogSlam)
                .WithOnCreature((Creature featUser) =>
                {
                    featUser.AddQEffect(new()
                    {
                        ProvideMainAction = (QEffect qEffect) =>
                        {
                            if (qEffect.Owner.QEffects.Any(effect => effect.Name == "Frog Form"))
                            {
                                return null;
                            }

                            return ((ActionPossibility)new CombatAction(qEffect.Owner, IllustrationName.MonitorLizard256, "Frog Form", [ShifterTrait, Trait.Morph, ShiftTrait], "You can Shift into frog form. While in frog form, you gain the following benefits:\n\n    1. You can make tongue unarmed attacks that deal 1d6 bludgeoning damage and have the backswing, finesse, and reach traits.\n\n    2. You have a +1 circumstance bonus on saving throws against Poison effects and you gain a swim speed equal to your normal speed.\n\n    3. You gain the Frog Slam apex action.", Target.Self())
                                { ShortDescription = "Your legs become strong and springy and your tongue grows to impossible lengths." }
                                .WithActionCost(1)
                                .WithSoundEffect(Dawnsbury.Audio.SfxName.AuraExpansion)
                                .WithActionId(ShiftID)
                                .WithEffectOnSelf(async (CombatAction frogForm, Creature user) =>
                                {
                                    user.RemoveAllQEffects(effect => effect.Id == FormID);

                                    var swimming = new QEffect()
                                    {
                                        Id = QEffectId.Swimming,
                                        Name = "Swimming from Frog Form"
                                    };
                                    user.AddQEffect(swimming);

                                    user.AddQEffect(new("Frog Form", "You have a +1 circumstance bonus on saving throws against Poison effects and you gain a swim speed equal to your normal speed.", ExpirationCondition.Never, user, IllustrationName.MonitorLizard256)
                                    {
                                        Id = FormID,
                                        AdditionalUnarmedStrike = new Item(IllustrationName.Tongue, "tongue", Trait.Unarmed, Trait.Brawling, Trait.Reach, Trait.Finesse, Trait.Backswing).WithWeaponProperties(new WeaponProperties("1d6", DamageKind.Bludgeoning)),
                                        BonusToDefenses = (QEffect effect, CombatAction? action, Defense defense) =>
                                        {
                                            if (action == null || !action.HasTrait(Trait.Poison))
                                            {
                                                return null;
                                            }
                                            
                                            return new Bonus(1, BonusType.Circumstance, "Frog Form", true);
                                        },
                                        ProvideActionIntoPossibilitySection = (QEffect actionQEffect, PossibilitySection section) =>
                                        {
                                            if (actionQEffect.Owner.QEffects.FirstOrDefault((effect) => effect.Name == "Shifter Dedication") != null)
                                            {
                                                return null;
                                            }

                                            if (section.PossibilitySectionId != PossibilitySectionId.MainActions)
                                            {
                                                return null;
                                            }

                                            var user = actionQEffect.Owner;

                                            if (user.Level < 5)
                                            {
                                                return (ActionPossibility)FrogSlam(user);
                                            }

                                            var possibilities = new List<Possibility>
                                            {
                                                ((ActionPossibility)FrogSlam(user, 1)).WithPossibilityGroup("Frog Slam"),
                                                ((ActionPossibility)FrogSlam(user, 2)).WithPossibilityGroup("Frog Slam")
                                            };

                                            return new SubmenuPossibility(IllustrationName.Tremor, "Frog Slam")
                                            {
                                                Subsections =
                                                {
                                                    new PossibilitySection("Frog Slam")
                                                    {
                                                        Possibilities = possibilities
                                                    }
                                                }
                                            };
                                        },
                                        WhenExpires = (effect) =>
                                        {
                                            effect.Owner.RemoveAllQEffects(effectToRemove => effectToRemove.Name == "Swimming from Frog Form");
                                        }
                                    });
                                })).WithPossibilityGroup("Shift");
                        }
                    });
                });

            yield return new TrueFeat(hyenaFormFeat, 1, "Your head becomes that of a hyena.", "You can Shift into hyena form. While in hyena form, you gain the following benefits:\n\n    1. You can make jaws unarmed attacks that deal 1d8 piercing damage plus 1 persistent bleed damage.\n\n    2. You have a +1 circumstance bonus on Intimidation checks to Demoralize, and you don't take a penalty for not sharing a language. This bonus is cumulative with Skilled Influence.\n\n    3. You gain the Hyena Cackle apex action.", [FormTrait]) { }
                .WithIllustration(IllustrationName.BloodWolf256)
                .WithRulesBlockForCombatAction(HyenaCackle)
                .WithOnCreature((Creature featUser) =>
                {
                    featUser.AddQEffect(new()
                    {
                        ProvideMainAction = (QEffect qEffect) =>
                        {
                            if (qEffect.Owner.QEffects.Any(effect => effect.Name == "Hyena Form"))
                            {
                                return null;
                            }

                            return ((ActionPossibility)new CombatAction(qEffect.Owner, IllustrationName.BloodWolf256, "Hyena Form", [ShifterTrait, Trait.Morph, ShiftTrait], "You Shift into hyena form. While in hyena form, you gain the following benefits:\n\n    1. You can make jaws unarmed attacks that deal 1d8 piercing damage plus 1 persistent bleed damage.\n\n    2. You have a +1 circumstance bonus on Intimidation checks to Demoralize, and you don't take a penalty for not sharing a language. This bonus is cumulative with Skilled Influence.\n\n    3. You gain the Hyena Cackle apex action.", Target.Self())
                                { ShortDescription = $"Your head becomes that of a hyena." }
                                .WithActionCost(1)
                                .WithSoundEffect(Dawnsbury.Audio.SfxName.AuraExpansion)
                                .WithActionId(ShiftID)
                                .WithEffectOnSelf(async (CombatAction unstable, Creature user) =>
                                {
                                    user.RemoveAllQEffects(effect => effect.Id == FormID);
                                    user.AddQEffect(new("Hyena Form", "You have a +1 circumstance bonus on Intimidation checks to Demoralize, and you don't take a penalty for not sharing a language.", ExpirationCondition.Never, user, IllustrationName.BloodWolf256)
                                    {
                                        Id = FormID,
                                        AdditionalUnarmedStrike = new Item(IllustrationName.Jaws, "jaws", Trait.Unarmed, Trait.Pick).WithWeaponProperties(new WeaponProperties("1d8", DamageKind.Piercing).WithAdditionalPersistentDamage("1", DamageKind.Bleed)),
                                        BeforeYourActiveRoll = async (QEffect effect, CombatAction combatAction, Creature target) =>
                                        {
                                            if (combatAction.ActionId != ActionId.Demoralize)
                                            {
                                                return;
                                            }
                                            
                                            effect.Owner.AddQEffect(new QEffect()
                                            {
                                                Innate = true,
                                                Id = QEffectId.IntimidatingGlare
                                            }.WithExpirationEphemeral());
                                        },
                                        BonusToSkillChecks = (Skill skill, CombatAction combatAction, Creature? target) =>
                                        {
                                            if (combatAction.ActionId != ActionId.Demoralize)
                                            {
                                                return null;
                                            }

                                            if (combatAction.Owner.QEffects.Any(effect => effect.Name == "Skilled Influence"))
                                            {
                                                return new Bonus(2, BonusType.Circumstance, "Hyena Form", true);
                                            }

                                            return new Bonus(1, BonusType.Circumstance, "Hyena Form", true);
                                        },
                                        ProvideMainAction = (QEffect actionQEffect) =>
                                        {
                                            if (actionQEffect.Owner.QEffects.FirstOrDefault((effect) => effect.Name == "Shifter Dedication") != null)
                                            {
                                                return null;
                                            }

                                            return (ActionPossibility)HyenaCackle(actionQEffect.Owner);
                                        }
                                    });

                                })).WithPossibilityGroup("Shift");
                        }
                    });
                });

            yield return new TrueFeat(octopusFormFeat, 1, "You grow tentacles and an ink sack.", "You can Shift into octupus form. While in octopus form, you gain the following benefits:\n\n    1. You can make tentacle unarmed attacks that deal 1d6 bludgeoning damage and have the trip and agile traits.\n\n    2. You have a +1 circumstance bonus on Athletics checks to Disarm, Grapple, Shove, and Trip. This bonus is cumulative with Skilled Influence.\n\n    3. You gain the Ink Shot apex action.", [FormTrait]) { }
                .WithIllustration(IllustrationName.OceansBalm)
                .WithRulesBlockForCombatAction(InkShot)
                .WithOnCreature((Creature featUser) =>
                {
                    featUser.AddQEffect(new()
                    {
                        ProvideMainAction = (QEffect qEffect) =>
                        {
                            if (qEffect.Owner.QEffects.Any(effect => effect.Name == "Octopus Form"))
                            {
                                return null;
                            }

                            return ((ActionPossibility)new CombatAction(qEffect.Owner, IllustrationName.OceansBalm, "Octopus Form", [ShifterTrait, Trait.Morph, ShiftTrait], "You Shift into octupus form. While in octopus form, you gain the following benefits:\n\n    1. You can make tentacle unarmed attacks that deal 1d6 bludgeoning damage and have the trip and agile traits.\n\n    2. You have a +1 circumstance bonus to Athletics checks to Disarm, Grapple, Shove, and Trip. This bonus is cumulative with Skilled Influence.\n\n    3. You gain the Ink Shot apex action.", Target.Self())
                                { ShortDescription = "You grow tentacles and an ink sack." }
                                .WithActionCost(1)
                                .WithSoundEffect(Dawnsbury.Audio.SfxName.AuraExpansion)
                                .WithActionId(ShiftID)
                                .WithEffectOnSelf(async (CombatAction unstable, Creature user) =>
                                {
                                    user.RemoveAllQEffects(effect => effect.Id == FormID);
                                    user.AddQEffect(new("Octopus Form", "You have a +1 circumstance bonus on Athletics checks to Disarm, Grapple, Shove, and Trip.", ExpirationCondition.Never, user, IllustrationName.OceansBalm)
                                    {
                                        Id = FormID,
                                        AdditionalUnarmedStrike = new Item(IllustrationName.Club, "tentacle", Trait.Unarmed, Trait.Brawling, Trait.Trip, Trait.Agile).WithWeaponProperties(new WeaponProperties("1d6", DamageKind.Bludgeoning)),
                                        BonusToSkillChecks = (Skill skill, CombatAction combatAction, Creature? target) =>
                                        {
                                            if (skill != Skill.Athletics || (combatAction.ActionId != ActionId.Trip && combatAction.ActionId != ActionId.Grapple && combatAction.ActionId != ActionId.Disarm && combatAction.ActionId != ActionId.Shove))
                                            {
                                                return null;
                                            }

                                            if (combatAction.Owner.QEffects.Any(effect => effect.Name == "Skilled Influence"))
                                            {
                                                return new Bonus(2, BonusType.Circumstance, "Octopus Form", true);
                                            }

                                            return new Bonus(1, BonusType.Circumstance, "Octopus Form", true);
                                        },
                                        ProvideActionIntoPossibilitySection = (QEffect actionQEffect, PossibilitySection section) =>
                                        {
                                            if (actionQEffect.Owner.QEffects.FirstOrDefault((effect) => effect.Name == "Shifter Dedication") != null)
                                            {
                                                return null;
                                            }

                                            if (section.PossibilitySectionId != PossibilitySectionId.MainActions)
                                            {
                                                return null;
                                            }

                                            var user = actionQEffect.Owner;

                                            if (user.Level < 5)
                                            {
                                                return (ActionPossibility)InkShot(user);
                                            }

                                            var possibilities = new List<Possibility>
                                            {
                                                ((ActionPossibility)InkShot(user, 12, 1)).WithPossibilityGroup("Ink Shot"),
                                                ((ActionPossibility)InkShot(user, 12, 3)).WithPossibilityGroup("Ink Shot")
                                            };

                                            return new SubmenuPossibility(IllustrationName.Grease, "Ink Shot")
                                            {
                                                Subsections =
                                                {
                                                    new PossibilitySection("Ink Shot")
                                                    {
                                                        Possibilities = possibilities
                                                    }
                                                }
                                            };
                                        }
                                    });

                                })).WithPossibilityGroup("Shift");
                        }
                    });
                });

            yield return new TrueFeat(treeFormFeat, 1, "Your skin turns into bark as you take on the aspects of a tree.", "You can Shift into tree form. While in tree form, you gain the following benefits:\n\n    1. You can make slam unarmed attacks that deal 1d8 bludgeoning damage and have the sweep trait.\n\n    2. You can use an action to Raise your Arm, gaining a +2 circumstance bonus to AC until your next turn or until you leave tree form.\n\n    3. You gain resistance to bludgeoning and piercing damage equal to 1 + one quarter of your level.\n\n    4. You gain the Log Roll apex action.", [FormTrait]) { }
                .WithIllustration(IllustrationName.Tree1)
                .WithRulesBlockForCombatAction(LogRoll)
                .WithOnCreature((Creature featUser) =>
                {
                    featUser.AddQEffect(new()
                    {
                        ProvideMainAction = (QEffect qEffect) =>
                        {
                            if (qEffect.Owner.QEffects.Any(effect => effect.Name == "Tree Form"))
                            {
                                return null;
                            }
                            
                            return ((ActionPossibility)new CombatAction(qEffect.Owner, IllustrationName.Tree1, "Tree Form", [ShifterTrait, Trait.Morph, ShiftTrait], "You Shift into tree form. While in tree form, you gain the following benefits:\n\n    1. You can make slam unarmed attacks that deal 1d8 bludgeoning damage and have the sweep trait.\n\n    2. You can use an action to Raise your Arm, gaining a +2 circumstance bonus to AC until your next turn or until you leave tree form.\n\n    3. You gain resistance to bludgeoning and piercing damage equal to 1 + one quarter of your level.\n\n    4. You gain the Log Roll apex action.", Target.Self())
                                { ShortDescription = "Your skin turns into bark as you take on the aspects of a tree." }
                                .WithActionCost(1)
                                .WithSoundEffect(SfxName.AuraExpansion)
                                .WithActionId(ShiftID)
                                .WithEffectOnSelf(async (CombatAction unstable, Creature user) =>
                                {
                                    user.RemoveAllQEffects(effect => effect.Id == FormID);

                                    user.AddQEffect(new("Tree Form", "You can use an action to Raise your Arm, gaining a +2 circumstance bonus to AC until your next turn or until you leave tree form.", ExpirationCondition.Never, user, IllustrationName.Tree1)
                                    {
                                        Id = FormID,
                                        AdditionalUnarmedStrike = new Item(IllustrationName.Tree3, "slam", Trait.Unarmed, Trait.Club, Trait.Sweep).WithWeaponProperties(new WeaponProperties("1d8", DamageKind.Bludgeoning)),
                                        ProvideActionIntoPossibilitySection = (QEffect actionQEffect, PossibilitySection section) =>
                                        {
                                            if (actionQEffect.Owner.QEffects.FirstOrDefault((effect) => effect.Name == "Shifter Dedication") != null)
                                            {
                                                return null;
                                            }

                                            if (section.PossibilitySectionId != PossibilitySectionId.MainActions)
                                            {
                                                return null;
                                            }

                                            var user = actionQEffect.Owner;

                                            if (user.Level < 5)
                                            {
                                                return (ActionPossibility)LogRoll(user);
                                            }

                                            var possibilities = new List<Possibility>
                                            {
                                                ((ActionPossibility)LogRoll(user, 4)).WithPossibilityGroup("Log Roll"),
                                                ((ActionPossibility)LogRoll(user, 12)).WithPossibilityGroup("Log Roll")
                                            };

                                            return new SubmenuPossibility(IllustrationName.TimberSentinel, "Log Roll")
                                            {
                                                Subsections =
                                                {
                                                    new PossibilitySection("Log Roll")
                                                    {
                                                        Possibilities = possibilities
                                                    }
                                                }
                                            };
                                        },
                                        StateCheck = (QEffect qEffect) =>
                                        {
                                            qEffect.Owner.WeaknessAndResistance.AddResistance(DamageKind.Bludgeoning, qEffect.Owner.Level / 4 + 1);
                                            qEffect.Owner.WeaknessAndResistance.AddResistance(DamageKind.Piercing, qEffect.Owner.Level / 4 + 1);
                                        },
                                        ProvideMainAction = (QEffect raiseArm) =>
                                        {
                                            return (ActionPossibility)new CombatAction(user, IllustrationName.WoodenShieldBoss, "Raise Arms", [], "You raise your wooden arms to protect your body. You gain a +2 circumstance bonus to AC until your next turn or until you leave tree form.", Target.Self()) { ShortDescription = "Raise your wooden arms like shields." }
                                            .WithActionCost(1)
                                            .WithSoundEffect(Dawnsbury.Audio.SfxName.RaiseShield)
                                            .WithEffectOnSelf(creature =>
                                            {
                                                creature.AddQEffect(new("Arms Raised", "You have a +2 circumstance bonus to AC until your next turn or until you leave tree form.", ExpirationCondition.ExpiresAtStartOfYourTurn, creature, IllustrationName.WoodenShieldBoss)
                                                {
                                                    Id = QEffectId.RaisingAShield,
                                                    StateCheck = (QEffect self) =>
                                                    {
                                                        if (self.Owner.QEffects.All(effect => effect.Name != "Tree Form"))
                                                        {
                                                            self.ExpiresAt = ExpirationCondition.Immediately;
                                                        }
                                                    },
                                                    BonusToDefenses = (QEffect qEffect, CombatAction? attackAction, Defense targetDefense) =>
                                                    {
                                                        if (targetDefense != Defense.AC)
                                                        {
                                                            return null;
                                                        }

                                                        return new Bonus(2, BonusType.Circumstance, "raised arms", true);
                                                    },
                                                    CountsAsABuff = true
                                                });
                                            });
                                        }
                                    });

                                })).WithPossibilityGroup("Shift");
                        }
                    });
                });

            #endregion

            #region Level 1 Feats

            yield return new TrueFeat(animalFriendshipFeat, 1, "Animals recognize you as one of their own and instinctively pull back their attacks.", "You have a +1 circumstance bonus to AC and saving throws against animals.", [ShifterTrait, Trait.ClassFeat])
                .WithPermanentQEffect("You have a +1 circumstance bonus to AC and saving throws against animals.", (QEffect animalFriendshipQEffect) =>
                {
                    animalFriendshipQEffect.BonusToDefenses = (QEffect effect, CombatAction? combatAction, Defense defense) =>
                    {
                        if (combatAction == null || !combatAction.Owner.HasTrait(Trait.Animal))
                        {
                            return null;
                        }

                        return new Bonus(1, BonusType.Circumstance, "animal friendship", true);
                    };
                });

            yield return new TrueFeat(ferocityFeat, 1, "You're able to remain fighting through sheer adrenaline.", "Once per combat, if you would be reduced to 0 Hit Points, you can use your reaction to instead increase your wounded condition by 1 and regain a number of Hit Points equal to 3 times your level plus your Constitution modifier. This reaction has the Apex trait, so you must be in a form to use it and you lose your form immediately after.", [ShifterTrait, ApexTrait, Trait.ClassFeat])
                .WithActionCost(-2)
                .WithPermanentQEffect("Once per combat, you can increase your wounded condition and heal yourself instead of being reduced to 0 Hit Points.", (QEffect ferocityEffect) =>
                {
                    ferocityEffect.YouAreDealtLethalDamage = async (QEffect qEffect, Creature attacker, DamageStuff damageStuff, Creature you) =>
                    {
                        if (!qEffect.Owner.QEffects.Any(effect => effect.Id == FormID || effect.Name == "Ferocity Immunity"))
                        {
                            return null;
                        }

                        int num = you.QEffects.FirstOrDefault((QEffect qf) => qf.Id == QEffectId.Wounded)?.Value ?? 0;
                        bool flag = damageStuff.Amount >= you.HP;
                        if (flag)
                        {
                            flag = await attacker.Battle.AskToUseReaction(you, "You would be reduced to 0 HP.\nDo you want to use {b}ferocity{/b} to instead remain at " + (qEffect.Owner.Level * 3 + qEffect.Owner.Abilities.Constitution) + " HP and become wounded " + (num + 1) + "?");
                        }

                        if (flag)
                        {
                            you.Overhead("ferocity!!", Color.Red, you?.ToString() + " resists dying through ferocity!");
                            int targetNumber = you.MaxHP - (qEffect.Owner.Level * 3 + qEffect.Owner.Abilities.Constitution);
                            you.IncreaseWounded();
                            qEffect.ExpiresAt = ExpirationCondition.Immediately;

                            qEffect.Owner.RemoveAllQEffects(effect => effect.Id == FormID);
                            
                            qEffect.Owner.AddQEffect(new("Ferocity Immunity", "You can't use Ferocity again this combat."));

                            you.SetDamageImmediately(targetNumber);

                            return new SetToTargetNumberModification(0, "Ferocity!!");
                        }

                        return null;
                    };
                });

            yield return new TrueFeat(suddenChargeFeat, 1, "With a quick sprint, you dash up to your foe and swing.", "Stride twice. If you end your movement within melee reach of at least one enemy, you can make a melee Strike against that enemy.", [ShifterTrait, Trait.Flourish, Trait.Open, Trait.ClassFeat])
                .WithActionCost(2)
                .WithPermanentQEffect("Stride twice, then make a melee Strike.", (QEffect qf) =>
                {
                    qf.ProvideMainAction = (QEffect qfSelf) => new ActionPossibility(new CombatAction(qfSelf.Owner, IllustrationName.FleetStep, "Sudden Charge",
                    [
                        Trait.Flourish,
                        Trait.Open,
                        Trait.Move
                    ], "Stride twice. If you end your movement within melee reach of at least one enemy, you can make a melee Strike against that enemy.", Target.Self()).WithActionCost(2).WithSoundEffect(SfxName.Footsteps).WithEffectOnSelf(async (CombatAction action, Creature self) =>
                    {
                        if (!(await self.StrideAsync("Choose where to Stride with Sudden Charge. (1/2)", allowStep: false, maximumFiveFeet: false, null, allowCancel: true)))
                        {
                            action.RevertRequested = true;
                        }
                        else
                        {
                            await self.StrideAsync("Choose where to Stride with Sudden Charge. You should end your movement within melee reach of an enemy. (2/2)", allowStep: false, maximumFiveFeet: false, null, allowCancel: false, allowPass: true);
                            await CommonCombatActions.StrikeAdjacentCreature(self);
                        }
                    }));
                });
            
            yield return new TrueFeat(thickHideFeat, 1, "You skin is thick and leathery, providing you protection against attacks", "When you're unarmored, your hide gives you a +1 item bonus to AC with a Dexterity cap of +2. The item bonus to AC from Thick Hide is cumulative with armor potency runes on your explorer's clothing, mage armor, and bracers of armor.", [ShifterTrait, Trait.ClassFeat])
                .WithPermanentQEffect("When you're unarmored, your hide gives you a +1 item bonus to AC with a Dexterity cap of +2.", (QEffect thickHideQEffect) =>
                {
                    thickHideQEffect.StateCheck = effect =>
                    {
                        if (effect.Owner.BaseArmor == null && (effect.Owner.Armor.Item == null || effect.Owner.Armor.Item.Name != "Thick Hide"))
                        {
                            effect.Owner.AddQEffect(new()
                            {
                                ProvidesArmor = new Item(IllustrationName.LeatherArmor, "Thick Hide", Trait.Armor, Trait.UnarmoredDefense).WithArmorProperties(new(1, 2, 0, 0, -1))
                            });

                            effect.Owner.RecalculateArmor();
                        }
                        else if (effect.Owner.BaseArmor != null && effect.Owner.BaseArmor.HasTrait(Trait.UnarmoredDefense))
                        {
                            var thickHide = new Item(IllustrationName.LeatherArmor, "Thick Hide", Trait.Armor, Trait.UnarmoredDefense).WithArmorProperties(new(1, 2, 0, 0, -1));

                            if (effect.Owner.BaseArmor.RuneProperties != null)
                            {
                                thickHide.RuneProperties = effect.Owner.BaseArmor.RuneProperties;
                            }

                            if (effect.Owner.BaseArmor != null)
                            {
                                thickHide.ArmorProperties!.ItemBonus = effect.Owner.BaseArmor.ArmorProperties!.ItemBonus;
                                thickHide.ArmorProperties!.ItemBonusToSavingThrows = effect.Owner.BaseArmor.ArmorProperties!.ItemBonusToSavingThrows;
                            }

                            effect.Owner.AddQEffect(new()
                            {
                                ProvidesArmor = thickHide
                            });

                            effect.Owner.RecalculateArmor();
                        }
                    };
                });

            #endregion

            #region Level 2 Feats

            yield return new TrueFeat(additionalFormFeat, 2, "You've gained the ability to shift into another form.", "You gain an additional form.", [ShifterTrait, Trait.ClassFeat])
                .WithMultipleSelection()
                .WithOnSheet(sheet =>
                {
                    sheet.AddSelectionOptionRightNow(new SingleFeatSelectionOption("AdditionalForm", "Additional Form", 2, feat => feat.HasTrait(FormTrait) && !feat.HasTrait(Trait.Dragon) && !feat.HasTrait(ShifterTrait)));
                });

            yield return new TrueFeat(crushingGrabFeat, 2, "Like a powerful constrictor, you crush targets in your unyielding grasp.", "When you successfully Grapple a creature, you also deal bludgeoning damage to that creature equal to your Strength modifier.", [ShifterTrait, Trait.ClassFeat])
                .WithOnCreature((Creature creature) =>
                {
                    creature.AddQEffect(new QEffect("Crushing Grab", "When you Grapple a creature, you also deal " + creature.Abilities.Strength + " damage to it.")
                    {
                        Id = QEffectId.CrushingGrab
                    });
                });

            yield return new TrueFeat(instinctiveShiftFeat, 2, "Shifting is second nature to you.", "You are quickened during your first turn of combat. The additional action can only be used to Shift.", [ShifterTrait, Trait.ClassFeat])
                .WithOnCreature((sheet, creature) =>
                {
                    creature.AddQEffect(new QEffect("Instinctive Shift", "You are quickened during your first turn of combat. The additional action can only be used to Shift.")
                    {
                        StartOfCombat = async (QEffect instinctiveShift) =>
                        {
                            var user = instinctiveShift.Owner;

                            user.AddQEffect(QEffect.Quickened(combatAction => combatAction.HasTrait(ShiftTrait)).WithExpirationAtEndOfOwnerTurn());
                        }
                    });
                });

            #endregion

            #region Level 4 Feats

            yield return new TrueFeat(animalRetributionFeat, 4, "When enemies hurt you, you intictively respond in kind.", "When you are critically hit by an adjacent creature, you can use your reaction to make an unarmed Strike against that creature.", [ShifterTrait, Trait.ClassFeat])
                .WithActionCost(-2)
                .WithPermanentQEffect("When you are critically hit by an adjacent creature, you can use your reaction to make an unarmed Strike against that creature.", (QEffect animalRetributionQEffect) =>
                {
                    animalRetributionQEffect.AfterYouTakeDamage = async (QEffect qEffect, int amount, DamageKind kind, CombatAction? combatAction, bool critical) =>
                    {
                        if (combatAction != null && combatAction.HasTrait(Trait.Attack) && combatAction.Owner.IsAdjacentTo(qEffect.Owner) && critical)
                        {
                            var enemy = combatAction.Owner;
                            var user = qEffect.Owner;
                            var weapon = user.PrimaryWeapon;

                            foreach (var unarmedStrikeQEffect in user.QEffects.Where(effect => effect.AdditionalUnarmedStrike != null))
                            {
                                if (weapon == null || weapon.WeaponProperties!.DamageDieSize < unarmedStrikeQEffect.AdditionalUnarmedStrike!.WeaponProperties!.DamageDieSize)
                                {
                                    weapon = unarmedStrikeQEffect.AdditionalUnarmedStrike!;
                                }
                            }

                            if (weapon == null) return;

                            CombatAction riposte = user.CreateStrike(weapon, 0);
                            riposte.WithActionCost(0);
                            bool flag = riposte.CanBeginToUse(user);
                            bool flag2 = flag;
                            if (flag2)
                            {
                                flag2 = await user.Battle.AskToUseReaction(user, enemy.Name + "has critically hit you. Would you like to use your reaction to strike back?");
                                if (flag2)
                                {
                                    await user.MakeStrike(enemy, weapon, 0);
                                }
                            }
                        }
                    };
                });

            var knitFleshSpell = ModManager.RegisterNewSpell("Knit Flesh", 2, (spellId, spellcaster, spellLevel, inCombat, spellInformation) =>
            {
                return Spells.CreateModern(IllustrationName.Heal, "Knit Flesh",
                        [ShifterTrait, Trait.Focus, Trait.Transmutation, Trait.Healing],
                        "You alter your flesh to close wounds and heal damaged organs.",
                        $"You regain {(spellLevel - 1) * 8} Hit Points.",
                        Target.Self(), spellLevel, null)
                    .WithSoundEffect(SfxName.MinorHealing)
                    .WithActionCost(1)
                    .WithEffectOnEachTarget(async (CombatAction spell, Creature self, Creature target, CheckResult result) =>
                    {
                        await self.HealAsync($"{(spellLevel - 1) * 8}", spell);
                    });
            });

            yield return new TrueFeat(knitFleshFeat, 4, "Your expertise at changing your for allows you to heal wounds.", "You gain the {i}knit flesh{/i} focus spell and a focus pool of 1 Focus Point.", [ShifterTrait, Trait.ClassFeat])
                .WithOnSheet((CalculatedCharacterSheetValues sheet) =>
                {
                    sheet.SetProficiency(Trait.Spell, Proficiency.Trained);
                    sheet.AddFocusSpellAndFocusPoint(ShifterTrait, Ability.Wisdom, knitFleshSpell);
                }).WithRulesBlockForSpell(knitFleshSpell, ShifterTrait).WithIllustration(IllustrationName.Heal);

            yield return new TrueFeat(smokeyShiftFeat, 4, "You can transform in a dramatic cloud of smoke.", "When you Shift, you can choose to release a cloud of smoke, which fills up all squares in a 5-foot emanation. All creatures within the smoke become concealed, and all creatures outside the smoke become concealed to creatures within it. The smoke remains for 3 rounds, during which time you can't Smokey Shift again.", [ShifterTrait, Trait.ClassFeat])
              .WithOnCreature((sheet, creature) =>
              {
                  creature.AddQEffect(new()
                  {
                      AfterYouTakeAction = async (QEffect effect, CombatAction action) =>
                      {
                          if (action.ActionId != ShiftID || effect.Owner.QEffects.Any(effect => effect.Name == "Smokey Shift"))
                          {
                              return;
                          }

                          if (!await effect.Owner.Battle.AskForConfirmation(effect.Owner, IllustrationName.ObscuringMist, "Do you want to use Smokey Shift?", "Yes", "No"))
                          {
                              return;
                          }

                          var effects = new List<TileQEffect>();

                          var tile = effect.Owner.Occupies;
                          var currentTileEffect = new TileQEffect(effect.Owner.Occupies)
                          {
                              StateCheck = delegate
                              {
                                  tile.FoggyTerrain = true;
                              },
                              Illustration = IllustrationName.Fog,
                              ExpiresAt = ExpirationCondition.Never
                          };

                          effects.Add(currentTileEffect);
						  tile.AddQEffect(currentTileEffect);

                          foreach (var edge in effect.Owner.Occupies.Neighbours)
                          {
                              TileQEffect item = new TileQEffect(edge.Tile)
                              {
                                  StateCheck = delegate
                                  {
                                      edge.Tile.FoggyTerrain = true;
                                  },
                                  Illustration = IllustrationName.Fog,
                                  ExpiresAt = ExpirationCondition.Never
                              };

                              effects.Add(item);
                              edge.Tile.AddQEffect(item);
                          }

                          effect.Owner.AddQEffect(new QEffect("Smokey Shift", "Your previous smoke cloud is still active. You can't Smokey Shift again until it dissipates.", ExpirationCondition.ExpiresAtStartOfSourcesTurn, effect.Owner, IllustrationName.ObscuringMist)
                          {
                              WhenExpires = (QEffect smokeyShiftCountdownEffect) =>
                              {
                                  foreach (TileQEffect item in effects)
                                  {
                                      item.ExpiresAt = ExpirationCondition.Immediately;
                                  }
                              }
                          }.WithExpirationAtStartOfSourcesTurn(effect.Owner, 2));
                      }
                  });
              });

            yield return new TrueFeat(selectPreyFeat, 4, "You single out an enemy to focus all of your attention on.", "Select one foe as your prey, which lasts until they are defeated, flee, or the encounter ends. \n\nAny time you hit that enemy with a weapon or unarmed attack, you gain a circumstance bonus to the Strike's damage equal to the number of damage dice your weapon or unarmed attack deals.\n\nIf you attack a creature other than your prey opponent, you take a circumstance penalty to damage equal to the number of damage dice your weapon or unarmed attack deals.", [ShifterTrait, Trait.ClassFeat, Trait.UnaffectedByConcealment])
              .WithActionCost(1)
              .WithOnCreature((sheet, creature) =>
              {
                  creature.AddQEffect(new QEffect()
                  {
                      Name = "Select Prey",
                      ProvideMainAction = (qfTechnical =>
                      {
                          return new ActionPossibility(new CombatAction(creature, IllustrationName.HuntPrey, "Select Prey", [Trait.Basic, ShifterTrait], "Select one foe as your prey, which lasts until they are defeated, flee, or the encounter ends. \n\nAny time you hit that enemy with a weapon or unarmed attack, you gain a circumstance bonus to the Strike's damage equal to the number of damage dice your weapon or unarmed attack deals.\n\nIf you attack a creature other than your prey opponent, you take a circumstance penalty to damage equal to the number of damage dice your weapon or unarmed attack deals.", Target.Ranged(100))
                                .WithActionCost(1)
                                .WithEffectOnChosenTargets(async (spell, user, targets) =>
                                {
                                    Creature target = targets.ChosenCreature;

                                    user.AddQEffect(new QEffect()
                                    {
                                        Name = $"Select Prey",
                                        Owner = user,
                                        Illustration = IllustrationName.HuntPrey,
                                        Description = "Stalking " + target.Name + ".\nYou gain a bonus to damage when targeting your prey and a penalty when targeting anyone else.",
                                        PreventTakingAction = newAttack => newAttack.Name != "Select Prey" ? null : "You are already stalking your prey.",
                                        BonusToDamage = ((effect, action, defender) =>
                                        {
                                            if (!action.HasTrait(Trait.Strike))
                                            {
                                                return null;
                                            }

                                            String count = action.TrueDamageFormula.ToString();
                                            if (count.Length >= 3)
                                            {
                                                int DmgDiceNumber = Int32.Parse(count.Substring(0, 1));

                                                if (defender == target)
                                                {
                                                    if (!action.HasTrait(Trait.Melee))
                                                    {
                                                        return null;
                                                    }

                                                    return new Bonus(DmgDiceNumber, BonusType.Circumstance, "select prey");
                                                }
                                                else
                                                {
                                                    return new Bonus(-DmgDiceNumber, BonusType.Circumstance, "select prey");
                                                }
                                            }
                                            else return null;

                                        }),
                                        ExpiresAt = ExpirationCondition.Never,
                                        StateCheck = Qfduel =>
                                        {
                                            if (!target.Alive)
                                            {
                                                Qfduel.ExpiresAt = ExpirationCondition.Immediately;
                                            }
                                        }
                                    });
                                }));
                      }
                    )
                  });
              });

            /*yield return new TrueFeat(quickShiftFeat, 4, "You can focus your powers to quickly take on another form.", "Once per day, you can Shift as a free action.", [ShifterTrait, Trait.ClassFeat])
              .WithActionCost(0)
              .WithOnCreature(creature =>
              {
                  creature.AddQEffect(new QEffect("Quick Shift", "Once per day, you can Shift as a free action.")
                  {
                      ProvideMainAction = (QEffect quickShiftQEffect) =>
                      {
                            var user = quickShiftQEffect.Owner;

                            if (user.Possibilities == null || user.Possibilities.Sections == null)
                            {
                                return null;
                            }

                            var shiftSection = user.Possibilities.Sections.Find(section => section.Name == "Shift");

                            if (shiftSection == null || shiftSection.Possibilities.Count == 0)
                            {
                                return null;
                            }

                            var modifiedList = new List<Possibility>();

                            foreach (var action in shiftSection.CreateIActions(false))
                            {
                                if (action == null || action.Action == null)
                                {
                                    continue;
                                }
                                var modifiedAction = action.Action;
                                modifiedAction.ActionCost--;
                                modifiedList.Add(new ActionPossibility(modifiedAction));
                            }

                            return new SubmenuPossibility(IllustrationName.Haste, "Quick Shift")
                            {
                                Subsections =
                                {
                                    new PossibilitySection("Quick Shift"){ Possibilities = modifiedList }
                                }
                            };
                      }
                  });
              });*/

            #endregion

            #region Level 6 Feats

            yield return new TrueFeat(birdFormFeat, 6, "You grow the wings of a bird.", "You can Shift into bird form. While in bird form, you gain the following benefits:\n\n    1. You can make ranged wind buffet unarmed attacks that deal 1d6 bludgeoning damage, have the forceful and scatter 5 ft. traits, and have a range increment of 30 feet.\n\n    2. You gain a fly speed equal to your movement speed and have a +5-foot circumstance bonus to your speed.\n\n    3. You gain the Powerful Beat apex action.", [ShifterTrait, FormTrait]) { }
                .WithIllustration(IllustrationName.Bird256)
                .WithRulesBlockForCombatAction(PowerfulBeat)
                .WithOnCreature((Creature featUser) =>
                {
                    featUser.AddQEffect(new()
                    {
                        ProvideMainAction = (QEffect qEffect) =>
                        {
                            if (qEffect.Owner.QEffects.Any(effect => effect.Name == "Bird Form"))
                            {
                                return null;
                            }

                            return ((ActionPossibility)new CombatAction(qEffect.Owner, IllustrationName.Bird256, "Bird Form", [ShifterTrait, Trait.Morph, ShiftTrait], "You Shift into bird form. While in bird form, you gain the following benefits:\n\n    1. You can make ranged wind buffet unarmed attacks that deal 1d6 bludgeoning damage, have the forceful and scatter 5 ft. traits, and have a range increment of 30 feet.\n\n    2. You gain a fly speed equal to your movement speed and have a +5-foot circumstance bonus to your speed.\n\n    3. You gain the Powerful Beat apex action.", Target.Self())
                            { ShortDescription = "You grow the wings of a bird." }
                                .WithActionCost(1)
                                .WithSoundEffect(SfxName.AuraExpansion)
                                .WithActionId(ShiftID)
                                .WithEffectOnSelf(async (CombatAction unstable, Creature user) =>
                                {
                                    user.RemoveAllQEffects(effect => effect.Id == FormID);

                                    user.AddQEffect(new QEffect()
                                    {
                                        Id = QEffectId.Flying,
                                        Name = "Flying from Bird Form"
                                    });

                                    user.AddQEffect(new("Bird Form", "You have a fly speed equal to your movement speed and have a +5-foot circumstance bonus to your speed.", ExpirationCondition.Never, user, IllustrationName.Bird256)
                                    {
                                        Id = FormID,
                                        AdditionalUnarmedStrike = new Item(IllustrationName.AngelicWings, "wind buffet", Trait.Unarmed, Trait.Club, Trait.Forceful).WithWeaponProperties(new WeaponProperties("1d6", DamageKind.Bludgeoning).WithRangeIncrement(6).WithAdditionalSplashDamage(2)),
                                        ProvideMainAction = (QEffect actionQEffect) =>
                                        {
                                            if (actionQEffect.Owner.QEffects.FirstOrDefault((effect) => effect.Name == "Shifter Dedication") != null)
                                            {
                                                return null;
                                            }

                                            return (ActionPossibility)PowerfulBeat(actionQEffect.Owner);
                                        },
                                        BonusToAllSpeeds = (QEffect effect) => new Bonus(1, BonusType.Circumstance, "Bird Form", true),
                                        WhenExpires = (effect) =>
                                        {
                                            effect.Owner.RemoveAllQEffects(effectToRemove => effectToRemove.Name == "Flying from Bird Form");
                                        }
                                    });

                                })).WithPossibilityGroup("Shift");
                        }
                    });
                });

            yield return new TrueFeat(bloodFrenzyFeat, 6, "You become ravenous when exposed to the scent of blood.", "When you reduce a creature to 0 hit points, you become quickened for 1 round. You can use the additional action only to Strike, Stride, or Shift.", [ShifterTrait, Trait.ClassFeat])
                .WithOnCreature((Creature creature) =>
                {
                    creature.AddQEffect(new("Blood Frenzy", "When you reduce a creature to 0 hit points, you become quickened for 1 round. You can use the additional action only to Strike, Stride, or Shift.")
                    {
                        AfterYouDealDamage = async (Creature user, CombatAction action, Creature target) =>
                        {
                            if (target.HP <= 0)
                            {
                                user.AddQEffect(QEffect.Quickened((combatAction) => (combatAction.HasTrait(ShiftTrait) || combatAction.HasTrait(Trait.Move) || (combatAction.HasTrait(Trait.Strike) && (combatAction.Name.StartsWith("Strike") || combatAction.Name == "Throw"))) && combatAction.ActionCost == 1).WithExpirationAtStartOfOwnerTurn());
                            }
                        }
                    });
                });

            yield return new TrueFeat(knockdownFeat, 6, "You throw yourself at your enemies like an animal, knocking them to the ground.", "{b}Requirement{/b} Your last action was a successful unarmed Strike.\n\n{b}Effect{/b} You attempt to Trip the target. This doesn't apply or increase your multiple attack penalty.", [ShifterTrait, Trait.ClassFeat])
                .WithActionCost(1)
                .WithIllustration(IllustrationName.Trip)
                .WithPrerequisite((sheet) => sheet.Proficiencies.Get(Trait.Athletics) >= Proficiency.Trained, "You must be trained in Athletics.")
                .WithOnCreature((Creature creature) =>
                {
                    creature.AddQEffect(new(ExpirationCondition.Never)
                    {
                        ProvideMainAction = (QEffect effect) =>
                        {
                            var user = effect.Owner;

                            Creature? attackTarget = null;
                            Item? itemUsed = null;

                            var lastAction = user.Actions.ActionHistoryThisTurn.LastOrDefault();

                            if (lastAction != null && lastAction.HasTrait(Trait.Attack) && lastAction.Item != null && lastAction.Item.HasTrait(Trait.Unarmed)
                                && lastAction.CheckResult >= CheckResult.Success && lastAction.ChosenTargets.ChosenCreature != null)
                            {
                                attackTarget = lastAction.ChosenTargets.ChosenCreature;
                                itemUsed = lastAction.Item;
                            }

                            return (ActionPossibility)new CombatAction(user, IllustrationName.Trip, "Knockdown", [ShifterTrait], "{b}Requirement{/b} Your last action was a successful unarmed Strike.\n\n{b}Effect{/b} You attempt to Trip the target. This doesn't apply or increase your multiple attack penalty.",
                                Target.ReachWithAnyWeapon()
                                .WithAdditionalConditionOnTargetCreature(new TargetMustNotBeTwoSizesAboveYouCreatureTargetingRequirement())
                                .WithAdditionalConditionOnTargetCreature(new CombatManeuverCorporealityCreatureTargetingRequirement())
                                .WithAdditionalConditionOnTargetCreature((_, target) => target == attackTarget && itemUsed != null ? Usability.Usable : Usability.NotUsableOnThisCreature("not the target of your last action")))
                            { ShortDescription = "When you successfuly Strike a creature with an unarmed attack, you can use an action to Trip that creature without applying or increasing your multiple attack penalty." }
                            .WithActionCost(1)
                            .WithSoundEffect(SfxName.Trip)
                            .WithActionId(ActionId.Trip)
                            .WithActiveRollSpecification(new(TaggedChecks.SkillCheck(Skill.Athletics), Checks.DefenseDC(Defense.Reflex)))
                            .WithEffectOnEachTarget(async (CombatAction action, Creature user, Creature target, CheckResult result) =>
                            {
                                if (result == CheckResult.CriticalSuccess)
                                {
                                    await target.FallProne();

                                    if (!user.HasEffect(QEffectId.BrutalBully) || !user.HasEffect(QEffectId.Rage))
                                    {
                                        await CommonSpellEffects.DealDirectDamage(action, DiceFormula.FromText("1d6", "Falling damage"), target, CheckResult.CriticalSuccess, DamageKind.Bludgeoning);
                                    }
                                    else
                                    {
                                        await CommonSpellEffects.DealDirectDamage(new DamageEvent(action, target, CheckResult.CriticalSuccess,
                                        [
                                            new KindedDamage(DiceFormula.FromText("1d6", "Falling damage"), DamageKind.Bludgeoning),
                                            new KindedDamage(DiceFormula.FromText(user.Abilities.Strength.ToString(), "Brutal Bully"), DamageKind.Bludgeoning)
                                        ]));
                                    }
                                }
                                else if (result == CheckResult.Success)
                                {
                                    await target.FallProne();
                                }
                                else if (result == CheckResult.CriticalFailure)
                                {
                                    await user.FallProne();
                                }
                            });
                        }
                    });
                });

            yield return new TrueFeat(scorpionFormFeat, 6, "You grow a scorpion's stinger filled with venom.", "You can Shift into scorpion form. While in scorpion form, you gain the following benefits:\n\n    1. You can make stinger unarmed attacks that deal 1 piercing damage plus 1d4 poison damage and have the reach trait.\n\n    2. You gain the Attack of Opportunity reaction.\n\n    3. You gain the Inject Venom apex action.", [ShifterTrait, FormTrait]) { }
                .WithIllustration(IllustrationName.VenomousSnake256)
                .WithRulesBlockForCombatAction(InjectVenom)
                .WithOnCreature((Creature featUser) =>
                {
                    featUser.AddQEffect(new()
                    {
                        ProvideMainAction = (QEffect qEffect) =>
                        {
                            if (qEffect.Owner.QEffects.Any(effect => effect.Name == "Scorpion Form"))
                            {
                                return null;
                            }

                            return ((ActionPossibility)new CombatAction(qEffect.Owner, IllustrationName.VenomousSnake256, "Scorpion Form", [ShifterTrait, Trait.Morph, ShiftTrait], "You Shift into scorpion form. While in scorpion form, you gain the following benefits:\n\n    1. You can make stinger unarmed attacks that deal 1 piercing damage plus 1d4 poison damage and have the reach trait.\n\n    2. You gain the Attack of Opportunity reaction.\n\n    3. You gain the Inject Venom apex action.", Target.Self())
                            { ShortDescription = "You grow a scorpion's stinger filled with venom." }
                                .WithActionCost(1)
                                .WithSoundEffect(SfxName.AuraExpansion)
                                .WithActionId(ShiftID)
                                .WithEffectOnSelf(async (CombatAction unstable, Creature user) =>
                                {
                                    user.RemoveAllQEffects(effect => effect.Id == FormID);

                                    var aoo = QEffect.AttackOfOpportunity();
                                    aoo.Name = "Attack of Opportunity from Scorpion Form";
                                    user.AddQEffect(aoo);

                                    user.AddQEffect(new("Scorpion Form", "You have the Attack of Opportunity reaction.", ExpirationCondition.Never, user, IllustrationName.GiantDragonfly)
                                    {
                                        Id = FormID,
                                        AdditionalUnarmedStrike = new Item(IllustrationName.Spear, "stinger", Trait.Unarmed, Trait.Pick, Trait.Reach).WithWeaponProperties(new WeaponProperties("1d4", DamageKind.Poison).WithAdditionalDamage("1", DamageKind.Piercing)),
                                        ProvideMainAction = (QEffect actionQEffect) =>
                                        {
                                            if (actionQEffect.Owner.QEffects.FirstOrDefault((effect) => effect.Name == "Shifter Dedication") != null)
                                            {
                                                return null;
                                            }

                                            return (ActionPossibility)InjectVenom(actionQEffect.Owner);
                                        },
                                        WhenExpires = (effect) =>
                                        {
                                            effect.Owner.RemoveAllQEffects(effectToRemove => effectToRemove.Name == "Attack of Opportunity from Scorpion Form");
                                        }
                                    });
                                })).WithPossibilityGroup("Shift");
                        }
                    });
                });

            yield return new TrueFeat(terrifyingShiftFeat, 6, "Your shifts are accompanied by shouts, growls, and other inhuman screeches.", "When you Shift, you can Demoralize an enemy. You don't take a penalty to this check for not sharing a language with the target.", [ShifterTrait, Trait.ClassFeat])
                .WithOnCreature((Creature creature) =>
                {
                    creature.AddQEffect(new("Resilient Shift", "When you Shift, you can Demoralize an enemy. You don't take a penalty to this check for not sharing a language with the target.")
                    {
                        AfterYouTakeAction = async (QEffect effect, CombatAction action) =>
                        {
                            if (action.ActionId != ShiftID || effect.UsedThisTurn)
                            {
                                return;
                            }

                            var user = effect.Owner;
                            effect.Owner.AddQEffect(new QEffect()
                            {
                                Innate = true,
                                Id = QEffectId.IntimidatingGlare
                            }.WithExpirationEphemeral());

                            var demoralize = CommonCombatActions.Demoralize(user);
                            demoralize.WithActionCost(0);

                            await user.Battle.GameLoop.FullCast(demoralize);
                        }
                    });
                });

            #endregion

            #region Level 8 Feats

            var callAnimalSpell = ModManager.RegisterNewSpell("Call Animal", 4, (spellId, spellcaster, spellLevel, inCombat, spellInformation) =>
            {
                var callAnimal = Level1Spells.LoadModernSpell(SpellId.SummonAnimal, spellcaster, spellLevel, inCombat, spellInformation);
                callAnimal.Name = "Call Animal";
                callAnimal.Traits.Remove(Trait.Arcane);
                callAnimal.Traits.Remove(Trait.Primal);
                callAnimal.Traits.AddRange([ShifterTrait, Trait.Focus]);

                return callAnimal;
            });

            yield return new TrueFeat(callAnimalFeat, 8, "Your ability to communicate with animals allows you to summon them to your side during battle.", "You gain the {i}call animal{/i} focus spell and a focus pool of 1 Focus Point.", [ShifterTrait, Trait.ClassFeat])
                .WithOnSheet((CalculatedCharacterSheetValues sheet) =>
                {
                    sheet.SetProficiency(Trait.Spell, Proficiency.Trained);
                    sheet.AddFocusSpellAndFocusPoint(ShifterTrait, Ability.Wisdom, callAnimalSpell);
                }).WithRulesBlockForSpell(callAnimalSpell, ShifterTrait).WithIllustration(IllustrationName.SummonAnimal);

            yield return new TrueFeat(graspingClawsFeat, 8, "You have an instinctual urge to grab your foes.", "{b}Requirement{/b} Your last action was a successful unarmed Strike.\n\n{b}Effect{/b} You attempt to Grab the target. This doesn't apply or increase your multiple attack penalty.", [ShifterTrait, Trait.ClassFeat])
                .WithActionCost(1)
                .WithIllustration(IllustrationName.Grapple)
                .WithPrerequisite((sheet) => sheet.Proficiencies.Get(Trait.Athletics) >= Proficiency.Trained, "You must be trained in Athletics.")
                .WithOnCreature((Creature creature) =>
                {
                    creature.AddQEffect(new(ExpirationCondition.Never)
                    {
                        ProvideMainAction = (QEffect effect) =>
                        {
                            var user = effect.Owner;

                            Creature? attackTarget = null;
                            Item? itemUsed = null;

                            var lastAction = user.Actions.ActionHistoryThisTurn.LastOrDefault();

                            if (lastAction != null && lastAction.HasTrait(Trait.Attack) && lastAction.Item != null && lastAction.Item.HasTrait(Trait.Unarmed)
                                && lastAction.CheckResult >= CheckResult.Success && lastAction.ChosenTargets.ChosenCreature != null)
                            {
                                attackTarget = lastAction.ChosenTargets.ChosenCreature;
                                itemUsed = lastAction.Item;
                            }
                            
                            return (ActionPossibility)new CombatAction(user, IllustrationName.Grapple, "Grab", [ShifterTrait], "{b}Requirement{/b} Your last action was a successful unarmed Strike.\n\n{b}Effect{/b} You attempt to Grapple the target. This doesn't apply or increase your multiple attack penalty.",
                                Target.ReachWithAnyWeapon().WithAdditionalConditionOnTargetCreature(new TargetMustNotBeTwoSizesAboveYouCreatureTargetingRequirement())
                                .WithAdditionalConditionOnTargetCreature(new CombatManeuverCorporealityCreatureTargetingRequirement())
                                .WithAdditionalConditionOnTargetCreature(new GrappleCreatureTargetingRequirement())
                                .WithAdditionalConditionOnTargetCreature((_, target) => target == attackTarget && itemUsed != null ? Usability.Usable : Usability.NotUsableOnThisCreature("not the target of your last action")))
                            { ShortDescription = "When you successfuly Strike a creature with an unarmed attack, you can use an action to Grapple that creature without applying or increasing your multiple attack penalty." }
                            .WithActionCost(1)
                            .WithSoundEffect(SfxName.Grapple)
                            .WithActionId(ActionId.Grapple)
                            .WithActiveRollSpecification(new(TaggedChecks.SkillCheck(Skill.Athletics), Checks.DefenseDC(Defense.Fortitude)))
                            .WithEffectOnEachTarget(async (CombatAction action, Creature user, Creature target, CheckResult result) =>
                            {
                                await Possibilities.Grapple(user, target, result);
                            });
                        }
                    });
                });
            
            yield return new TrueFeat(resilientShiftFeat, 8, "You can make your skin hard and scaley when you Shift.", "When you Shift, you gain resistance to physical damage equal to half your level until your next turn.", [ShifterTrait, Trait.ClassFeat])
                .WithOnCreature((Creature creature) =>
                {
                    creature.AddQEffect(new("Resilient Shift", $"When you Shift, you gain resistance {creature.Level / 2} to physical damage until your next turn.")
                    {
                        AfterYouTakeAction = async (QEffect effect, CombatAction action) =>
                        {
                            if (action.ActionId != ShiftID || effect.UsedThisTurn)
                            {
                                return;
                            }

                            var user = effect.Owner;

                            user.AddQEffect(new QEffect("Resilient Shift", $"You have resistance {user.Level / 2} to physical damage.", ExpirationCondition.ExpiresAtStartOfSourcesTurn, user, IllustrationName.Shield));
                            user.AddQEffect(QEffect.DamageResistance(DamageKind.Bludgeoning, user.Level / 2).WithExpirationAtStartOfOwnerTurn());
                            user.AddQEffect(QEffect.DamageResistance(DamageKind.Piercing, user.Level / 2).WithExpirationAtStartOfOwnerTurn());
                            user.AddQEffect(QEffect.DamageResistance(DamageKind.Slashing, user.Level / 2).WithExpirationAtStartOfOwnerTurn());

                            effect.UsedThisTurn = true;
                        }
                    });
                });

            yield return new TrueFeat(violentShiftFeat, 8, "You lash out and claw at your foes when you shift.", "When you Shift for the first time each turn, you deal 2d4 slashing damage to adjacent enemies, with a basic Reflex save. This damage increases to 3d4 at level 12, 4d4 at level 16, and to 5d4 at level 20.", [ShifterTrait, Trait.ClassFeat])
                .WithOnCreature((Creature creature) =>
                {
                    creature.AddQEffect(new("Violent Shift", $"When you Shift for the first time each turn, you deal {creature.Level / 4}d4 slashing damage to adjacent enemies, with a basic Reflex save.")
                    {
                        AfterYouTakeAction = async (QEffect effect, CombatAction action) =>
                        {
                            if (action.ActionId != ShiftID || effect.UsedThisTurn)
                            {
                                return;
                            }

                            var user = effect.Owner;

                            var enemiesInRange = user.Battle.AllCreatures.Where(cr => cr.DistanceTo(user) <= 1 && cr != user && !cr.FriendOf(user)).ToList();

                            if (enemiesInRange.Count <= 0)
                            {
                                return;
                            }

                            var shiftEffect = new List<Tile>();
                            foreach (Edge item in user.Occupies.Neighbours.ToList())
                            {
                                shiftEffect.Add(item.Tile);
                            }
                            await CommonAnimations.CreateConeAnimation(user.Battle, user.Occupies.ToCenterVector(), shiftEffect, 25, ProjectileKind.Cone, IllustrationName.DragonClaws);

                            foreach (Creature target in enemiesInRange)
                            {
                                CheckResult checkResult = await CommonSpellEffects.RollSavingThrowAsync(target, action, Defense.Reflex, user.ClassDC(ShifterTrait));
                                await CommonSpellEffects.DealBasicDamage(action, user, target, checkResult, $"{user.Level / 4}d4", DamageKind.Slashing);
                            }

                            effect.UsedThisTurn = true;
                        }
                    });
                });

			#endregion

			#region Level 10 Feats

			yield return new TrueFeat(perfumedShiftFeat, 10, "You release a pleasent, flowery scent when you shift.", "When you Shift for the first time each turn, allies within 15 feet of you gain temporary hit points equal to half your level.", [ShifterTrait, Trait.ClassFeat])
	            .WithOnCreature((Creature creature) =>
	            {
		            creature.AddQEffect(new("Perfumed Shift", $"When you Shift for the first time each turn, allies within 15 feet of you gain {creature.Level / 2} temporary hit points.")
		            {
			            AfterYouTakeAction = async (QEffect effect, CombatAction action) =>
			            {
				            if (action.ActionId != ShiftID || effect.UsedThisTurn)
				            {
					            return;
				            }

							var alliesInRange = effect.Owner.Battle.AllCreatures.Where((creature) => creature.FriendOf(effect.Owner) && creature.DistanceTo(effect.Owner) <= 15);

							await CommonAnimations.CreateConeAnimation(effect.Owner.Battle, effect.Owner.Space.CenterVector, effect.Owner.Battle.Map.AllTiles.Where((tile) => tile.DistanceTo(effect.Owner.Occupies) <= 3).ToList(), 25, ProjectileKind.Cone, IllustrationName.BlessCircle);

							foreach (var ally in alliesInRange)
							{
								if (ally.HP > 0)
								{
									ally.GainTemporaryHP(effect.Owner.Level / 2);
								}
							}

							effect.UsedThisTurn = true;
			            }
		            });
	            });

			yield return new TrueFeat(shifterTerrifyingHowlFeat, 10, "You unleash a terrifying howl.", "Attempt Intimidation checks to Demoralize each enemy within 30 feet. Regardless of the results of your checks, each enemy is then temporarily immune to Terrifying Howl for the rest of the encounter.", [Trait.Auditory, ShifterTrait, Trait.ClassFeat])
                .WithActionCost(1)
                //.WithPrerequisite(FeatName.IntimidatingGlare, "Intimidating Glare")
                .WithEquivalent((sheet) => sheet.HasFeat(FeatName.TerrifyingHowl) ? true : false)
                .WithPermanentQEffect(null, (QEffect qf) =>
		        {
			        qf.ProvideMainAction = (QEffect qEffect) => qf.Owner.HasEffect(QEffectId.Rage) ? new ActionPossibility(new CombatAction(qEffect.Owner, IllustrationName.DazzlingDisplay, "Terrifying Howl", [Trait.Auditory, Trait.Basic], "Attempt Intimidation checks to Demoralize each enemy within 30 feet. Regardless of the results of your checks, each enemy is then immune to Terrifying Howl for the rest of the encounter.", Target.EnemiesOnlyTargetedEmanation(6)).WithActionCost(1).WithActionId(ActionId.TerrifyingHowl).WithEffectOnChosenTargets(async delegate (CombatAction spell, Creature caster, ChosenTargets targets)
			        {
				        int uses = 0;
				        foreach (Creature target in targets.ChosenCreatures)
				        {
					        CombatAction combatAction = CommonCombatActions.Demoralize(caster).WithActionCost(0);
					        combatAction.Traits.Add(Trait.Rage);
					        combatAction.ChosenTargets = ChosenTargets.CreateSingleTarget(target);
					        if ((bool)combatAction.CanBeginToUse(caster) && combatAction.Target is CreatureTarget creatureTarget && (bool)creatureTarget.IsLegalTarget(caster, target) && !target.QEffects.Any((QEffect fct) => fct.Id == QEffectId.ImmunityToTargeting && (ActionId)fct.Tag == ActionId.TerrifyingHowl))
					        {
						        await combatAction.AllExecute();
						        uses++;
						        target.AddQEffect(QEffect.ImmunityToTargeting(ActionId.TerrifyingHowl));
					        }
				        }

				        if (uses == 0)
				        {
					        spell.RevertRequested = true;
					        caster.Overhead("no targets", Color.White, "You cannot use Terrifying Howl because you were unable to Demoralize anyone within 30 feet, or the enemies were immune to Terrifying Howl.");
				        }
			        })).WithPossibilityGroup("Abilities") : null;
		        });

			#endregion

			#region Level 12 Feats

			yield return new TrueFeat(beastSensesFeat, 12, "You have the scent of a hound and the eyes of a hawk.", "You can see invisible creatures.\n\nYou don't need to succeed at a flat check to target concealed creatures. You're not flat-footed to creatures that are hidden from you (unless you're flat-footed to them for reasons other than the hidden condition), and you need only a successful DC 5 flat check to target a hidden creature. In addition, you aren't flat-footed to hidden, undetected, or flanking creatures of your level or lower.", [ShifterTrait, Trait.ClassFeat], null)
	            .WithIllustration(IllustrationName.SeeInvisibility)
                .WithOnCreature((creature) =>
	            {
		            creature.AddQEffect(new()
		            {
			            Innate = true,
			            Id = QEffectId.DenyAdvantage
		            });

		            creature.AddQEffect(new()
		            {
			            Innate = true,
			            Id = QEffectId.BlindFight
		            });

		            creature.AddQEffect(new("Beast Senses", "You can see invisible creatures, You don't need to succeed at a flat check to target concealed creatures. You're not flat-footed to creatures that are hidden from you, and you need only a successful DC 5 flat check to target a hidden creature. You aren't flat-footed to hidden, undetected, or flanking creatures of your level or lower.")
		            {
			            Innate = true,
			            Id = QEffectId.SeeInvisibility
		            });
	            });

			yield return new TrueFeat(medusaFormFeat, 12, "Your hair turns into snakes and your sight turns enemies to stone.", "You can Shift into medusa form. While in medusa form, you gain the following benefits:\n\n    1. You can make hair bite unarmed attacks that deal 1d4 piercing damage plus 1 poison damage and have the agile, finesse, and deadly d6 traits.\n\n    2. When an enemy ends their turn adjacent to you, you can make a hair bite attack against them as a reaction.\n\n    3. You gain the Petrify apex action.", [ShifterTrait, FormTrait]) { }
				.WithIllustration(IllustrationName.AnimalFormSnake)
				.WithRulesBlockForCombatAction(Petrify)
				.WithOnCreature((Creature featUser) =>
				{
					featUser.AddQEffect(new()
					{
						ProvideMainAction = (QEffect qEffect) =>
						{
							if (qEffect.Owner.QEffects.Any(effect => effect.Name == "Medusa Form"))
							{
								return null;
							}

							return ((ActionPossibility)new CombatAction(qEffect.Owner, IllustrationName.AnimalFormSnake, "Medusa Form", [ShifterTrait, Trait.Morph, ShiftTrait], "You can Shift into medusa form. While in medusa form, you gain the following benefits:\n\n    1. You can make hair bite unarmed attacks that deal 1d6 piercing damage plus 1 poison damage and have the agile, finesse, and deadly d6 traits.\n\n    2. When an enemy ends their turn adjacent to you, you can make a hair bite attack against them as a reaction.\n\n    3. You gain the Petrify apex action.", Target.Self())
							{ ShortDescription = "Your hair turns into snakes and your sight turns enemies into stone." }
								.WithActionCost(1)
								.WithSoundEffect(SfxName.AuraExpansion)
								.WithActionId(ShiftID)
								.WithEffectOnSelf(async (CombatAction unstable, Creature user) =>
								{
									user.RemoveAllQEffects(effect => effect.Id == FormID);
									
									user.AddQEffect(new("Medusa Form", "When an enemy ends their turn adjacent to you, you can make a hair bite attack against them as a reaction.", ExpirationCondition.Never, user, IllustrationName.AnimalFormSnake)
									{
										Id = FormID,
										AdditionalUnarmedStrike = new Item(IllustrationName.AnimalFormSnake, "hair bite", Trait.Unarmed, Trait.Spear, Trait.Agile, Trait.Finesse, Trait.DeadlyD6).WithWeaponProperties(new WeaponProperties("1d4", DamageKind.Piercing).WithAdditionalDamage("1", DamageKind.Poison)),
										ProvideMainAction = (QEffect actionQEffect) =>
										{
											if (actionQEffect.Owner.QEffects.FirstOrDefault((effect) => effect.Name == "Shifter Dedication") != null)
											{
												return null;
											}

											return (ActionPossibility)Petrify(actionQEffect.Owner);
										},
                                        StateCheck = (qEffect) =>
                                        {
                                            foreach (var enemy in qEffect.Owner.Battle.AllCreatures)
                                            {
                                                if (!qEffect.Owner.EnemyOf(enemy) || !enemy.IsAdjacentTo(qEffect.Owner))
                                                {
													continue;
                                                }

                                                enemy.AddQEffect(new()
                                                {
                                                    Source = qEffect.Owner,
                                                    ExpiresAt = ExpirationCondition.Ephemeral,
                                                    EndOfYourTurnBeneficialEffect = async (effect, creature) =>
                                                    {
                                                        if (effect.Source == null)
                                                        {
                                                            return;
                                                        }

														var weapon = effect.Source.Weapons.FirstOrDefault((wea) => wea.Name.Contains("hair bite"));

                                                        if (weapon == null)
                                                        {
                                                            return;
                                                        }

														var riposte = user.CreateStrike(weapon, 0);
														riposte.WithActionCost(0);

                                                        if (riposte.CanBeginToUse(user) && await effect.Source.AskToUseReaction($"{creature.Name} has ended its turn next to {effect.Source.Name}. Make a hair bite Strike?"))
                                                        {
                                                            await user.MakeStrike(creature, weapon, 0);
                                                        }
                                                    }
                                                });
											}
                                        }
									});
								})).WithPossibilityGroup("Shift");
						}
					});
				});

            yield return new TrueFeat(spiderFormFeat, 12, "Your jaws turn to mandibles and your body creates webbing.", "You can Shift into spider form. While in spider form, you gain the following benefits:\n\n    1. You can make mandible unarmed attacks that deal 1d6 piercing damage and afflict enemies they damage with Black Tarantula Venom.\n\n    2. You gain the Lay Webs action.\n\n    3. You gain the Shoot Webs apex action.", [ShifterTrait, FormTrait]) { }
                .WithIllustration(IllustrationName.GiantSpider)
                .WithRulesBlockForCombatAction(ShootWebs)
                .WithOnCreature((Creature featUser) =>
                {
                    featUser.AddQEffect(new()
                    {
                        ProvideMainAction = (QEffect qEffect) =>
                        {
                            if (qEffect.Owner.QEffects.Any(effect => effect.Name == "Spider Form"))
                            {
                                return null;
                            }

                            return ((ActionPossibility)new CombatAction(qEffect.Owner, IllustrationName.GiantSpider, "Spider Form", [ShifterTrait, Trait.Morph, ShiftTrait], "You can Shift into spider form. While in spider form, you gain the following benefits:\n\n    1. You can make mandible unarmed attacks that deal 1d6 piercing damage and afflict enemies they damage with Black Tarantula Venom.\n\n    2. You gain the Lay Webs action.\n\n    3. You gain the Shoot Webs apex action.", Target.Self())
                            { ShortDescription = "Your jaws turn to mandibles and your body creates webbing." }
                                .WithActionCost(1)
                                .WithSoundEffect(SfxName.AuraExpansion)
                                .WithActionId(ShiftID)
                                .WithEffectOnSelf(async (_, user) =>
                                {
                                    user.RemoveAllQEffects(effect => effect.Id == FormID);

                                    var venomEffect = Affliction.CreateInjuryQEffect(new Affliction(QEffectId.GiantSpiderVenom, "Black tarantula venom", user.ClassDC(ShifterTrait), "{b}Stage 1{/b} 2d8 poison damage, clumsy 1, and enfeebled 1; {b}Stage 2{/b} 3d8 poison damage, clumsy 2, and enfeebled 2; {b}Stage 3{/b} 4d8 poison damage, clumsy 2, and enfeebled 2; {b}Stage 4{/b} 4d8 poison damage, clumsy 3, and enfeebled 3", 4, (int stage) =>
                                    {
                                        switch (stage)
                                        {
                                            case 1:
                                                return "2d8";
                                            case 2:
                                                return "3d8";
                                            case 3:
                                                return "4d8";
                                            case 4:
                                                return "4d8";
                                            default:
                                                throw new Exception("Unknown stage.");
                                        }
                                    }, (QEffect qf) =>
                                    {
                                        if (qf.Value == 1)
                                        {
                                            qf.Owner.AddQEffect(QEffect.Enfeebled(1).WithExpirationEphemeral());
                                            qf.Owner.AddQEffect(QEffect.Clumsy(1).WithExpirationEphemeral());
                                        }
                                        else if (qf.Value >= 4)
                                        {
                                            qf.Owner.AddQEffect(QEffect.Enfeebled(3).WithExpirationEphemeral());
                                            qf.Owner.AddQEffect(QEffect.Clumsy(3).WithExpirationEphemeral());
                                        }
                                        else
                                        {
                                            qf.Owner.AddQEffect(QEffect.Enfeebled(2).WithExpirationEphemeral());
                                            qf.Owner.AddQEffect(QEffect.Clumsy(2).WithExpirationEphemeral());
                                        }
                                    }));
                                    venomEffect.Id = FormID;
                                    user.AddQEffect(venomEffect);

                                    user.AddQEffect(new("Spider Form", "Your jaws turn to mandibles and your body creates webbing.", ExpirationCondition.Never, user, IllustrationName.GiantSpider)
                                    {
                                        Id = FormID,
                                        StateCheck = async (effect) =>
                                        {
                                            effect.Owner.AddQEffect(new(ExpirationCondition.Ephemeral)
                                            {
                                                Id = QEffectId.IgnoresWeb
                                            });
                                        },
                                        AdditionalUnarmedStrike = new Item(IllustrationName.Jaws, "mandibles", Trait.Unarmed, Trait.Brawling, Trait.AddsInjuryPoison).WithWeaponProperties(new WeaponProperties("1d6", DamageKind.Piercing)),
                                        ProvideMainAction = (QEffect actionQEffect) =>
                                        {
                                            if (actionQEffect.Owner.QEffects.FirstOrDefault((effect) => effect.Name == "Shifter Dedication") != null)
                                            {
                                                return null;
                                            }

                                            return (ActionPossibility)ShootWebs(actionQEffect.Owner);
                                        },
                                        ProvideActionIntoPossibilitySection = (QEffect actionQEffect, PossibilitySection section) =>
                                        {
                                            if (section.PossibilitySectionId != PossibilitySectionId.MainActions)
                                            {
                                                return null;
                                            }

                                            return (ActionPossibility)new CombatAction(actionQEffect.Owner, new SideBySideIllustration(IllustrationName.Spiderweb1, IllustrationName.Walk), "Lay Webs", [Trait.Move, Trait.Basic], "You stride, creating webbing on all spaces you move through. Each creature that enters the web must make an Reflex save against your Shifter DC or become grabbed by the webbing. Creatures that critically fail become restrained.", Target.Self()) { ShortDescription = "Stride, creating webs on all spaces you move through." }
                                            .WithActionCost(1)
                                            .WithSoundEffect(SfxName.Grease)
                                            .WithEffectOnSelf(async (action, creature) =>
                                            {
                                                creature.AddQEffect(new QEffect(ExpirationCondition.Never)
                                                {
                                                    Name = "LayWebCreateWeb",
                                                    AfterYouMoveOneSquare = async (effect, _, style, tile, _) =>
                                                    {
                                                        if (style == null)
                                                        {
                                                            return;
                                                        }

                                                        CreateWebEffect(effect.Owner, [tile]);
                                                    },
                                                    CountsAsABuff = true
                                                });

                                                var result = await creature.StrideAsync("Choose where to Stride.", allowCancel: true, allowPass: true);

                                                if (!result)
                                                {
                                                    creature.Actions.RevertExpendingOfResources(action.ActuallySpentActions, action);
                                                }

                                                creature.RemoveAllQEffects((eff) => eff.Name == "LayWebCreateWeb");
                                            });
                                        },
                                    });
                                })).WithPossibilityGroup("Shift");
                        }
                    });
                });

            #endregion

            #region Level 14 Feats

            yield return new TrueFeat(enlargeFeat, 14, "You can modify your body to take on monstrous proportions.", "You become large and gain a reach of 10 feet. You can Dismiss this effect.", [ShifterTrait, Trait.ClassFeat, Trait.Polymorph, Trait.Concentrate])
				.WithActionCost(1)
                .WithIllustration(IllustrationName.Enlarge)
				.WithOnCreature((creature) =>
				{
					creature.AddQEffect(new()
					{
						ProvideActionIntoPossibilitySection = (effect, possibilitySection) =>
						{
							if (possibilitySection.PossibilitySectionId != PossibilitySectionId.MainActions)
							{
								return null;
							}

							return (ActionPossibility)new CombatAction(effect.Owner, IllustrationName.Enlarge, "Enlarge", [ShifterTrait, Trait.Polymorph, Trait.Concentrate], "You become large and gain a reach of 10 feet. You can Dismiss this effect.", Target.Self().WithAdditionalRestriction((cre) => cre.HasTrait(Trait.Large) || cre.HasTrait(Trait.Huge) || cre.HasTrait(Trait.Gargantuan) ? "You must not be Large already." : null))
							.WithActionCost(1)
							.WithSoundEffect(SfxName.ExoskeletonExtrude)
                            .WithEffectOnSelf(async (action, user) =>
                            {
                                var enlarge = await SizeChangeRules.EnlargeCreature(user, user, Size.Large, IllustrationName.Enlarge, "Enlarged (Shifter)", "You are Large.");
                                
                                if (enlarge != null)
                                {
                                    enlarge.Dispellable = new DispelInformation(action);
                                    enlarge.ProvideActionIntoPossibilitySection = (QEffect effect, PossibilitySection section) => (section.PossibilitySectionId == PossibilitySectionId.OtherManeuvers) ? new ActionPossibility(new CombatAction(effect.Owner, new TintedIllustration(IllustrationName.Enlarge, Color.Gray), "Dismiss Enlarge", [Trait.Concentrate], "Return to your original size.", Target.Self()).WithEffectOnSelf(delegate
                                    {
                                        effect.ExpiresAt = ExpirationCondition.Immediately;
                                    })) : null;
								}
							});
						}
					});
				});

            yield return new TrueFeat(sharedShiftFeat, 14, "Your presense mutates your allies.", "When you Shift, you can cause an ally within 30 feet to temporarily gain a bestial form. The chosen ally's strikes deal an additional 1d6 damage for 1 round. This damage increases to 2d6 at level 19.", [ShifterTrait, Trait.ClassFeat])
                .WithOnCreature((Creature creature) =>
                {
                    creature.AddQEffect(new("Shared Shift", $"When you Shift, you can cause an ally within 30 feet to temporarily gain a bestial form. The chosen ally's strikes deal an additional {(creature.Level >= 19 ? 2 : 1)}d6 damage for 1 round.")
                    {
                        AfterYouTakeAction = async (QEffect effect, CombatAction action) =>
                        {
                            if (action.ActionId != ShiftID || effect.UsedThisTurn)
                            {
                                return;
                            }

                            var user = effect.Owner;

                            var possibleTargets = user.Battle.AllCreatures.Where((cre) => cre.FriendOfAndNotSelf(user) && cre.DistanceTo(user) <= 6);

                            if (possibleTargets.Count() == 0)
                            {
                                return;
                            }

                            var target = await user.Battle.AskToChooseACreature(user, possibleTargets, IllustrationName.Rage, "Choose a creature to share your bestial instincts.", $"Grant {(creature.Level >= 19 ? 2 : 1)} extra damage on strikes.", "Pass");

                            if (target == null)
                            {
                                return;
                            }

                            target.AddQEffect(new QEffect("Shared Shift", $"You deal an additional {(creature.Level >= 19 ? 2 : 1)}d6 damage with unarmed attacks.", ExpirationCondition.ExpiresAtStartOfSourcesTurn, user, IllustrationName.Rage)
                            {
                                AddExtraStrikeDamage = (CombatAction attack, Creature defender) =>
                                {
                                    if (attack.Item == null)
                                    {
                                        return null;
                                    }

                                    var additionalDamage = DiceFormula.FromText(user.Level >= 19 ? "2d6" : "1d6", "Shared Shift");

                                    var list = attack.Item.DetermineDamageKinds();
                                    var damageType = defender.WeaknessAndResistance.WhatDamageKindIsBestAgainstMe(list);

                                    return (additionalDamage, damageType);
                                }
                            }.WithExpirationAtStartOfSourcesTurn(user, 0));

                            effect.UsedThisTurn = true;
                        }
                    });
                });

            #endregion

            #region Archetype

            yield return ArchetypeFeats.CreateMulticlassDedication(ShifterTrait, "You've studied nature long enough to shape your body into plants and animals.", "You become trained in Nature and shifter class DC, you gain the Animal Claws feature, and you gain one form. You can't use Apex actions granted by forms.")
                .WithDemandsAbility14(Ability.Strength)
                .WithDemandsAbility14(Ability.Dexterity)
                .WithOnSheet((CalculatedCharacterSheetValues sheet) =>
                {
                    sheet.AddSelectionOptionRightNow(new SingleFeatSelectionOption("ShifterDedicationForms1", "Shifter form", 1, (Feat ft) => ft.HasTrait(FormTrait) && !ft.HasTrait(Trait.Dragon) && !ft.HasTrait(ShifterTrait)));
                    sheet.TrainInThisOrSubstitute(Skill.Nature);
                    sheet.SetProficiency(ShifterTrait, Proficiency.Trained);
                }).WithOnCreature((Creature creature) =>
                {
                    if (creature.UnarmedStrike.Name == "fist")
                    {
                        creature.UnarmedStrike.Traits.Add(Trait.VersatileS);
                    }
                    else if (creature.UnarmedStrike.Name != "fist")
                    {
                        creature.WithAdditionalUnarmedStrike(new Item(IllustrationName.Fist, "fist", Trait.Unarmed, Trait.Agile, Trait.Finesse, Trait.VersatileS).WithWeaponProperties(new WeaponProperties("1d4", DamageKind.Bludgeoning)));
                    }

                    creature.AddQEffect(new()
                    {
                        Name = "Shifter Dedication"
                    });
                });

            foreach (var feat in ArchetypeFeats.CreateBasicAndAdvancedMulticlassFeatGrantingArchetypeFeats(ShifterTrait, "Shifting"))
            {
                yield return feat;
            }

            yield return MulticlassArchetypeFeats.CreateResiliencyFeat(ShifterTrait, 8);

            yield return new TrueFeat(apexFormsFeat, 6, "You're becoming more capable of controlling your forms.", "You gain an additional form and you can use your forms' Apex actions.", [Trait.ClassFeat, ShifterArchetypeTrait])
                .WithAvailableAsArchetypeFeat(ShifterTrait)
                .WithOnSheet((CalculatedCharacterSheetValues sheet) =>
                {
                    sheet.AddSelectionOptionRightNow(new SingleFeatSelectionOption("ShifterDedicationForms1", "Shifter form", 1, (Feat ft) => ft.HasTrait(FormTrait) && !ft.HasTrait(Trait.Dragon) && !ft.HasTrait(ShifterTrait)));
                })
                .WithOnCreature((Creature creature) =>
                {
                    creature.RemoveAllQEffects((effect) => effect.Name == "Shifter Dedication");
                });

            #endregion
        }

        #region Apex Combat Actions

        private static CombatAction BreathWeapon(Creature user, DamageKind damageKind)
        {
            var breathWeapon = BreathWeapon(user, damageKind, 3);
            breathWeapon.Name = $"Breathe {damageKind}";
            return breathWeapon;
        }

        private static CombatAction BreathWeapon(Creature user, DamageKind damageKind, int range)
        {
            return new CombatAction(user, IllustrationName.BreathWeapon, $"Breathe {damageKind} {range * 5} feet", [ShifterTrait, ApexTrait, damageKind == DamageKind.Acid ? Trait.Acid : damageKind == DamageKind.Cold ? Trait.Cold : damageKind == DamageKind.Electricity ? Trait.Electricity : damageKind == DamageKind.Mental ? Trait.Mental : damageKind == DamageKind.Poison ? Trait.Poison : damageKind == DamageKind.Sonic ? Trait.Sonic : Trait.Fire], $"Deal {(user.Level + 1) / 2 + 1}d" + (user.Level >= 5 ? "8" : "6") + $" {damageKind} damage to all creatures in a {range * 5}-foot cone with a basic reflex save.\n\nThe damage increases by 1d6 at 3rd level and every odd level thereafter.\n\nAt 5th level, the damage dice increase to d8s and you can make the cone 30 feet long.", Target.Cone(range)) { ShortDescription = $"Deal {(user.Level + 1) / 2 + 1}d" + (user.Level >= 5 ? "8" : "6") + $" {damageKind} damage to all creatures in a {range * 5}-foot cone." }
                .WithActionCost(2)
                .WithSoundEffect(Dawnsbury.Audio.SfxName.Fireball)
                .WithSavingThrow(new(Defense.Reflex, target => user.ClassDC(ShifterTrait)))
                .WithProjectileCone(VfxStyle.BasicProjectileCone(IllustrationName.BreathWeapon))
                .WithEffectOnEachTarget(async (CombatAction breathWeapon, Creature user, Creature target, CheckResult result) =>
                {
                    await CommonSpellEffects.DealBasicDamage(breathWeapon, user, target, result, $"{(user.Level + 1) / 2 + 1}d" + (user.Level >= 5 ? "8" : "6"), damageKind);
                })
                .WithEffectOnSelf(user =>
                {
                    user.RemoveAllQEffects(effect => effect.Id == FormID);
                });
        }

        private static CombatAction FrogSlam(Creature user)
        {
            var frogSlam = FrogSlam(user, 1);
            frogSlam.Name = "Frog Slam";
            return frogSlam;
        }

        private static CombatAction FrogSlam(Creature user, int area)
        {
            return new CombatAction(user, IllustrationName.Tremor, $"{area * 5}-Foot Frog Slam", [ShifterTrait, ApexTrait, Trait.Move], $"You Leap up to your speed and slam into the ground. Creatures adjacent to you when you land take {(user.Level + 1) / 2}d" + (user.Level >= 5 ? "6" : "4") + " damage, with a basic Reflex save.\n\nThe damage increases by 1d4 at 3rd level and every odd level thereafter.\n\nAt 5th level, the damage dice increase to d6s and you can choose to deal damage to all creatures within 10 feet of where you land.",
                new TileTarget((Creature user, Tile tile) =>
                {
                    int? test = user.Occupies?.DistanceTo(tile);

                    if (test == null)
                    {
                        return false;
                    }

                    return tile.IsGenuinelyFreeTo(user) && test <= user.Speed;
                }, null))
                .WithActionCost(2)
                .WithSoundEffect(Dawnsbury.Audio.SfxName.Tremor)
                .WithProjectileCone(VfxStyle.BasicProjectileCone(IllustrationName.Tremor))
                .WithEffectOnChosenTargets(async (CombatAction frogLeap, Creature user, ChosenTargets chosenTargets) =>
                {
                    if (chosenTargets.ChosenTile == null)
                    {
                        return;
                    }

                    var leapingFlying = QEffect.Flying();
                    leapingFlying.ExpiresAt = ExpirationCondition.EphemeralAtEndOfImmediateAction;
                    leapingFlying.DoNotShowUpOverhead = true;

                    user.AddQEffect(leapingFlying);

                    await user.SingleTileMove(chosenTargets.ChosenTile, frogLeap, new MovementStyle()
                    {
                        Insubstantial = true,
                        Shifting = false,
                        ShortestPath = true,
                        MaximumSquares = 100
                    });
                    
                    var damageEffect = new List<Tile>();
                    foreach (Edge item in user.Occupies.Neighbours.ToList())
                    {
                        damageEffect.Add(item.Tile);
                    }

                    await CommonAnimations.CreateConeAnimation(user.Battle, user.Occupies.ToCenterVector(), damageEffect, 25, ProjectileKind.Cone, frogLeap.Illustration);

                    foreach (Creature target2 in user.Battle.AllCreatures.Where(cr => cr.DistanceTo(user) <= area && cr != user).ToList<Creature>())
                    {
                        CheckResult checkResult = CommonSpellEffects.RollSavingThrow(target2, frogLeap, Defense.Reflex, user.ClassDC(ShifterTrait));
                        await CommonSpellEffects.DealBasicDamage(frogLeap, user, target2, checkResult, $"{(user.Level + 1) / 2}d" + (user.Level >= 5 ? "6" : "4"), DamageKind.Bludgeoning);
                    }

                    user.RemoveAllQEffects(effect => effect.Id == FormID);
                });
        }

        private static CombatAction HealingBerry(Creature user)
        {
            return new CombatAction(user, IllustrationName.FreshProduce, "Healing Berry", [ShifterTrait, ApexTrait, Trait.Manipulate, Trait.Healing], $"Feed an adjacent ally a berry infused with healing abilities. The ally regains {(user.Level + 1) / 2}d8+{((user.Level - 1) / 2 + 1) * 2} HP. They then become immune to Healing Berry for the rest of the encounter.\n\nStarting at 5th level, the target also immediately recovers from all sources of persistent damage.", Target.AdjacentFriendOrSelf().WithAdditionalConditionOnTargetCreature((user, target) => !target.QEffects.Any(effect => effect.Name == "Healing Berry Immunity") ? Usability.Usable : Usability.NotUsableOnThisCreature("Immune"))) { ShortDescription = $"Feed a berry to an adjacent ally to heal them for {(user.Level + 1) / 2}d8+{((user.Level - 1) / 2 + 1) * 2}." }
                    .WithActionCost(2)
                    .WithSoundEffect(Dawnsbury.Audio.SfxName.Healing)
                    .WithEffectOnEachTarget(async (CombatAction healingBerry, Creature user, Creature target, CheckResult result) =>
                    {
                        await target.HealAsync($"{(user.Level + 1) / 2}d8+{((user.Level - 1) / 2 + 1) * 2}", healingBerry);

                        if (user.Level >= 5)
                        {
                            foreach (var persistent in target.QEffects.Where<QEffect>(effect => effect.Id == QEffectId.PersistentDamage))
                            {
                                persistent.ExpiresAt = ExpirationCondition.Immediately;
                            }
                        }

                        target.AddQEffect(new("Healing Berry Immunity", "You sre immune to Healing Berry.", ExpirationCondition.Never, user));
                    })
                    .WithEffectOnSelf(user =>
                    {
                        user.RemoveAllQEffects(effect => effect.Id == FormID);
                    });
        }

        private static CombatAction HyenaCackle(Creature user)
        {
            return new CombatAction(user, IllustrationName.Demoralize, "Hyena Cackle", [ShifterTrait, ApexTrait, Trait.Mental, Trait.Fear, Trait.Auditory], "You cackle and laugh like a hyena, instilling fear in your enemies. All enemies within 30 feet of you must make a Will save or become frightened 1 (frightened 2 on a critical failure).\n\nStarting at 5th level, creatures that succeed on their saving throw have a -1 status penalty to their attack rolls until the end of their next turn.", Target.Emanation(6).WithIncludeOnlyIf((areaTarget, target) => !user.FriendOf(target))) { ShortDescription = "All enemies within 30 feet of you must make a Will save or become frightened." }
                    .WithActionCost(2)
                    .WithSoundEffect(Dawnsbury.Audio.SfxName.Fear)
                    .WithSavingThrow(new(Defense.Will, target => user.ClassDC(ShifterTrait)))
                    .WithProjectileCone(VfxStyle.BasicProjectileCone(IllustrationName.Demoralize))
                    .WithEffectOnEachTarget(async (CombatAction hyenaCackle, Creature user, Creature target, CheckResult result) =>
                    {
                        if (result == CheckResult.Success && user.Level >= 5)
                        {
                            target.AddQEffect(new QEffect("Hyena Cackle", "You have a -1 status penalty to attack rolls.", ExpirationCondition.ExpiresAtEndOfYourTurn, user, IllustrationName.Frightened)
                            {
                                BonusToAttackRolls = (QEffect effect, CombatAction action, Creature? user) => action.HasTrait(Trait.Attack) ? new Bonus(-1, BonusType.Status, "Hyena Cackle", false) : null
                            });
                        }
                        else if (result == CheckResult.Failure)
                        {
                            target.AddQEffect(QEffect.Frightened(1));
                        }
                        else if (result == CheckResult.CriticalFailure)
                        {
                            target.AddQEffect(QEffect.Frightened(2));
                        }
                    })
                    .WithEffectOnSelf(user =>
                    {
                        user.RemoveAllQEffects(effect => effect.Id == FormID);
                    });
        }

        private static CombatAction InjectVenom(Creature user)
        {
            return new CombatAction(user, IllustrationName.BloodVendetta, "Inject Venom", [ShifterTrait, ApexTrait], $"You inject potent venom into an enemy within 10 feet of you. The target takes {(user.Level + 1) / 2}d4 persistent poison damage, with a basic Fortitude save. The target also becomes sickened based on the result of its save.\n\n" + "{b}Success{/b}. The target becomes sickened 1.\n{b}Failure{/b}. The target becomes sickened 2.\n{b}Critical Failure.{/b} The target becomes sickened 3.\n\nRegardless of the target's result, it becomes inured to the venom. Its future saves against your inject venom improve by one step for the purpose of determining its sickened value.", Target.ReachWithWeaponOfTrait(Trait.Reach)) { ShortDescription = $"You inject potent venom into an enemy within 10 feet of you to sicken it and deal {(user.Level + 1) / 2}d4 persistent poison damage." }
                    .WithActionCost(2)
                    .WithSoundEffect(Dawnsbury.Audio.SfxName.ScratchFlesh)
                    .WithSavingThrow(new(Defense.Fortitude, target => user.ClassDC(ShifterTrait)))
                    .WithEffectOnEachTarget(async (CombatAction action, Creature user, Creature target, CheckResult result) =>
                    {
                        await CommonSpellEffects.DealBasicPersistentDamage(target, result, $"{(user.Level + 1) / 2}d4", DamageKind.Poison);

                        var inured = target.QEffects.Any((effect) => effect.Name == $"Inured to {user.Name}'s venom");

                        QEffect? sickened = null;

                        if (result == CheckResult.Success && !inured)
                        {
                            sickened = QEffect.Sickened(1, user.ClassDC(ShifterTrait));
                        }
                        else if (result == CheckResult.Failure)
                        {
                            sickened = QEffect.Sickened(inured ? 1 : 2, user.ClassDC(ShifterTrait));
                        }
                        else if (result == CheckResult.CriticalFailure)
                        {
                            sickened = QEffect.Sickened(inured ? 2 : 3, user.ClassDC(ShifterTrait));
                        }

                        if (sickened != null)
                        {
                            sickened.ProvideContextualAction = (QEffect qf) =>
                            {
                                QEffect qf3 = qf;
                                return new ActionPossibility(new CombatAction(qf3.Owner, IllustrationName.Retch, "Retch", [], $"Make a fortitude save against DC {user.ClassDC(ShifterTrait)}. On a success, the sickened value is reduced by 1 (or by 2 on a critical success).", Target.Self((Creature user, AI ai) => user.Actions.ActionHistoryThisTurn.FirstOrDefault((CombatAction ac) => ac.ActionId == ActionId.Retch) != null ? ai.GainBonusToAC(1) * 1.5f : ai.GainBonusToAC(1))).WithActionId(ActionId.Retch).WithSavingThrow(new SavingThrow(Defense.Fortitude, user.ClassDC(ShifterTrait))).WithEffectOnEachTarget(async (CombatAction spell, Creature a, Creature cr, CheckResult ck) =>
                                {
                                    if (ck >= CheckResult.Success)
                                    {
                                        qf3.Value -= ((ck != CheckResult.CriticalSuccess) ? 1 : 2);
                                        if (qf3.Value <= 0)
                                        {
                                            qf3.ExpiresAt = ExpirationCondition.Immediately;
                                        }
                                    }
                                })).WithPossibilityGroup("Remove debuff");
                            };
                        }

                        target.AddQEffect(sickened);

                        if (!inured)
                        {
                            target.AddQEffect(new($"Inured to {user.Name}'s venom", $"You are resistant to {user.Name}'s venom.", ExpirationCondition.Never, user, IllustrationName.ResistAcid));
                        }
                    })
                    .WithEffectOnSelf(user =>
                    {
                        user.RemoveAllQEffects(effect => effect.Id == FormID);
                    });
        }

        private static CombatAction InkShot(Creature user)
        {
            var inkShot = InkShot(user, 6, 1);
            inkShot.Name = "Ink Shot";
            return inkShot;
        }
        
        private static CombatAction InkShot(Creature user, int range, int area)
        {
            return new CombatAction(user, IllustrationName.Grease, $"{area * 5}-Foot Ink Shot", [ShifterTrait, ApexTrait, Trait.Manipulate], $"Fire a blast of ink in a {area * 5}-foot burst within {range * 5} feet. Creatures in the area must make a Fortitude save." + "\n\n{b}Success{/b}. The creature is dazzled until your next turn.\n{b}Failure{/b}. The creature is dazzled for the rest of the encounter.\n{b}Critical Failure.{/b} The creature is blinded for the rest of the encounter.\n\nTargets can end the condition early by using an interact action to wipe their eyes.\n\nAt 5th level, the range increases to 60 feet and you can shoot ink in a 15-foot burst.", Target.Burst(range, area)) { ShortDescription = $"Fire a blast of ink in a {area * 5}-foot burst within {range * 5} feet to dazzle enemies." }
                .WithActionCost(2)
                .WithSoundEffect(Dawnsbury.Audio.SfxName.Grease)
                .WithSavingThrow(new(Defense.Reflex, target => user.ClassDC(ShifterTrait)))
                .WithProjectileCone(VfxStyle.BasicProjectileCone(IllustrationName.Grease))
                .WithEffectOnEachTarget(async (CombatAction breathWeapon, Creature user, Creature target, CheckResult result) =>
                {
                    if (result == CheckResult.Success && target.QEffects.All((q) => q.Name != "Ink Shot" && q.Name != "Ink Shot (critical failure)"))
                    {
                        var effect = QEffect.Dazzled();
                        effect.Name = "Ink Shot";
                        effect.Owner = target;
                        effect.Source = user;
                        effect.ExpiresAt = ExpirationCondition.ExpiresAtStartOfSourcesTurn;
                        effect.Description = "Everyone is concealed from you (20% miss chance). You can use an interact action to wipe your eyes and clear this condition.";
                        effect.ProvideContextualAction = (qEffectSelf) =>
                        {
                            var targetCreature = qEffectSelf.Owner;

                            return new ActionPossibility(
                                    new CombatAction(targetCreature, IllustrationName.Dazzled, "Wipe Eyes", [Trait.Interact, Trait.Manipulate, Trait.Basic],
                                    "Wipe your eyes to remove the dazzled condition", Target.Self((innerSelf, ai) => (ai.Tactic == Tactic.Standard && (innerSelf.Actions.AttackedThisTurn.Any() || (innerSelf.Spellcasting != null)))
                                    ? 1000 : AIConstants.NEVER))
                                    .WithActionCost(1)
                                    .WithSoundEffect(Dawnsbury.Audio.SfxName.Grease)
                                    .WithEffectOnSelf(async (innerSelf) =>
                                    {
                                        innerSelf.RemoveAllQEffects((q) => q.Name == "Ink Shot" || q.Name == "Ink Shot (critical failure)");
                                        innerSelf.Battle.Log($"{innerSelf.Name} wipes it's eyes.");
                                    }));
                        };

                        target.AddQEffect(effect);
                    }
                    else if (result == CheckResult.Failure && target.QEffects.All((q) => q.Name != "Ink Shot (critical failure)"))
                    {
                        target.RemoveAllQEffects((q) => q.Name == "Ink Shot" || q.Name == "Ink Shot (critical failure)");

                        var effect = QEffect.Dazzled();
                        effect.Name = "Ink Shot";
                        effect.Owner = target;
                        effect.ExpiresAt = ExpirationCondition.Never;
                        effect.Description = "Everyone is concealed from you (20% miss chance). You can use an interact action to wipe your eyes and clear this condition.";
                        effect.ProvideContextualAction = (qEffectSelf) =>
                        {
                            var targetCreature = qEffectSelf.Owner;

                            return new ActionPossibility(
                                    new CombatAction(targetCreature, IllustrationName.Dazzled, "Wipe Eyes", [Trait.Interact, Trait.Manipulate, Trait.Basic],
                                    "Wipe your eyes to remove the dazzled condition", Target.Self((innerSelf, ai) => (ai.Tactic == Tactic.Standard && (innerSelf.Actions.AttackedThisTurn.Any() || (innerSelf.Spellcasting != null)))
                                    ? AIConstants.EXTREMELY_PREFERRED : AIConstants.NEVER))
                                    .WithActionCost(1)
                                    .WithSoundEffect(Dawnsbury.Audio.SfxName.Grease)
                                    .WithEffectOnSelf(async (innerSelf) =>
                                    {
                                        innerSelf.RemoveAllQEffects((q) => q.Name == "Ink Shot" || q.Name == "Ink Shot (critical failure)");
                                        innerSelf.Battle.Log($"{innerSelf.Name} wipes it's eyes.");
                                    }));
                        };

                        target.AddQEffect(effect);
                    }
                    else if (result == CheckResult.CriticalFailure)
                    {
                        target.RemoveAllQEffects((q) => q.Name == "Ink Shot" || q.Name == "Ink Shot (critical failure)");

                        var effect = QEffect.Blinded();
                        effect.Name = "Ink Shot (critical failure)";
                        effect.Owner = target;
                        effect.ExpiresAt = ExpirationCondition.Never;
                        effect.Description = "You can't see anything (50% miss chance). You're flat-footed. All normal terrain is difficult terrain to you. You can use an interact action to wipe your eyes and clear this condition.";
                        effect.ProvideContextualAction = (qEffectSelf) =>
                        {
                            var targetCreature = qEffectSelf.Owner;

                            return new ActionPossibility(
                                    new CombatAction(targetCreature, IllustrationName.Blinded, "Wipe Eyes", [Trait.Interact, Trait.Manipulate, Trait.Basic],
                                    "Wipe your eyes to remove the blinded condition", Target.Self((innerSelf, ai) => (ai.Tactic == Tactic.Standard && (innerSelf.Actions.ActionsLeft > 2 || innerSelf.Actions.AttackedThisTurn.Any() || (innerSelf.Spellcasting != null)))
                                    ? AIConstants.EXTREMELY_PREFERRED : AIConstants.NEVER))
                                    .WithActionCost(1)
                                    .WithSoundEffect(Dawnsbury.Audio.SfxName.Grease)
                                    .WithEffectOnSelf(async (innerSelf) =>
                                    {
                                        innerSelf.RemoveAllQEffects((q) => q.Name == "Ink Shot" || q.Name == "Ink Shot (critical failure)");
                                        innerSelf.Battle.Log($"{innerSelf.Name} wipes it's eyes.");
                                    }));
                        };

                        target.AddQEffect(effect);
                    }
                })
                .WithEffectOnSelf(user =>
                {
                    user.RemoveAllQEffects(effect => effect.Id == FormID);
                });
        }

        private static CombatAction IntoTheShadows(Creature user)
        {
            return new CombatAction(user, IllustrationName.Sneak64, "Into the Shadows", [ShifterTrait, ApexTrait], "You dash away and hide, preparing an ambush. You Stride, Hide, then Sneak.", Target.Self()) { ShortDescription = "You Stride, Hide, then Sneak." }
                .WithActionCost(2)
                //.WithSoundEffect(Dawnsbury.Audio.SfxName.Hide)
                .WithEffectOnEachTarget(async (CombatAction combatAction, Creature user, Creature target, CheckResult result) =>
                {
                    await user.StrideAsync("Choose where to Stride with Into the Shadows.", allowPass: true);
                    await user.Battle.GameLoop.StateCheck();

                    //Hide
                    int roll3 = R.NextD20();
                    foreach (Creature item6 in user.Battle.AllCreatures.Where((Creature cr) => cr.EnemyOf(user)))
                    {
                        if (!user.DetectionStatus.HiddenTo.Contains(item6) && HiddenRules.HasCoverOrConcealment(user, item6))
                        {
                            CombatAction action4 = new CombatAction(user, IllustrationName.Hide, "Hide", new Trait[1] { Trait.Basic }, "[this condition has no description]", Target.Self()).WithActiveRollSpecification(new ActiveRollSpecification(Checks.SkillCheck(Skill.Stealth), Checks.DefenseDC(Defense.Perception)));
                            CheckBreakdown checkBreakdown3 = CombatActionExecution.BreakdownAttack(action4, item6);
                            CheckBreakdownResult checkBreakdownResult3 = new CheckBreakdownResult(checkBreakdown3, roll3);
                            string logDetails2 = checkBreakdown3.DescribeWithFinalRollTotal(checkBreakdownResult3);
                            if (checkBreakdownResult3.CheckResult >= CheckResult.Success)
                            {
                                user.DetectionStatus.HiddenTo.Add(item6);
                                item6.Occupies.Overhead("hidden from", Color.LightBlue, user?.ToString() + " successfully hid from " + item6?.ToString() + $" ({checkBreakdownResult3.D20Roll + checkBreakdown3.TotalCheckBonus.WithPlus()}={checkBreakdownResult3.D20Roll + checkBreakdown3.TotalCheckBonus} vs. {checkBreakdown3.TotalDC}).", "Hide", logDetails2);
                            }
                            else
                            {
                                item6.Occupies.Overhead("hide failed", Color.Red, user?.ToString() + " failed to hide from " + item6?.ToString() + $" ({checkBreakdownResult3.D20Roll + checkBreakdown3.TotalCheckBonus.WithPlus()}={checkBreakdownResult3.D20Roll + checkBreakdown3.TotalCheckBonus} vs. {checkBreakdown3.TotalDC}).", "Hide", logDetails2);
                            }
                        }
                    }

                    //Sneak
                    var sneak = new CombatAction(user, IllustrationName.Sneak64, "Sneak",
                    [
                        Trait.Move,
                        Trait.Basic
                    ], "Become Undetected, then Stride up to half your Speed.\n\nRoll a Stealth check. For each enemy creature you were Hidden from at the start of your Sneak:\n• If you wouldn't have cover or concealment from that creature in the target square, you become Observed by that creature, and you become Detected.\n• Otherwise, you compare your Stealth check result against the enemy creature's Perception DC:\n  • On a failure, you become Detected.\n  • On a critical failure, unless you're invisible, you also become Observed to that creature.", Target.Tile((Creature cr, Tile t) => t.LooksFreeTo(cr) && cr.DetectionStatus.IsHiddenToAnEnemy, (Creature cr, Tile t) => -2.14748365E+09f).WithPathfindingGuidelines((Creature cr) => new PathfindingDescription
                    {
                        Squares = cr.Speed / 2
                    })).WithActionId(ActionId.Sneak).WithActionCost(0).WithEffectOnChosenTargets(async (CombatAction action, Creature self2, ChosenTargets targets) =>
                    {
                        bool flag5 = false;
                        int roll2 = R.NextD20();
                        foreach (Creature item7 in self2.DetectionStatus.EnemiesYouAreHiddenFrom)
                        {
                            if (HiddenRules.HasCoverOrConcealment(self2, item7))
                            {
                                CombatAction action3 = new CombatAction(user, IllustrationName.Sneak64, "Sneak", new Trait[2]
                                {
                                    Trait.Basic,
                                    Trait.AttackDoesNotTargetAC
                                }, "[this condition has no description]", Target.Self()).WithActiveRollSpecification(new ActiveRollSpecification(Checks.SkillCheck(Skill.Stealth), Checks.DefenseDC(Defense.Perception)));
                                CheckBreakdown checkBreakdown2 = CombatActionExecution.BreakdownAttack(action3, item7);
                                CheckBreakdownResult checkBreakdownResult2 = new CheckBreakdownResult(checkBreakdown2, roll2);
                                string logDetails = checkBreakdown2.DescribeWithFinalRollTotal(checkBreakdownResult2);
                                if (checkBreakdownResult2.CheckResult >= CheckResult.Success)
                                {
                                    item7.Occupies.Overhead("hidden from", Color.LightBlue, user.ToString() + " successfully hid from " + item7?.ToString() + $" ({checkBreakdownResult2.D20Roll + checkBreakdown2.TotalCheckBonus.WithPlus()}={checkBreakdownResult2.D20Roll + checkBreakdown2.TotalCheckBonus} vs. {checkBreakdown2.TotalDC}).", "Sneak", logDetails);
                                }
                                else
                                {
                                    flag5 = true;
                                    item7.Occupies.Overhead("sneak failed", Color.Red, user.ToString() + " failed to sneak against " + item7?.ToString() + $" ({checkBreakdownResult2.D20Roll + checkBreakdown2.TotalCheckBonus.WithPlus()}={checkBreakdownResult2.D20Roll + checkBreakdown2.TotalCheckBonus} vs. {checkBreakdown2.TotalDC}).", "Sneak", logDetails);
                                    if (checkBreakdownResult2.CheckResult == CheckResult.CriticalFailure)
                                    {
                                        self2.DetectionStatus.HiddenTo.Remove(item7);
                                    }
                                }
                            }
                            else
                            {
                                flag5 = true;
                            }
                        }

                        bool flag6 = !flag5 != self2.DetectionStatus.Undetected;
                        self2.DetectionStatus.Undetected = !flag5;
                        if (flag6)
                        {
                            self2.Occupies.Overhead(self2.DetectionStatus.Undetected ? "undetected" : "detected!", Color.LightBlue, self2?.ToString() + " became " + (self2.DetectionStatus.Undetected ? "undetected." : "detected!"));
                        }

                        //Steam.VerifyUndetection(self2.Battle);
                    });

                    var tile = await GetSneakTile(user, user.Speed / 2);

                    if (tile != null)
                    {
                        await CombatActionExecution.Execute(sneak);

                        await user.MoveTo(tile, sneak, new MovementStyle
                        {
                            MaximumSquares = user.Speed / 2
                        });
                    }
                })
                .WithEffectOnSelf(user =>
                {
                    user.RemoveAllQEffects(effect => effect.Id == FormID);
                });
        }

        private static CombatAction LogRoll(Creature user)
        {
            var logRoll = LogRoll(user, 4);
            logRoll.Name = "Log Roll";
            return logRoll;
        }
        
        private static CombatAction LogRoll(Creature user, int range)
        {
            return new CombatAction(user, IllustrationName.TimberSentinel, $"{range * 5}-Foot Log Roll", [ShifterTrait, ApexTrait], $"You grow a massive log and roll it through your enemies. Creatures in a {range * 5}-foot line take {(user.Level + 1) / 2 + 1}d" + (user.Level >= 5 ? "8" : "6") + " bludgeoning damage with a basic reflex save.\n\nThe damage increases by 1d6 at 3rd level and every odd level thereafter.\n\nAt 5th level, the damage dice increase to d8s and you can make the line 60 feet long.", Target.Line(range)) { ShortDescription = $"You grow a massive log and roll it through your enemies to deal {(user.Level + 1) / 2 + 1}d" + (user.Level >= 5 ? "8" : "6") + " bludgeoning damage." }
                .WithActionCost(2)
                .WithSoundEffect(Dawnsbury.Audio.SfxName.ElementalBlastWood)
                .WithSavingThrow(new(Defense.Reflex, character => user.ClassDC(ShifterTrait)))
                .WithProjectileCone(VfxStyle.BasicProjectileCone(IllustrationName.TimberSentinel))
                .WithEffectOnEachTarget(async (CombatAction logRoll, Creature user, Creature target, CheckResult result) =>
                {
                    await CommonSpellEffects.DealBasicDamage(logRoll, user, target, result, $"{(user.Level + 1) / 2 + 1}d" + (user.Level >= 5 ? "8" : "6"), DamageKind.Bludgeoning);
                })
                .WithEffectOnSelf(user =>
                {
                    user.RemoveAllQEffects(effect => effect.Id == FormID);
                });
        }

		private static CombatAction Petrify(Creature user)
		{
			return new CombatAction(user, IllustrationName.FleshToStone, "Petrify", [ShifterTrait, ApexTrait, Trait.Visual], $"You petrify the creatures in front of you. Each creature in a 15-foot cone must make a Fortitude save.{S.FourDegreesOfSuccess(null, null, "The target is slowed 1 for 1 round.", "The target is slowed 1 for the rest of the encounter.")}\n\n", new ConeAreaTarget(3, null))
                .WithActionCost(2)
				.WithSoundEffect(SfxName.DeathsCall)
				.WithSavingThrow(new(Defense.Fortitude, character => user.ClassDC(ShifterTrait)))
				.WithProjectileCone(VfxStyle.BasicProjectileCone(IllustrationName.FleshToStone))
				.WithEffectOnEachTarget(async (CombatAction action, Creature user, Creature target, CheckResult result) =>
				{
                    if (result == CheckResult.Failure)
                    {
                        target.AddQEffect(QEffect.Slowed(1).WithExpirationAtEndOfOwnersNextTurn());
                    }
                    else if (result == CheckResult.CriticalFailure)
                    {
						target.AddQEffect(QEffect.Slowed(1));
					}
				})
				.WithEffectOnSelf(user =>
				{
					user.RemoveAllQEffects(effect => effect.Id == FormID);
				});
		}

		private static CombatAction Pounce(Creature user)
        {
            return new CombatAction(user, new SideBySideIllustration(IllustrationName.Jump, IllustrationName.DragonClaws), "Pounce", [ShifterTrait, ApexTrait], "You pounce like a cat. You Leap up to your speed then Strike. Your strike deals an additional 2d6 damage. On a success, the target is knocked prone.\n\nThe additional damage increases to 4d6 at 5th level, to 6d6 at 11th level, and to 8d6 at 17th level.", Target.Self()) { ShortDescription = "You pounce on an enemy." }
                .WithActionCost(3)
                .WithEffectOnEachTarget(async (CombatAction combatAction, Creature user, Creature target, CheckResult result) =>
                {
                    if (await user.Battle.GameLoop.FullCast(CommonCombatActions.Leap(user, user.Speed).WithActionCost(0)) == false)
                    {
                        user.Actions.RevertExpendingOfResources(3, combatAction);

                        return;
                    }
                    
                    user.AddQEffect(new()
                    {
                        Name = "Pounce",
                        DoNotShowUpOverhead = true,
                        AddExtraStrikeDamage = (CombatAction attack, Creature defender) =>
                        {
                            if (attack.Item == null)
                            {
                                return null;
                            }

                            var additionalDamage = DiceFormula.FromText(user.Level < 5 ? "2d6" : user.Level < 10 ? "4d6" : user.Level < 17 ? "6d6" : "8d6", "Pounce");

                            var list = attack.Item.DetermineDamageKinds();
                            var damageType = defender.WeaknessAndResistance.WhatDamageKindIsBestAgainstMe(list);

                            return (additionalDamage, damageType);
                        },
                        BeforeYourActiveRoll = async (QEffect _, CombatAction action, Creature _) =>
                        {
                            action.StrikeModifiers.OnEachTarget = async (Creature _, Creature target, CheckResult result) =>
                            {
                                if (result >= CheckResult.Success)
                                {
                                    target.AddQEffect(QEffect.Prone());
                                }
                            };
                        }
                    });
                    
                    await CommonCombatActions.StrikeAdjacentCreature(user);

                    user.RemoveAllQEffects((effect) => effect.Name == "Pounce" || effect.Id == FormID);
                });
        }

        private static CombatAction PowerfulBeat(Creature user)
        {
            return new CombatAction(user, IllustrationName.FourWinds, "Powerful Beat", [ShifterTrait, ApexTrait, Trait.Move], $"You launch yourself into the air with a beat of your wings. Creatures adjacent to you take {(user.Level + 1) / 2}d6 damage, with a basic Reflex save. You then Fly up to your speed.\n\nThe damage increases by 1d6 at 7th level and every odd level thereafter.",
                new TileTarget((Creature user, Tile tile) =>
                {
                    int? test = user.Occupies?.DistanceTo(tile);

                    if (test == null)
                    {
                        return false;
                    }

                    return tile.IsGenuinelyFreeTo(user) && test <= user.Speed;
                }, null))
                .WithActionCost(2)
                .WithSoundEffect(Dawnsbury.Audio.SfxName.Tremor)
                .WithProjectileCone(VfxStyle.BasicProjectileCone(IllustrationName.FourWinds))
                .WithEffectOnChosenTargets(async (CombatAction powerfulBeat, Creature user, ChosenTargets chosenTargets) =>
                {
                    if (chosenTargets.ChosenTile == null)
                    {
                        return;
                    }

                    var damageEffect = new List<Tile>();
                    foreach (Edge item in user.Occupies.Neighbours.ToList())
                    {
                        damageEffect.Add(item.Tile);
                    }

                    await CommonAnimations.CreateConeAnimation(user.Battle, user.Occupies.ToCenterVector(), damageEffect, 25, ProjectileKind.Cone, powerfulBeat.Illustration);

                    foreach (Creature target2 in user.Battle.AllCreatures.Where(cr => cr.DistanceTo(user) <= 1 && cr != user).ToList<Creature>())
                    {
                        CheckResult checkResult = CommonSpellEffects.RollSavingThrow(target2, powerfulBeat, Defense.Reflex, user.ClassDC(ShifterTrait));
                        await CommonSpellEffects.DealBasicDamage(powerfulBeat, user, target2, checkResult, $"{(user.Level + 1) / 2}d6", DamageKind.Bludgeoning);
                    }

                    await user.MoveTo(chosenTargets.ChosenTile, powerfulBeat, new MovementStyle()
                    {
                        Insubstantial = true,
                        Shifting = false,
                        ShortestPath = true,
                        MaximumSquares = 100
                    });

                    user.RemoveAllQEffects(effect => effect.Id == FormID);
                });
        }

        private static CombatAction ShootWebs(Creature user)
        {
            var shootWeb = ShootWebs(user, 12, 3);
            shootWeb.Name = "Shoot Webs";
            return shootWeb;
        }

        private static CombatAction ShootWebs(Creature user, int range, int area)
        {
            return new CombatAction(user, IllustrationName.Web, $"{area * 5}-Foot Shoot Webs", [ShifterTrait, ApexTrait, Trait.Manipulate], $"Cover a {area * 5}-foot burst within {range * 5} feet with webbing. Creatures in the webs or that enter the webs later must make a Reflex save or become grabbed (restrained on a critical failure).", Target.Burst(range, area)) { ShortDescription = $"Cover a {area * 5}-foot burst within {range * 5} feet with webbing." }
                .WithActionCost(2)
                .WithSoundEffect(SfxName.Grease)
                .WithSavingThrow(new(Defense.Reflex, target => user.ClassDC(ShifterTrait)))
                .WithProjectileCone(VfxStyle.BasicProjectileCone(IllustrationName.Spiderweb1))
                .WithPrologueEffectOnChosenTargetsBeforeRolls(async (_, user, chosenTargets) =>
                {
                    CreateWebEffect(user, [.. chosenTargets.ChosenTiles]);
                })
                .WithEffectOnEachTarget(async (action, user, enemy, result) =>
                {
                    if (result == CheckResult.Failure)
                    {
                        QEffect qEffect = QEffect.Grabbed(user);
                        qEffect.WithName($"Caught in {user.Name}'s Web");
                        qEffect.Description = $"You're caught in {user.Name}'s web.\n\nYou're flat-footed and immobilized. If you attempt a manipulate action, you must succeed at a DC 5 flat check or it is lost.";
                        qEffect.ExpiresAt = ExpirationCondition.Never;
                        qEffect.Illustration = IllustrationName.Web;
                        qEffect.StateCheck = (Action<QEffect>)Delegate.Combine(qEffect.StateCheck, (QEffect sc) =>
                        {
                            if (!sc.Owner.Space.AnyTile((Tile tl) => tl.TileQEffects.Any((TileQEffect qf) => qf.Name == "Web")))
                            {
                                sc.ExpiresAt = ExpirationCondition.Immediately;
                                sc.Owner.Battle.GameLoop.NewStateCheckRequired = true;
                            }
                        });
                        qEffect.ProvideContextualAction = (QEffect self) => new ActionPossibility(Possibilities.CreateEscapeAgainstEffect(self.Owner, self, "Web", user.ClassDC(ShifterTrait))).WithPossibilityGroup("Remove debuff");

                        enemy.AddQEffect(qEffect);
                    }
                    else if (result == CheckResult.CriticalFailure)
                    {
                        QEffect qEffect = QEffect.Restrained(user);
                        qEffect.WithName($"Caught in {user.Name}'s Web");
                        qEffect.Description = $"You're caught in {user.Name}'s web.\n\nYou're flat-footed and immobilized. If you attempt a manipulate action, you must succeed at a DC 5 flat check or it is lost.";
                        qEffect.ExpiresAt = ExpirationCondition.Never;
                        qEffect.Illustration = IllustrationName.Web;
                        qEffect.StateCheck = (Action<QEffect>)Delegate.Combine(qEffect.StateCheck, (QEffect sc) =>
                        {
                            if (!sc.Owner.Space.AnyTile((Tile tl) => tl.TileQEffects.Any((TileQEffect qf) => qf.Name == "Web")))
                            {
                                sc.ExpiresAt = ExpirationCondition.Immediately;
                                sc.Owner.Battle.GameLoop.NewStateCheckRequired = true;
                            }
                        });
                        qEffect.ProvideContextualAction = (QEffect self) => new ActionPossibility(Possibilities.CreateEscapeAgainstEffect(self.Owner, self, "Web", user.ClassDC(ShifterTrait))).WithPossibilityGroup("Remove debuff");

                        enemy.AddQEffect(qEffect);
                    }
                })
                .WithEffectOnSelf(user =>
                {
                    user.RemoveAllQEffects(effect => effect.Id == FormID);
                });
        }

        #endregion

        #region Supporting Methods

        private static Zone CreateWebEffect(Creature controller, List<Tile> tiles)
        {
            var zone = Zone.Spawn(controller, ZoneAttachment.StableBurst(tiles));
            zone.AfterCreatureEntersOrMovesWithin = async (creature) =>
            {
                if (creature.HasEffect(QEffectId.RolledAgainstWeb) || creature.HasEffect(QEffectId.IgnoresWeb) || creature.HasEffect(QEffectId.Flying))
                {
                    return;
                }

                var result = await CommonSpellEffects.RollSavingThrowAsync(creature, CombatAction.CreateSimple(controller, "Web"), Defense.Reflex, controller.ClassDC(ShifterTrait));

                creature.AddQEffect(new QEffect
                {
                    Id = QEffectId.RolledAgainstWeb,
                    StateCheck = async (QEffect sc) =>
                    {
                        if (!sc.Owner.Space.AnyTile((Tile tl) => tl.TileQEffects.Any((TileQEffect qf) => qf.Name == "Web")))
                        {
                            sc.ExpiresAt = ExpirationCondition.Immediately;
                        }
                    }
                }.WithExpirationAtEndOfOwnerTurn());

                if (result == CheckResult.Failure)
                {
                    QEffect qEffect = QEffect.Grabbed(controller);
                    qEffect.WithName($"Caught in {controller.Name}'s Web");
                    qEffect.Description = $"You're caught in {controller.Name}'s web.\n\nYou're flat-footed and immobilized. If you attempt a manipulate action, you must succeed at a DC 5 flat check or it is lost.";
                    qEffect.ExpiresAt = ExpirationCondition.Never;
                    qEffect.Illustration = IllustrationName.Web;
                    qEffect.StateCheck = (Action<QEffect>)Delegate.Combine(qEffect.StateCheck, (QEffect sc) =>
                    {
                        if (!sc.Owner.Space.AnyTile((Tile tl) => tl.TileQEffects.Any((TileQEffect qf) => qf.Name == "Web")))
                        {
                            sc.ExpiresAt = ExpirationCondition.Immediately;
                            sc.Owner.Battle.GameLoop.NewStateCheckRequired = true;
                        }

                        if (zone.ControllerQEffect.ExpiresAt == ExpirationCondition.Immediately)
                        {
                            sc.ExpiresAt = ExpirationCondition.Immediately;
                            sc.Owner.Battle.GameLoop.NewStateCheckRequired = true;
                        }
                    });
                    qEffect.ProvideContextualAction = (QEffect self) => new ActionPossibility(Possibilities.CreateEscapeAgainstEffect(self.Owner, self, "Web", controller.ClassDC(ShifterTrait))).WithPossibilityGroup("Remove debuff");

                    creature.AddQEffect(qEffect);
                }
                else if (result == CheckResult.CriticalFailure)
                {
                    QEffect qEffect = QEffect.Restrained(controller);
                    qEffect.WithName($"Caught in {controller.Name}'s Web");
                    qEffect.Description = $"You're caught in {controller.Name}'s web.\n\nYou're flat-footed and immobilized. If you attempt a manipulate action, you must succeed at a DC 5 flat check or it is lost.";
                    qEffect.ExpiresAt = ExpirationCondition.Never;
                    qEffect.Illustration = IllustrationName.Web;
                    qEffect.StateCheck = (Action<QEffect>)Delegate.Combine(qEffect.StateCheck, (QEffect sc) =>
                    {
                        if (!sc.Owner.Space.AnyTile((Tile tl) => tl.TileQEffects.Any((TileQEffect qf) => qf.Name == "Web")))
                        {
                            sc.ExpiresAt = ExpirationCondition.Immediately;
                            sc.Owner.Battle.GameLoop.NewStateCheckRequired = true;
                        }

                        if (zone.ControllerQEffect.ExpiresAt == ExpirationCondition.Immediately)
                        {
                            sc.ExpiresAt = ExpirationCondition.Immediately;
                            sc.Owner.Battle.GameLoop.NewStateCheckRequired = true;
                        }
                    });
                    qEffect.ProvideContextualAction = (QEffect self) => new ActionPossibility(Possibilities.CreateEscapeAgainstEffect(self.Owner, self, "Web", controller.ClassDC(ShifterTrait))).WithPossibilityGroup("Remove debuff");

                    creature.AddQEffect(qEffect);
                }
            };
            zone.TileEffectCreator = (tiles) =>
            {
                return new TileQEffect()
                {
                    Name = "Web",
                    Illustration = new IllustrationName[4]
                    {
                        IllustrationName.Spiderweb1,
                        IllustrationName.Spiderweb2,
                        IllustrationName.Spiderweb3,
                        IllustrationName.Spiderweb4
                    }.GetRandomVisualOnly(),
                    VisibleDescription = $"A creature that enters this space must make a Reflex save against {controller.Name}'s Shifter DC or become grabbed."
                };
            };

            zone.Apply();

            return zone;
        }

        private static Feat GenerateDragonFormFeat(DamageKind damageKind)
        {
            var name = ModManager.RegisterFeatName($"DragonForm:{damageKind}", $"{damageKind} Dragon Form");
            
            return new Feat(name, "You take on the aspects of a mighty dragon", $"You can Shift into dragon form. While in dragon form, you gain the following benefits:\n\n    1. You can make jaws unarmed attacks that deal 1d8 piercing damage plus 1 {damageKind.ToString().ToLower()} damage.\n\n    2. You have resistance to {damageKind.ToString().ToLower()} equal to 2 + half your level.\n\n    3. You gain the Breathe {damageKind} apex action.", [FormTrait, Trait.Dragon], null)
                .WithRulesBlockForCombatAction(creature => BreathWeapon(creature, damageKind))
                .WithOnCreature((Creature featUser) =>
                {
                    featUser.AddQEffect(new()
                    {
                        ProvideMainAction = (QEffect qEffect) =>
                        {
                            if (qEffect.Owner.QEffects.Any(effect => effect.Name == $"{damageKind} Dragon Form"))
                            {
                                return null;
                            }

                            return ((ActionPossibility)new CombatAction(qEffect.Owner, IllustrationName.FaerieDragon256, $"{damageKind} Dragon Form", [ShifterTrait, Trait.Morph, ShiftTrait], $"You Shift into dragon form. While in dragon form, you gain the following benefits:\n\n    1. You can make jaws unarmed attacks that deal 1d8 piercing damage plus 1 {damageKind.ToString().ToLower()} damage.\n\n    2. You have resistance to {damageKind.ToString().ToLower()} equal to 2 + half your level.\n\n    3. You gain the Breathe {damageKind} apex action.", Target.Self()) { ShortDescription = "You take on the aspects of a mighty dragon." }
                                .WithActionCost(1)
                                .WithSoundEffect(Dawnsbury.Audio.SfxName.AuraExpansion)
                                .WithActionId(ShiftID)
                                .WithEffectOnSelf(async (CombatAction unstable, Creature user) =>
                                {
                                    user.RemoveAllQEffects(effect => effect.Id == FormID);
                                    user.AddQEffect(new($"{damageKind} Dragon Form", $"You have resistance {2 + user.Level / 2} to {damageKind.ToString().ToLower()}.", ExpirationCondition.Never, user, IllustrationName.DragonClaws)
                                    {
                                        Id = FormID,
                                        AdditionalUnarmedStrike = new Item(IllustrationName.Jaws, "dragon jaws", Trait.Unarmed, Trait.Sword).WithWeaponProperties(new WeaponProperties("1d8", DamageKind.Piercing).WithAdditionalDamage("1", damageKind)),
                                        //AddExtraWeaponDamage = (item) => (item.Name == "dragon jaws" && item.HasTrait(Trait.Unarmed)) ? (DiceFormula.FromText($"{item.WeaponProperties.DamageDieCount}"), damageKind) : null,
                                        StateCheck = (QEffect self) =>
                                        {
                                            self.Owner.WeaknessAndResistance.AddResistance(damageKind, 2 + user.Level / 2);
                                        },
                                        ProvideActionIntoPossibilitySection = (QEffect actionQEffect, PossibilitySection section) =>
                                        {
                                            if (actionQEffect.Owner.QEffects.FirstOrDefault((effect) => effect.Name == "Shifter Dedication") != null)
                                            {
                                                return null;
                                            }

                                            if (section.PossibilitySectionId != PossibilitySectionId.MainActions)
                                            {
                                                return null;
                                            }

                                            var user = actionQEffect.Owner;

                                            if (user.Level < 5)
                                            {
                                                return (ActionPossibility)BreathWeapon(actionQEffect.Owner, damageKind);
                                            }

                                            var possibilities = new List<Possibility>
                                            {
                                                ((ActionPossibility)BreathWeapon(actionQEffect.Owner, damageKind, 3)).WithPossibilityGroup("Breath Weapon"),
                                                ((ActionPossibility)BreathWeapon(actionQEffect.Owner, damageKind, 6)).WithPossibilityGroup("Breath Weapon")
                                            };

                                            return new SubmenuPossibility(IllustrationName.BreathWeapon, "Breath Weapon")
                                            {
                                                Subsections =
                                                {
                                                    new PossibilitySection("Breath Weapon")
                                                    {
                                                        Possibilities = possibilities
                                                    }
                                                }
                                            };
                                        }
                                    });

                                })).WithPossibilityGroup("Shift");
                        }
                    });
                });
        }

        /*public static int GetClassDC(Creature shifter)
        {
            if (shifter.Abilities.Strength > shifter.Abilities.Dexterity)
            {
                return 10 + shifter.Abilities.Strength + shifter.Level + 2;
            }
            else
            {
                return 10 + shifter.Abilities.Dexterity + shifter.Level + 2;
            }
        }*/

        public static async Task<Tile?> GetSneakTile(Creature user, int distance)
        {
            List<Tile> tiles = user.Battle.Map.AllTiles.Where(tile => user.Occupies.DistanceTo(tile) <= distance && tile.IsFree).ToList();
            List<Option> options = new List<Option>();

            foreach (Tile tile in tiles)
            {
                options.Add(new TileOption(tile, "Tile (" + tile.X + "," + tile.Y + ")", async () => { }, (AIUsefulness)int.MinValue, true));
            }
            
            Option selectedOption = (await user.Battle.SendRequest(new AdvancedRequest(user, "Select tile to Sneak to", options)
            {
                IsMainTurn = false,
                IsStandardMovementRequest = false,
                TopBarIcon = IllustrationName.Sneak64,
                TopBarText = "Select tile to Sneak to"

            })).ChosenOption;

            if (selectedOption != null)
            {
                if (selectedOption is CancelOption cancel)
                {
                    return null;
                }

                return ((TileOption)selectedOption).Tile;
            }

            return null;
        }

        #endregion
    }
}