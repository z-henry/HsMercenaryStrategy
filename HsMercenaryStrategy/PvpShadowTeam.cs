using System;
using System.Collections.Generic;
using System.Linq;

namespace HsMercenaryStrategy
{
	
	public class PvpShadowTeam : IStrategy
	{

		public (int hand_index, int play_index) GetEnterOrder(List<Target> hand_mercenaries, List<Target> play_mercenaries)
		{
			return (0, play_mercenaries.Count);
		}
		public List<BattleTarget> GetBattleTargets(int turn, List<Target> targets_opposite_all, List<Target> targets_friendly_all, List<Target> targets_opposite_graveyrad)
		{
			List<BattleTarget> list = new List<BattleTarget>();
			var targets_opposite_valid = targets_opposite_all.FindAll((Target t) => t.Enable == true);
			var targets_friendly = targets_friendly_all.FindAll((Target t) => t.Enable == true);

			try
			{
				foreach(var merc_iter in targets_friendly_all)
				{
					if (merc_iter.Name == "亚煞极")
					{
						if (null != StrategyUtils.FindMercenaryForName("魔像师卡扎库斯", targets_friendly_all) &&
							null == StrategyUtils.FindMercenaryForName("希尔瓦娜斯·风行者", targets_friendly_all))
						{
							List<Target> focusTargets = new List<Target>();
							focusTargets.Add(StrategyUtils.FindSpecNameTarget("奈法利安", targets_opposite_valid));
							focusTargets.Add(StrategyUtils.FindSpecNameTarget("瓦莉拉·萨古纳尔", targets_opposite_valid));
							focusTargets.Add(StrategyUtils.FindSpecNameTarget("鞭笞者特里高雷", targets_opposite_valid));
							focusTargets.Add(StrategyUtils.FindSpecNameTarget("伊莉斯·逐星", targets_opposite_valid));
							focusTargets.Add(StrategyUtils.FindSpecNameTarget("冰雪之王洛克霍拉", targets_opposite_valid));
							focusTargets.Add(StrategyUtils.FindSpecNameTarget("吉安娜·普罗德摩尔", targets_opposite_valid));
							focusTargets.Add(StrategyUtils.FindSpecNameTarget("泰兰德·语风", targets_opposite_valid));
							focusTargets.Add(StrategyUtils.FindSpecNameTarget("珑心", targets_opposite_valid));
							focusTargets.Add(StrategyUtils.FindSpecNameTarget("米尔豪斯·法力风暴", targets_opposite_valid));
							focusTargets.Add(StrategyUtils.FindSpecNameTarget("希尔瓦娜斯·风行者", targets_opposite_valid));
							focusTargets.Add(StrategyUtils.FindSpecNameTarget("沃金", targets_opposite_valid));
							focusTargets.Add(StrategyUtils.FindSpecNameTarget("安娜科德拉", targets_opposite_valid));
							focusTargets.Add(StrategyUtils.FindSpecNameTarget("周卓", targets_opposite_valid));
							focusTargets.Add(StrategyUtils.FindSpecNameTarget("恩佐斯", targets_opposite_valid));
							focusTargets.Add(StrategyUtils.FindMinHealthTarget(targets_opposite_valid));
							Target common_target = StrategyUtils.GetTarget(focusTargets);

							list.Add(new BattleTarget()
							{
								TargetId = common_target?.Id ?? -1,
								TargetName = common_target?.Name ?? "",
								SkillId = StrategyUtils.FindSkillForName("亵渎攻击", merc_iter)?.Id ?? -1,
								SkillName = "亵渎攻击",
							}); ;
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
								SkillId = StrategyUtils.FindSkillForName("亚煞极之力", merc_iter)?.Id ?? -1,
								SkillName = "亚煞极之力",
							});
						}

					}
					else if (merc_iter.Name == "魔像师卡扎库斯")
					{
						if (true == StrategyUtils.Relevance_Shadow(targets_opposite_all.Concat(targets_opposite_graveyrad).ToList<Target>()))
						{
							if(turn<3)
							{
								list.Add(new BattleTarget()
								{
									SkillId = StrategyUtils.FindSkillForName("构筑魔像", merc_iter)?.Id ?? -1,
									SubSkillIndex = 2,
									SkillName = "构筑魔像-2",
								});
							}
							else
							{
								list.Add(new BattleTarget()
								{
									SkillId = StrategyUtils.FindSkillForName("暗影之爪", merc_iter)?.Id ?? -1,
									SkillName = "暗影之爪",
								});
							}
						}
						else if (null != StrategyUtils.FindMercenaryForName("瓦尔登·晨拥", targets_opposite_all) ||
							null != StrategyUtils.FindMercenaryForName("亚煞极", targets_friendly_all))
						{
							list.Add(new BattleTarget()
							{
								SkillId = StrategyUtils.FindSkillForName("构筑魔像", merc_iter)?.Id ?? -1,
								SubSkillIndex = 1,
								SkillName = "构筑魔像-1",
							});
						}
						else if (null != StrategyUtils.FindMercenaryForName("沃金", targets_friendly_all))
						{
							list.Add(new BattleTarget()
							{
								SkillId = StrategyUtils.FindSkillForName("构筑魔像", merc_iter)?.Id ?? -1,
								SubSkillIndex = 0,
								SkillName = "构筑魔像-0",
							});
						}
						else if (null != StrategyUtils.FindMercenaryForName("希尔瓦娜斯·风行者", targets_friendly_all))
						{
							list.Add(new BattleTarget()
							{
								SkillId = StrategyUtils.FindSkillForName("构筑魔像", merc_iter)?.Id ?? -1,
								SubSkillIndex = 2,
								SkillName = "构筑魔像-2",
							});
						}
						else if (null != StrategyUtils.FindMercenaryForName("巫妖王", targets_friendly_all))
						{
							list.Add(new BattleTarget()
							{
								SkillId = StrategyUtils.FindSkillForName("构筑魔像", merc_iter)?.Id ?? -1,
								SubSkillIndex = 0,
								SkillName = "构筑魔像-0",
							});
						}
						else
						{
							list.Add(new BattleTarget()
							{
								SkillId = StrategyUtils.FindSkillForName("暗影之爪", merc_iter)?.Id ?? -1,
								SkillName = "暗影之爪",
							});
						}

					}
					else if (merc_iter.Name == "沃金")
					{
						List<Target> focusTargets = new List<Target>();
						focusTargets.Add(StrategyUtils.FindSpecNameTarget("巴琳达·斯通赫尔斯", targets_opposite_valid));
						focusTargets.Add(StrategyUtils.FindSpecNameTarget("鞭笞者特里高雷", targets_opposite_valid));
						focusTargets.Add(StrategyUtils.FindSpecNameTarget("玉珑", targets_opposite_valid));
						focusTargets.Add(StrategyUtils.FindSpecNameTarget("伊莉斯·逐星", targets_opposite_valid));
						focusTargets.Add(StrategyUtils.FindSpecNameTarget("冰雪之王洛克霍拉", targets_opposite_valid));
						focusTargets.Add(StrategyUtils.FindSpecNameTarget("吉安娜·普罗德摩尔", targets_opposite_valid));
						focusTargets.Add(StrategyUtils.FindSpecNameTarget("珑心", targets_opposite_valid));
						focusTargets.Add(StrategyUtils.FindSpecNameTarget("米尔豪斯·法力风暴", targets_opposite_valid));
						focusTargets.Add(StrategyUtils.FindSpecNameTarget("希尔瓦娜斯·风行者", targets_opposite_valid));
						focusTargets.Add(StrategyUtils.FindSpecNameTarget("沃金", targets_opposite_valid));
						focusTargets.Add(StrategyUtils.FindSpecNameTarget("周卓", targets_opposite_valid));
						focusTargets.Add(StrategyUtils.FindSpecNameTarget("恩佐斯", targets_opposite_valid));
						focusTargets.Add(StrategyUtils.FindMinHealthTarget(targets_opposite_valid.FindAll((Target t) => t.Role != TAG_ROLE.NEUTRAL && t.Role != TAG_ROLE.INVALID)));
						focusTargets.Add(StrategyUtils.FindMinHealthTarget(targets_opposite_valid));
						Target common_target = StrategyUtils.GetTarget(focusTargets);

						list.Add(new BattleTarget()
						{
							SkillId = StrategyUtils.FindSkillForName("暗影涌动", merc_iter)?.Id ?? -1,
							SkillName = "暗影涌动",
						});
						list.Add(new BattleTarget()
						{
							SkillId = StrategyUtils.FindSkillForName("虚弱诅咒", merc_iter)?.Id ?? -1,
							SkillName = "虚弱诅咒",
						});
						list.Add(new BattleTarget()
						{
							TargetId = common_target?.Id ?? -1,
							TargetName = common_target?.Name ?? "",
							SkillId = StrategyUtils.FindSkillForName("暗影震击", merc_iter)?.Id ?? -1,
							SkillName = "暗影震击",
						});
					}
					else if (merc_iter.Name == "希尔瓦娜斯·风行者")
					{
						List<Target> focusTargets = new List<Target>();
						focusTargets.Add(StrategyUtils.FindSpecNameTarget("沃金", targets_opposite_valid));
						focusTargets.Add(StrategyUtils.FindSpecNameTarget("巴琳达·斯通赫尔斯", targets_opposite_valid));
						focusTargets.Add(StrategyUtils.FindSpecNameTarget("变装大师", targets_opposite_valid));
						focusTargets.Add(StrategyUtils.FindSpecNameTarget("鞭笞者特里高雷", targets_opposite_valid));
						focusTargets.Add(StrategyUtils.FindSpecNameTarget("伊莉斯·逐星", targets_opposite_valid));
						focusTargets.Add(StrategyUtils.FindSpecNameTarget("冰雪之王洛克霍拉", targets_opposite_valid));
						focusTargets.Add(StrategyUtils.FindSpecNameTarget("吉安娜·普罗德摩尔", targets_opposite_valid));
						focusTargets.Add(StrategyUtils.FindSpecNameTarget("珑心", targets_opposite_valid));
						focusTargets.Add(StrategyUtils.FindSpecNameTarget("米尔豪斯·法力风暴", targets_opposite_valid));
						focusTargets.Add(StrategyUtils.FindSpecNameTarget("希尔瓦娜斯·风行者", targets_opposite_valid));
						focusTargets.Add(StrategyUtils.FindSpecNameTarget("希奈丝特拉", targets_opposite_valid));
						focusTargets.Add(StrategyUtils.FindSpecNameTarget("周卓", targets_opposite_valid));
						focusTargets.Add(StrategyUtils.FindSpecNameTarget("恩佐斯", targets_opposite_valid));
						focusTargets.Add(StrategyUtils.FindMinHealthTarget(targets_opposite_valid.FindAll((Target t) => t.Role != TAG_ROLE.NEUTRAL && t.Role != TAG_ROLE.INVALID)));
						focusTargets.Add(StrategyUtils.FindMinHealthTarget(targets_opposite_valid));
						Target common_target = StrategyUtils.GetTarget(focusTargets);

						list.Add(new BattleTarget()
						{
							SkillId = StrategyUtils.FindSkillForName("重拾灵魂", merc_iter)?.Id ?? -1,
							SkillName = "重拾灵魂",
						});
						list.Add(new BattleTarget()
						{
							TargetId = common_target?.Id ?? -1,
							TargetName = common_target?.Name ?? "",
							SkillId = StrategyUtils.FindSkillForName("女妖之箭", merc_iter)?.Id ?? -1,
							SkillName = "女妖之箭",
						});

					}
					else if (merc_iter.Name == "艾萨拉女王")
					{
						List<Target> focusTargets = new List<Target>();
						focusTargets.Add(StrategyUtils.FindSpecNameTarget("鞭笞者特里高雷", targets_opposite_valid));
						focusTargets.Add(StrategyUtils.FindSpecNameTarget("玉珑", targets_opposite_valid));
						focusTargets.Add(StrategyUtils.FindSpecNameTarget("变装大师", targets_opposite_valid));
						focusTargets.Add(StrategyUtils.FindSpecNameTarget("冰雪之王洛克霍拉", targets_opposite_valid));
						focusTargets.Add(StrategyUtils.FindSpecNameTarget("凯恩·血蹄", targets_opposite_valid));
						focusTargets.Add(StrategyUtils.FindSpecNameTarget("巫妖王", targets_opposite_valid));
						focusTargets.Add(StrategyUtils.FindSpecNameTarget("穆克拉", targets_opposite_valid));
						Target common_target = StrategyUtils.GetTarget(focusTargets);

						if (null != StrategyUtils.FindMercenaryForName("沃金", targets_friendly_all))
						{
							list.Add(new BattleTarget()
							{
								SkillId = StrategyUtils.FindSkillForName("法师巅峰", merc_iter)?.Id ?? -1,
								SkillName = "法师巅峰",
							});
							list.Add(new BattleTarget()
							{
								SkillId = StrategyUtils.FindSkillForName("傲人训诫", merc_iter)?.Id ?? -1,
								SkillName = "傲人训诫",
							});
						}
						else if (common_target == null)
						{
							list.Add(new BattleTarget()
							{
								SkillId = StrategyUtils.FindSkillForName("傲人训诫", merc_iter)?.Id ?? -1,
								SkillName = "傲人训诫",
							});
						}
						focusTargets.Add(StrategyUtils.FindMinHealthTarget(targets_opposite_valid));
						common_target = StrategyUtils.GetTarget(focusTargets);
						list.Add(new BattleTarget()
						{
							TargetId = common_target?.Id ?? -1,
							TargetName = common_target?.Name ?? "",
							SkillId = StrategyUtils.FindSkillForName("变换之潮", merc_iter)?.Id ?? -1,
							SkillName = "变换之潮",
						});

					}
					else if (merc_iter.Name == "巫妖王")
					{

						if (null != StrategyUtils.FindMercenaryForName("希尔瓦娜斯·风行者", targets_friendly_all) &&
							null != StrategyUtils.FindMaxLossHealthTarget(targets_friendly))
						{
							List<Target> focusTargets = new List<Target>();
							focusTargets.Add(StrategyUtils.FindMaxLossHealthTarget(targets_friendly));
							Target common_target = StrategyUtils.GetTarget(focusTargets);
							list.Add(new BattleTarget()
							{
								TargetId = common_target?.Id ?? -1,
								TargetName = common_target?.Name ?? "",
								SkillId = StrategyUtils.FindSkillForName("凋零缠绕", merc_iter)?.Id ?? -1,
								TargetType = TARGETTYPE.FRIENDLY,
								SkillName = "凋零缠绕",
							});
						}
						else
						{
							List<Target> focusTargets = new List<Target>();
							focusTargets.Add(StrategyUtils.FindSpecNameTarget("泰兰德·语风", targets_opposite_valid));
							focusTargets.Add(StrategyUtils.FindSpecNameTarget("希奈丝特拉", targets_opposite_valid));
							focusTargets.Add(StrategyUtils.FindSpecNameTarget("迪亚波罗", targets_opposite_valid));
							focusTargets.Add(StrategyUtils.FindSpecNameTarget("冰雪之王洛克霍拉", targets_opposite_valid));
							focusTargets.Add(StrategyUtils.FindMinHealthTarget(targets_opposite_valid.FindAll((Target t) => t.Role != TAG_ROLE.NEUTRAL && t.Role != TAG_ROLE.INVALID)));
							focusTargets.Add(StrategyUtils.FindMinHealthTarget(targets_opposite_valid));
							Target common_target = StrategyUtils.GetTarget(focusTargets);
							list.Add(new BattleTarget()
							{
								TargetId = common_target?.Id ?? -1,
								TargetName = common_target?.Name ?? "",
								SkillId = StrategyUtils.FindSkillForName("凋零缠绕", merc_iter)?.Id ?? -1,
								SkillName = "凋零缠绕",
							});
						}

					}
					else if (merc_iter.Name == "希奈丝特拉")
					{
						List<Target> focusTargets = new List<Target>();
						focusTargets.Add(StrategyUtils.FindMinHealthTarget(targets_friendly));
						Target common_target = StrategyUtils.GetTarget(focusTargets);

						list.Add(new BattleTarget()
						{
							SkillId = StrategyUtils.FindSkillForName("暮光灭绝", merc_iter)?.Id ?? -1,
							SkillName = "暮光灭绝",
						});
						list.Add(new BattleTarget()
						{
							TargetId = common_target?.Id ?? -1,
							TargetName = common_target?.Name ?? "",
							SkillId = StrategyUtils.FindSkillForName("法力壁垒", merc_iter)?.Id ?? -1,
							SkillName = "法力壁垒",
						});

					}
					else if (merc_iter.Name.IndexOf("大型魔像") == 0 ||
						merc_iter.Name.IndexOf("超级魔像") == 0 ||
						merc_iter.Name.IndexOf("小型魔像") == 0)
					{
						List<Target> focusTargets = new List<Target>();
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
			return PvpShadowTeam.StrategyName;
		}

		
		public static string StrategyName = "暗影队";
	}
}
