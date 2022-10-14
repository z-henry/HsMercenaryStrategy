using System;
using System.Collections.Generic;
using System.Linq;

namespace HsMercenaryStrategy
{

	public class PvpArcNatural : IStrategy
	{
		public (int hand_index, int play_index) GetEnterOrder(List<Target> hand_mercenaries, List<Target> play_mercenaries, Dictionary<HsMercenaryStrategy.TAG_ROLE, int> dictOppositeRoleCount,
			List<Target> targets_opposite, List<Target> targets_opposite_graveyrad)
		{
			int 麦迪文 = StrategyUtils.FindMercenaryIndexForName("麦迪文", hand_mercenaries);
			if (麦迪文 != -1)
				return (麦迪文, play_mercenaries.Count);
			int 卡德加 = StrategyUtils.FindMercenaryIndexForName("卡德加", hand_mercenaries);
			if (卡德加 != -1)
				return (卡德加, play_mercenaries.Count);
			int 大法师卡德加 = StrategyUtils.FindMercenaryIndexForName("大法师卡德加", hand_mercenaries);
			if (大法师卡德加 != -1)
				return (大法师卡德加, play_mercenaries.Count);
			int 闪狐 = StrategyUtils.FindMercenaryIndexForName("闪狐", hand_mercenaries);
			if (闪狐 != -1)
				return (闪狐, play_mercenaries.Count);
			int 伊瑟拉 = StrategyUtils.FindMercenaryIndexForName("伊瑟拉", hand_mercenaries);
			if (伊瑟拉 != -1)
				return (伊瑟拉, play_mercenaries.Count);
			int 贝恩_血蹄 = StrategyUtils.FindMercenaryIndexForName("贝恩·血蹄", hand_mercenaries);
			if (贝恩_血蹄 != -1)
				return (贝恩_血蹄, play_mercenaries.Count);
			int 泰兰德_语风 = StrategyUtils.FindMercenaryIndexForName("泰兰德·语风", hand_mercenaries);
			if (泰兰德_语风 != -1)
				return (泰兰德_语风, play_mercenaries.Count);
			return (0, play_mercenaries.Count);
		}
		public List<BattleTarget> GetBattleTargets(int turn, List<Target> targets_opposite_all, List<Target> targets_friendly_all, List<Target> targets_opposite_graveyrad)
		{
			List<BattleTarget> list = new List<BattleTarget>();
			var targets_opposite_valid = targets_opposite_all.FindAll((Target t) => t.Enable == true);
			var targets_friendly = targets_friendly_all.FindAll((Target t) => t.Enable == true);

			try
			{
				foreach (var merc_iter in targets_friendly_all)
				{
					if (merc_iter.Name == "卡德加")
					{
						List<Target> focusTargets = new List<Target>();
						string[] preKills = new string[]
						{   "伊莉斯·逐星","鞭笞者特里高雷",
							"安娜科德拉", "周卓","玛法里奥·怒风","古夫·符文图腾",
							"亚煞极","恩佐斯",
							"沃金","克苏恩","希尔瓦娜斯·风行者","魔像师卡扎库斯","艾萨拉女王",

							"冰雪之王洛克霍拉","巴琳达·斯通赫尔斯","泰兰德·语风", "希奈丝特拉",
							"珑心", "米尔豪斯·法力风暴","火车王里诺艾",
						};
						for (int i = 0; i < preKills.Length; i++)
						{
							focusTargets.Add(StrategyUtils.FindSpecNameTarget(preKills[i], targets_opposite_valid));
						}
						//打红色
						focusTargets.Add(StrategyUtils.FindMinHealthTarget(
							targets_opposite_valid.FindAll((Target t) => t.Role == TAG_ROLE.TANK)));
						//打佣兵
						focusTargets.Add(StrategyUtils.FindMinHealthTarget(
							targets_opposite_valid.FindAll((Target t) => t.Role != TAG_ROLE.NEUTRAL && t.Role != TAG_ROLE.INVALID)));
						Target common_target = StrategyUtils.GetTarget(focusTargets);

						list.Add(new BattleTarget()
						{
							SkillId = StrategyUtils.FindSkillForName("暴风雪", merc_iter)?.Id ?? -1,
							SkillName = "暴风雪",
						});
						list.Add(new BattleTarget()
						{
							SkillId = StrategyUtils.FindSkillForName("炉火", merc_iter)?.Id ?? -1,
							SkillName = "炉火",
						});
					}
					else if (merc_iter.Name == "大法师卡德加")
					{
						List<Target> focusTargets = new List<Target>();
						string[] preKills = new string[]
						{   "伊莉斯·逐星","鞭笞者特里高雷",
							"安娜科德拉", "周卓","玛法里奥·怒风","古夫·符文图腾",
							"亚煞极","恩佐斯",
							"沃金","克苏恩","希尔瓦娜斯·风行者","魔像师卡扎库斯","艾萨拉女王",

							"冰雪之王洛克霍拉","巴琳达·斯通赫尔斯","泰兰德·语风", "希奈丝特拉",
							"珑心", "米尔豪斯·法力风暴","火车王里诺艾",
						};
						for (int i = 0; i < preKills.Length; i++)
						{
							focusTargets.Add(StrategyUtils.FindSpecNameTarget(preKills[i], targets_opposite_valid));
						}
						//打红色
						focusTargets.Add(StrategyUtils.FindMinHealthTarget(
							targets_opposite_valid.FindAll((Target t) => t.Role == TAG_ROLE.TANK)));
						//打佣兵
						focusTargets.Add(StrategyUtils.FindMinHealthTarget(
							targets_opposite_valid.FindAll((Target t) => t.Role != TAG_ROLE.NEUTRAL && t.Role != TAG_ROLE.INVALID)));
						Target common_target = StrategyUtils.GetTarget(focusTargets);

						list.Add(new BattleTarget()
						{
							SkillId = StrategyUtils.FindSkillForName("大法师新星", merc_iter)?.Id ?? -1,
							SkillName = "大法师新星",
							TargetId = common_target?.Id ?? -1,
							TargetName = common_target?.Name ?? "",
						});
						list.Add(new BattleTarget()
						{
							SkillId = StrategyUtils.FindSkillForName("三系制霸", merc_iter)?.Id ?? -1,
							SkillName = "三系制霸",
							SubSkillName = "暴风雪"
						});
					}
					else if (merc_iter.Name == "麦迪文")
					{
						List<Target> focusTargets = new List<Target>();
						string[] preKills = new string[]
						{
							"伊莉斯·逐星","鞭笞者特里高雷",
							"安娜科德拉", "周卓","玛法里奥·怒风","古夫·符文图腾",
							"亚煞极","恩佐斯",
							"沃金","克苏恩","希尔瓦娜斯·风行者","魔像师卡扎库斯","艾萨拉女王",

							"冰雪之王洛克霍拉","巴琳达·斯通赫尔斯","泰兰德·语风", "希奈丝特拉",
							"珑心", "米尔豪斯·法力风暴","火车王里诺艾",
						};
						for (int i = 0; i < preKills.Length; i++)
						{
							focusTargets.Add(StrategyUtils.FindSpecNameTarget(preKills[i], targets_opposite_valid));
						}
						//打绿色
						focusTargets.Add(StrategyUtils.FindMinHealthTarget(
							targets_opposite_valid.FindAll((Target t) => t.Role == TAG_ROLE.FIGHTER)));
						//打佣兵
						focusTargets.Add(StrategyUtils.FindMinHealthTarget(
							targets_opposite_valid.FindAll((Target t) => t.Role != TAG_ROLE.NEUTRAL && t.Role != TAG_ROLE.INVALID)));
						Target common_target = StrategyUtils.GetTarget(focusTargets);

						list.Add(new BattleTarget()
						{
							SkillId = StrategyUtils.FindSkillForName("奥术裂隙", merc_iter)?.Id ?? -1,
							SkillName = "奥术裂隙",
							TargetId = common_target?.Id ?? -1,
							TargetName = common_target?.Name ?? "",
						});
					}
					else if (merc_iter.Name == "闪狐")
					{
						List<Target> focusTargets = new List<Target>();
						string[] preKills = new string[]
						{
							"伊莉斯·逐星","鞭笞者特里高雷",
							"安娜科德拉", "周卓","玛法里奥·怒风","古夫·符文图腾",
							"亚煞极","恩佐斯",
							"希尔瓦娜斯·风行者","沃金","克苏恩","魔像师卡扎库斯","艾萨拉女王",

							"冰雪之王洛克霍拉","巴琳达·斯通赫尔斯","泰兰德·语风", "希奈丝特拉",
							"珑心", "米尔豪斯·法力风暴","火车王里诺艾",
						};
						for (int i = 0; i < preKills.Length; i++)
						{
							focusTargets.Add(StrategyUtils.FindSpecNameTarget(preKills[i], targets_opposite_valid));
						}
						//打红色
						focusTargets.Add(StrategyUtils.FindMinHealthTarget(
							targets_opposite_valid.FindAll((Target t) => t.Role == TAG_ROLE.TANK)));
						//打佣兵
						focusTargets.Add(StrategyUtils.FindMinHealthTarget(
							targets_opposite_valid.FindAll((Target t) => t.Role != TAG_ROLE.NEUTRAL && t.Role != TAG_ROLE.INVALID)));
						Target common_target = StrategyUtils.GetTarget(focusTargets);
						if (null != StrategyUtils.FindMercenaryForName("伊瑟拉", targets_friendly_all)
							|| null != StrategyUtils.FindMercenaryForName("贝恩·血蹄", targets_friendly_all)
							|| null != StrategyUtils.FindMercenaryForName("大法师卡德加", targets_friendly_all))
						{
							list.Add(new BattleTarget()
							{
								SkillId = StrategyUtils.FindSkillForName("法力闪现", merc_iter)?.Id ?? -1,
								SkillName = "法力闪现",
							});
						}
						else
							list.Add(new BattleTarget()
							{
								SkillId = StrategyUtils.FindSkillForName("奥术飞掷", merc_iter)?.Id ?? -1,
								SkillName = "奥术飞掷",
								TargetId = common_target?.Id ?? -1,
								TargetName = common_target?.Name ?? "",
							});
					}
					else if (merc_iter.Name == "伊瑟拉")
					{

						List<Target> focusTargets = new List<Target>();
						string[] preKills = new string[]
						{   "鞭笞者特里高雷",
							"安娜科德拉", "周卓","玛法里奥·怒风","古夫·符文图腾",
							"亚煞极","恩佐斯",
							"沃金","克苏恩","希尔瓦娜斯·风行者","魔像师卡扎库斯","艾萨拉女王",
							"伊莉斯·逐星",
							"冰雪之王洛克霍拉","巴琳达·斯通赫尔斯","泰兰德·语风", "希奈丝特拉",
							"珑心", "米尔豪斯·法力风暴",
						};
						for (int i = 0; i < preKills.Length; i++)
						{
							focusTargets.Add(StrategyUtils.FindSpecNameTarget(preKills[i], targets_opposite_valid));
						}
						//打红色
						focusTargets.Add(StrategyUtils.FindMinHealthTarget(
							targets_opposite_valid.FindAll((Target t) => t.Role == TAG_ROLE.CASTER)));
						Target common_target = StrategyUtils.GetTarget(focusTargets);
						list.Add(new BattleTarget()
						{

							SkillId = StrategyUtils.FindSkillForName("翡翠梦境", merc_iter)?.Id ?? -1,
							SkillName = "翡翠梦境-1",
							SubSkillIndex = 1,
						});
						list.Add(new BattleTarget()
						{
							TargetId = common_target?.Id ?? -1,
							TargetName = common_target?.Name ?? "",
							SkillId = StrategyUtils.FindSkillForName("翠绿吐息", merc_iter)?.Id ?? -1,
							SkillName = "翠绿吐息",
						});
					}
					else if (merc_iter.Name == "贝恩·血蹄")
					{

						//奶佣兵血量最少的
						Target common_target = StrategyUtils.FindMaxLossHealthTarget(targets_friendly);

						list.Add(new BattleTarget()
						{
							SkillId = StrategyUtils.FindSkillForName("大地母亲之怒", merc_iter)?.Id ?? -1,
							SkillName = "大地母亲之怒",
						});
						list.Add(new BattleTarget()
						{
							TargetId = common_target?.Id ?? -1,
							TargetName = common_target?.Name ?? "",
							TargetType = TARGETTYPE.FRIENDLY,
							SkillId = StrategyUtils.FindSkillForName("治疗链", merc_iter)?.Id ?? -1,
							SkillName = "治疗链"
						});
						common_target = StrategyUtils.FindMinHealthTarget(targets_opposite_valid.FindAll((Target t) => t.Role == TAG_ROLE.FIGHTER));
						list.Add(new BattleTarget()
						{
							TargetId = common_target?.Id ?? -1,
							TargetName = common_target?.Name ?? "",
							SkillId = StrategyUtils.FindSkillForName("莫高雷之力", merc_iter)?.Id ?? -1,
							SkillName = "莫高雷之力",
						});
					}
					else if (merc_iter.Name == "泰兰德·语风")
					{
						if (null != StrategyUtils.FindSpecNameTarget("贝恩·血蹄", targets_friendly_all)
							|| null != StrategyUtils.FindSpecNameTarget("伊瑟拉", targets_friendly_all))
						{
							list.Add(new BattleTarget()
							{
								SkillId = StrategyUtils.FindSkillForName("艾露恩的赐福", merc_iter)?.Id ?? -1,
								SkillName = "艾露恩的赐福",
							});
						}
						list.Add(new BattleTarget()
						{
							SkillId = StrategyUtils.FindSkillForName("奥术齐射", merc_iter)?.Id ?? -1,
							SkillName = "奥术齐射",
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
					else if ( merc_iter.Name.IndexOf("根基图腾") == 0)
					{
						if (null != StrategyUtils.FindMercenaryForName("贝恩·血蹄", targets_opposite_all))
						{
							list.Add(new BattleTarget()
							{
								SkillId = StrategyUtils.FindSkillForName("攻击", merc_iter)?.Id ?? -1,
								SkillName = "攻击",
							});
						}
						else
						{
							list.Add(new BattleTarget()
							{
								MercName = merc_iter.Name,
								NeedActive = false,
							});
						}
					}
					else if (merc_iter.Name.IndexOf("奥术结界") == 0)
					{
						if (turn == 2 && null == StrategyUtils.FindMercenaryForName("鞭笞者特里高雷", targets_opposite_all)
							&& null == StrategyUtils.FindMercenaryForName("沃金", targets_opposite_all))
						{
							list.Add(new BattleTarget()
							{
								SkillId = StrategyUtils.FindSkillForName("攻击", merc_iter)?.Id ?? -1,
								SkillName = "攻击",
							});
						}
						else
						{
							list.Add(new BattleTarget()
							{
								MercName = merc_iter.Name,
								NeedActive = false,
							});
						}

					}

				}
			}
			catch (Exception ex)
			{
				Out.Log("空间名：" + ex.Source + "；" + '\n' +
					"方法名：" + ex.TargetSite + '\n' +
					"故障点：" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf("\\") + 1, ex.StackTrace.Length - ex.StackTrace.LastIndexOf("\\") - 1) + '\n' +
					"错误提示：" + ex.Message + '\n' +
					"XXX：" + ex.ToString()
					);
			}

			return list;
		}


		public string Name()
		{
			return PvpArcNatural.StrategyName;
		}


		public static string StrategyName = "奥术自然队";
	}
}
