using Mercenary.Strategy;
using System;
using System.Collections.Generic;
using System.Linq;

namespace HsMercenaryStrategy
{
	public class PvpElderGods : DefaultStrategyPVP
	{
		public override (int hand_index, int play_index) GetEnterOrder(List<Target> hand_mercenaries, List<Target> play_mercenaries, Dictionary<MY_TAG_ROLE, int> dictOppositeRoleCount,
			List<Target> targets_opposite, List<Target> targets_opposite_graveyrad)
		{
			int 变装大师 = StrategyUtils.FindMercenaryIndexForName("变装大师", play_mercenaries);
			if (变装大师 == 0)
				return (0, 变装大师);
			else if (变装大师 > 0)
				return (0, 变装大师 + 1);
			return (0, play_mercenaries.Count);
		}

		public override List<BattleTarget> GetBattleTargets(int turn, List<Target> targets_opposite_all, List<Target> targets_friendly_all, List<Target> targets_opposite_graveyrad)
		{
			List<BattleTarget> list = new List<BattleTarget>();
			var targets_opposite_valid = targets_opposite_all.FindAll((Target t) => t.Enable == true);
			var targets_friendly = targets_friendly_all.FindAll((Target t) => t.Enable == true);

			try
			{
				foreach (var merc_iter in targets_friendly_all)
				{
					if (merc_iter.Name == "恩佐斯")
					{
						if (null != StrategyUtils.FindSpecNameTarget("梦魇毒蛇", targets_opposite_all) ||
							null != StrategyUtils.FindSpecNameTarget("尤朵拉的火炮", targets_opposite_all)) //如果有随从，优先2技能
						{
							list.Add(new BattleTarget()
							{
								SkillId = StrategyUtils.FindSkillForName("恩佐斯之赐", merc_iter)?.Id ?? -1,
								SkillName = "恩佐斯之赐",
							});
						}
						else if (
								//通用情况1 如果两随从，有个克苏恩的触手，不值得开大，给克苏恩减cd更好
								(targets_friendly_all.Count == 5 && null == StrategyUtils.FindMercenaryForName("克苏恩的触手", targets_friendly_all)) ||
								//通用情况2， 如果有6个随从，直接开
								targets_friendly_all.Count == 6 ||
								//针对尤朵拉海盗队，开局抓炮，有1/3的概率存活，如果不3技能，也活不到下个回合，打输出
								null != StrategyUtils.FindMercenaryForName("尤朵拉的火炮", targets_friendly_all) ||
								//针对娜迦探险队，尽量不让贝恩的大招触发击杀效果
								null != StrategyUtils.FindMercenaryForName("贝恩·血蹄", targets_opposite_all) ||
								//针对敌方这个三个首发，第二回合，如果敌方亚煞极不开大，恩佐斯打输出，否则就死了
								(null != StrategyUtils.FindSpecNameTarget("亚煞极", targets_opposite_all) &&
								null != StrategyUtils.FindSpecNameTarget("魔像师卡扎库斯", targets_opposite_all) &&
								null != StrategyUtils.FindSpecNameTarget("沃金", targets_opposite_all))
							)
						{
							list.Add(new BattleTarget()
							{
								SkillId = StrategyUtils.FindSkillForName("腐化脏器", merc_iter)?.Id ?? -1,
								SkillName = "腐化脏器",
							});
						}
						//其他情况默认1技能
						list.Add(new BattleTarget()
						{
							SkillId = StrategyUtils.FindSkillForName("恩佐斯的子嗣", merc_iter)?.Id ?? -1,
							SkillName = "恩佐斯的子嗣",
						});
					}
					else if (merc_iter.Name == "尤格-萨隆")
					{
						if (StrategyUtils.Relevance_Pirate(targets_opposite_all.Concat(targets_opposite_graveyrad).ToList<Target>()) >= 2)
						{
							List<Target> focusTargets = new List<Target>();
							focusTargets.Add(StrategyUtils.FindSpecNameTarget("鞭笞者特里高雷", targets_opposite_valid));
							focusTargets.Add(StrategyUtils.FindSpecNameTarget("艾德温，迪菲亚首脑", targets_opposite_valid));
							focusTargets.Add(StrategyUtils.FindMinHealthTarget(targets_opposite_valid.FindAll((Target t) => t.Role != MY_TAG_ROLE.NEUTRAL && t.Role != MY_TAG_ROLE.INVALID)));
							Target common_target = StrategyUtils.GetTarget(focusTargets);
							list.Add(new BattleTarget()
							{
								TargetId = common_target?.Id ?? -1,
								TargetName = common_target?.Name ?? "",
								SkillId = StrategyUtils.FindSkillForName("狂乱凝视", merc_iter)?.Id ?? -1,
								SkillName = "狂乱凝视",
							});
						}
						else
						{
							List<Target> focusTargets = new List<Target>();
							focusTargets.Add(StrategyUtils.FindSpecNameTarget("克苏恩", targets_friendly));
							focusTargets.Add(StrategyUtils.FindSpecNameTarget("尤格-萨隆", targets_friendly));
							Target common_target = StrategyUtils.GetTarget(focusTargets);
							if (null != StrategyUtils.FindSpecNameTarget("希尔瓦娜斯·风行者", targets_opposite_all) ||
								null != StrategyUtils.FindSpecNameTarget("潮汐主母阿茜萨", targets_opposite_all))
							{
								list.Add(new BattleTarget()
								{
									SkillId = StrategyUtils.FindSkillForName("古神在上", merc_iter)?.Id ?? -1,
									SkillName = "古神在上",
								});
							}
							list.Add(new BattleTarget()
							{
								TargetId = common_target?.Id ?? -1,
								TargetName = common_target?.Name ?? "",
								TargetType = TARGETTYPE.FRIENDLY,
								SkillId = StrategyUtils.FindSkillForName("心灵癫狂", merc_iter)?.Id ?? -1,
								SkillName = "心灵癫狂",
							});
						}
					}
					else if (merc_iter.Name == "亚煞极")
					{
						List<Target> focusTargets = new List<Target>();
						string[] preKills = new string[]
						{   "瓦莉拉·萨古纳尔","鞭笞者特里高雷",
							"安娜科德拉", "玉珑", "游学者周卓","克苏恩",
							"沃金","艾萨拉女王","魔像师卡扎库斯","恩佐斯","希尔瓦娜斯·风行者",
							"艾德温，迪菲亚首脑","尤朵拉","伊莉斯·逐星",
							"冰雪之王洛克霍拉","巴琳达·斯通赫尔斯",
						};
						for (int i = 0; i < preKills.Length; i++)
						{
							focusTargets.Add(StrategyUtils.FindSpecNameTarget(preKills[i], targets_opposite_valid));
						}
						focusTargets.Add(StrategyUtils.FindMinHealthTarget(targets_opposite_valid, MY_TAG_ROLE.FIGHTER));
						Target common_target = StrategyUtils.GetTarget(focusTargets);
						if ((null != StrategyUtils.FindMercenaryForName("克苏恩", targets_friendly_all) && null == StrategyUtils.FindMercenaryForName("沃金", targets_friendly_all)) ||
							turn <= 2)//前两个回合
						{
							list.Add(new BattleTarget()
							{
								SkillId = StrategyUtils.FindSkillForName("无羁之怒", merc_iter)?.Id ?? -1,
								SkillName = "无羁之怒",
							});
							list.Add(new BattleTarget()
							{
								SkillId = StrategyUtils.FindSkillForName("亚煞极之力", merc_iter)?.Id ?? -1,
								SkillName = "亚煞极之力",
							});
						}
						else
						{
							list.Add(new BattleTarget()
							{
								SkillId = StrategyUtils.FindSkillForName("无羁之怒", merc_iter)?.Id ?? -1,
								SkillName = "无羁之怒",
							});
							list.Add(new BattleTarget()
							{
								TargetId = common_target?.Id ?? -1,
								TargetName = common_target?.Name ?? "",
								SkillId = StrategyUtils.FindSkillForName("亵渎攻击", merc_iter)?.Id ?? -1,
								SkillName = "亵渎攻击",
							});
						}
					}
					else if (merc_iter.Name == "克苏恩")
					{
						List<Target> focusTargets = new List<Target>();
						string[] preKills = new string[]
						{   "游学者周卓","鞭笞者特里高雷",
							"沃金","尤格-萨隆","贝恩·血蹄","艾萨拉女王","魔像师卡扎库斯","恩佐斯","希尔瓦娜斯·风行者",
							"艾德温，迪菲亚首脑","伊莉斯·逐星",
							"冰雪之王洛克霍拉","巴琳达·斯通赫尔斯",
						};
						for (int i = 0; i < preKills.Length; i++)
						{
							focusTargets.Add(StrategyUtils.FindSpecNameTarget(preKills[i], targets_opposite_valid));
						}
						focusTargets.Add(StrategyUtils.FindMinHealthTarget(targets_opposite_valid.FindAll((Target t) => t.Role == MY_TAG_ROLE.CASTER)));//打蓝色
						focusTargets.Add(StrategyUtils.FindMinHealthTarget(targets_opposite_valid.FindAll((Target t) => t.Role != MY_TAG_ROLE.NEUTRAL && t.Role != MY_TAG_ROLE.INVALID)));//打佣兵
						focusTargets.Add(StrategyUtils.FindMinHealthTarget(targets_opposite_valid));
						Target common_target = StrategyUtils.GetTarget(focusTargets);

						if (targets_opposite_all.Count == 1 && targets_opposite_all[0].Health <= 5 && targets_opposite_all[0].Name == "克苏恩")
						{
							list.Add(new BattleTarget()
							{
								SkillId = StrategyUtils.FindSkillForName("克苏恩的触手", merc_iter)?.Id ?? -1,
								SkillName = "克苏恩的触手",
							});
						}
						list.Add(new BattleTarget()
						{
							SkillId = StrategyUtils.FindSkillForName("克苏恩面具", merc_iter)?.Id ?? -1,
							SkillName = "克苏恩面具",
						});

						list.Add(new BattleTarget()
						{
							TargetId = common_target?.Id ?? -1,
							TargetName = common_target?.Name ?? "",
							SkillId = StrategyUtils.FindSkillForName("精神鞭笞", merc_iter)?.Id ?? -1,
							SkillName = "精神鞭笞",
						});
					}
					else if (merc_iter.Name == "沃金")
					{
						list.Add(new BattleTarget()
						{
							SkillId = StrategyUtils.FindSkillForName("虚弱诅咒", merc_iter)?.Id ?? -1,
							SkillName = "虚弱诅咒",
						});
						list.Add(new BattleTarget()
						{
							SkillId = StrategyUtils.FindSkillForName("暗影涌动", merc_iter)?.Id ?? -1,
							SkillName = "暗影涌动",
						});
					}
					else if (merc_iter.Name == "变装大师")
					{
						list.Add(new BattleTarget()
						{
							SkillId = StrategyUtils.FindSkillForName("流变打击", merc_iter)?.Id ?? -1,
							SkillName = "流变打击",
						});
						list.Add(new BattleTarget()
						{
							SkillId = StrategyUtils.FindSkillForName("邪恶计谋", merc_iter)?.Id ?? -1,
							SkillName = "邪恶计谋",
						});
					}
					else if (merc_iter.Name.IndexOf("克苏恩的触手") == 0 ||
						merc_iter.Name.IndexOf("恩佐斯的子嗣") == 0)
					{
						List<Target> focusTargets = new List<Target>();
						string[] preKills = new string[]
						{   "游学者周卓",
							"艾萨拉女王","魔像师卡扎库斯","恩佐斯","希尔瓦娜斯·风行者",
							"艾德温，迪菲亚首脑","伊莉斯·逐星","鞭笞者特里高雷",
							"冰雪之王洛克霍拉","巴琳达·斯通赫尔斯",
						};
						for (int i = 0; i < preKills.Length; i++)
						{
							focusTargets.Add(StrategyUtils.FindSpecNameTarget(preKills[i], targets_opposite_valid));
						}
						focusTargets.Add(StrategyUtils.FindMinHealthTarget(targets_opposite_valid.FindAll((Target t) => t.Role == MY_TAG_ROLE.CASTER)));//打蓝色
						focusTargets.Add(StrategyUtils.FindMinHealthTarget(targets_opposite_valid.FindAll((Target t) => t.Role != MY_TAG_ROLE.NEUTRAL && t.Role != MY_TAG_ROLE.INVALID)));//打佣兵
						focusTargets.Add(StrategyUtils.FindMinHealthTarget(targets_opposite_valid));
						Target common_target = StrategyUtils.GetTarget(focusTargets);
						list.Add(new BattleTarget()
						{
							TargetId = common_target?.Id ?? -1,
							TargetName = common_target?.Name ?? "",
							SkillId = StrategyUtils.FindSkillForName("攻击", merc_iter)?.Id ?? -1,
							SkillName = "攻击",
						});
					}
					else if (merc_iter.Name.IndexOf("盔中寄居蟹") == 0 ||
						merc_iter.Name.IndexOf("剑鱼") == 0 ||
						merc_iter.Name.IndexOf("闪光翻车鱼") == 0)
					{
						list.Add(new BattleTarget()
						{
							MercName = merc_iter.Name,
							NeedActive = false,
						});
					}
				}
			}
			catch (Exception ex)
			{
				Console.WriteLine("空间名：" + ex.Source + "；" + '\n' +
					"方法名：" + ex.TargetSite + '\n' +
					"故障点：" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf("\\") + 1, ex.StackTrace.Length - ex.StackTrace.LastIndexOf("\\") - 1) + '\n' +
					"错误提示：" + ex.Message + '\n' +
					"XXX：" + ex.ToString()
					);
			}

			return list;
		}

		public override string Name
		{
			get { return "古神队"; }
		}
	}
}