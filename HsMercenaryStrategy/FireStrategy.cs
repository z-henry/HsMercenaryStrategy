using System;
using System.Collections.Generic;

namespace HsMercenaryStrategy
{
	
	public class FireStrategy : IStrategy
	{

		public (int hand_index, int play_index) GetEnterOrder(List<Target> hand_mercenaries, List<Target> play_mercenaries, Dictionary<HsMercenaryStrategy.TAG_ROLE, int> dictOppositeRoleCount,
			List<Target> targets_opposite, List<Target> targets_opposite_graveyrad)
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
				foreach (var merc_iter in targets_friendly_all)
				{
					if (merc_iter.Name == "安东尼达斯")
					{
						List<Target> focusTargets = new List<Target>();
						focusTargets.Add(StrategyUtils.FindMaxHealthTarget(targets_opposite_valid.FindAll((Target t) => t.Role == TAG_ROLE.TANK)));
						focusTargets.Add(StrategyUtils.FindMaxHealthTarget(targets_opposite_valid.FindAll((Target t) => t.Role != TAG_ROLE.NEUTRAL && t.Role != TAG_ROLE.INVALID)));
						focusTargets.Add(StrategyUtils.FindMaxHealthTarget(targets_opposite_valid));
						Target common_target = StrategyUtils.GetTarget(focusTargets);
						list.Add(new BattleTarget()
						{
							TargetId = common_target?.Id ?? -1,
							TargetName = common_target?.Name ?? "",
							SkillId = StrategyUtils.FindSkillForName("火球术", merc_iter)?.Id ?? -1,
							SkillName = "火球术",
						});
					}
					else if (merc_iter.Name == "赤精")
					{
						List<Target> focusTargets = new List<Target>();
						focusTargets.Add(StrategyUtils.FindMaxHealthTarget(targets_opposite_valid.FindAll((Target t) => t.Role == TAG_ROLE.TANK)));
						focusTargets.Add(StrategyUtils.FindMaxHealthTarget(targets_opposite_valid.FindAll((Target t) => t.Role != TAG_ROLE.NEUTRAL && t.Role != TAG_ROLE.INVALID)));
						focusTargets.Add(StrategyUtils.FindMaxHealthTarget(targets_opposite_valid));
						Target common_target = StrategyUtils.GetTarget(focusTargets);

						list.Add(new BattleTarget()
						{
							TargetId = common_target?.Id ?? -1,
							TargetName = common_target?.Name ?? "",
							SkillId = StrategyUtils.FindSkillForName("烈焰之歌", merc_iter)?.Id ?? -1,
							SkillName = "烈焰之歌",
						});
					}
					else if (merc_iter.Name == "巴琳达·斯通赫尔斯")
					{
						List<Target> focusTargets = new List<Target>();
						focusTargets.Add(StrategyUtils.FindMaxHealthTarget(targets_opposite_valid.FindAll((Target t) => t.Role == TAG_ROLE.CASTER)));
						focusTargets.Add(StrategyUtils.FindMaxHealthTarget(targets_opposite_valid.FindAll((Target t) => t.Role != TAG_ROLE.NEUTRAL && t.Role != TAG_ROLE.INVALID)));
						focusTargets.Add(StrategyUtils.FindMaxHealthTarget(targets_opposite_valid));
						Target common_target = StrategyUtils.GetTarget(focusTargets);

						list.Add(new BattleTarget()
						{
							TargetId = common_target?.Id ?? -1,
							TargetName = common_target?.Name ?? "",
							SkillId = StrategyUtils.FindSkillForName("烈焰之刺", merc_iter)?.Id ?? -1,
							SkillName = "烈焰之刺",
						});
					}
					else if (merc_iter.Name == "迦顿男爵")
					{
						list.Add(new BattleTarget()
						{
							SkillId = StrategyUtils.FindSkillForName("地狱火", merc_iter)?.Id ?? -1,
							SkillName = "地狱火",
						});
					}
					else if (merc_iter.Name == "拉格纳罗斯")
					{
						List<Target> focusTargets = new List<Target>();
						focusTargets.Add(StrategyUtils.FindMaxHealthTarget(targets_opposite_valid.FindAll((Target t) => t.Role == TAG_ROLE.FIGHTER)));
						focusTargets.Add(StrategyUtils.FindMaxHealthTarget(targets_opposite_valid.FindAll((Target t) => t.Role != TAG_ROLE.NEUTRAL && t.Role != TAG_ROLE.INVALID)));
						focusTargets.Add(StrategyUtils.FindMaxHealthTarget(targets_opposite_valid));
						Target common_target = StrategyUtils.GetTarget(focusTargets);

						if (null != StrategyUtils.FindMercenaryForName("赤精", targets_friendly_all) &&
							null != StrategyUtils.FindMercenaryForName("巴琳达·斯通赫尔斯", targets_friendly_all) &&
							null != StrategyUtils.FindMercenaryForName("安东尼达斯", targets_friendly_all))
						{
							list.Add(new BattleTarget()
							{
								TargetId = common_target?.Id ?? -1,
								TargetName = common_target?.Name ?? "",
								SkillId = StrategyUtils.FindSkillForName("熔岩冲击", merc_iter)?.Id ?? -1,
								SkillName = "熔岩冲击",
							});
						}
						else
						{
							list.Add(new BattleTarget()
							{
								SkillId = StrategyUtils.FindSkillForName("死吧，虫子", merc_iter)?.Id ?? -1,
								SkillName = "死吧，虫子",
							});
						}
					}
					else if (merc_iter.Name.IndexOf("水元素") == 0)
					{
						Target common_target = StrategyUtils.FindSlowestTarget(targets_opposite_valid);
						list.Add(new BattleTarget()
						{
							TargetId = common_target?.Id ?? -1,
							TargetName = common_target?.Name ?? "",
							SkillId = StrategyUtils.FindSkillForName("攻击", merc_iter)?.Id ?? -1,
							SkillName = "攻击",
						});
					}
					else if (merc_iter.Name == "冰雪之王洛克霍拉")
					{
						list.Add(new BattleTarget()
						{
							SkillId = StrategyUtils.FindSkillForName("冰雹", merc_iter)?.Id ?? -1,
							SkillName = "冰雹",
						});
					}
					else if (merc_iter.Name == "吉安娜·普罗德摩尔")
					{
						List<Target> focusTargets = new List<Target>();
						focusTargets.Add(StrategyUtils.FindMaxHealthTarget(targets_opposite_valid.FindAll((Target t) => t.Role == TAG_ROLE.TANK)));
						focusTargets.Add(StrategyUtils.FindMaxHealthTarget(targets_opposite_valid.FindAll((Target t) => t.Role != TAG_ROLE.NEUTRAL && t.Role != TAG_ROLE.INVALID)));
						focusTargets.Add(StrategyUtils.FindMaxHealthTarget(targets_opposite_valid));
						Target common_target = StrategyUtils.GetTarget(focusTargets);

						list.Add(new BattleTarget()
						{
							TargetId = common_target?.Id ?? -1,
							TargetName = common_target?.Name ?? "",
							SkillId = StrategyUtils.FindSkillForName("浮冰术", merc_iter)?.Id ?? -1,
							SkillName = "浮冰术",
						});
					}
					else if (merc_iter.Name == "瓦尔登·晨拥")
					{
						list.Add(new BattleTarget()
						{
							SkillId = StrategyUtils.FindSkillForName("冰风暴", merc_iter)?.Id ?? -1,
							SkillName = "冰风暴",
						});
					}
					else if (merc_iter.Name == "玛法里奥·怒风")
					{
						List<Target> focusTargets = new List<Target>();
						focusTargets.Add(StrategyUtils.FindMaxHealthTarget(targets_opposite_valid.FindAll((Target t) => t.Role == TAG_ROLE.FIGHTER)));
						focusTargets.Add(StrategyUtils.FindMaxHealthTarget(targets_opposite_valid.FindAll((Target t) => t.Role != TAG_ROLE.NEUTRAL && t.Role != TAG_ROLE.INVALID)));
						focusTargets.Add(StrategyUtils.FindMaxHealthTarget(targets_opposite_valid));
						Target common_target = StrategyUtils.GetTarget(focusTargets);
						list.Add(new BattleTarget()
						{
							TargetId = common_target?.Id ?? -1,
							TargetName = common_target?.Name ?? "",
							SkillId = StrategyUtils.FindSkillForName("塞纳里奥波动", merc_iter)?.Id ?? -1,
							SkillName = "塞纳里奥波动",
						});
					}
					else if (merc_iter.Name == "古夫·符文图腾")
					{
						List<Target> focusTargets = new List<Target>();
						focusTargets.Add(StrategyUtils.FindMaxHealthTarget(targets_opposite_valid.FindAll((Target t) => t.Role == TAG_ROLE.TANK)));
						focusTargets.Add(StrategyUtils.FindMaxHealthTarget(targets_opposite_valid.FindAll((Target t) => t.Role != TAG_ROLE.NEUTRAL && t.Role != TAG_ROLE.INVALID)));
						focusTargets.Add(StrategyUtils.FindMaxHealthTarget(targets_opposite_valid));
						Target common_target = StrategyUtils.GetTarget(focusTargets);

						list.Add(new BattleTarget()
						{
							TargetId = common_target?.Id ?? -1,
							TargetName = common_target?.Name ?? "",
							SkillId = StrategyUtils.FindSkillForName("活体荆棘", merc_iter)?.Id ?? -1,
							SkillName = "活体荆棘",
						});
					}
					else if (merc_iter.Name == "布鲁坎")
					{
						List<Target> focusTargets = new List<Target>();
						focusTargets.Add(StrategyUtils.FindMaxHealthTarget(targets_opposite_valid.FindAll((Target t) => t.Role == TAG_ROLE.TANK)));
						focusTargets.Add(StrategyUtils.FindMaxHealthTarget(targets_opposite_valid.FindAll((Target t) => t.Role != TAG_ROLE.NEUTRAL && t.Role != TAG_ROLE.INVALID)));
						focusTargets.Add(StrategyUtils.FindMaxHealthTarget(targets_opposite_valid));
						Target common_target = StrategyUtils.GetTarget(focusTargets);

						list.Add(new BattleTarget()
						{
							TargetId = common_target?.Id ?? -1,
							TargetName = common_target?.Name ?? "",
							SkillId = StrategyUtils.FindSkillForName("闪电箭", merc_iter)?.Id ?? -1,
							SkillName = "闪电箭",
						});
					}
					else if (merc_iter.Name == "魔像师卡扎库斯")
					{
						list.Add(new BattleTarget()
						{
							SkillId = StrategyUtils.FindSkillForName("构筑魔像", merc_iter)?.Id ?? -1,
							SubSkillIndex = 0,
							SkillName = "构筑魔像-0",
						});
					}
					else if (merc_iter.Name == "瓦莉拉·萨古纳尔")
					{
						List<Target> focusTargets = new List<Target>();
						focusTargets.Add(StrategyUtils.FindMaxHealthTarget(targets_opposite_valid.FindAll((Target t) => t.Role == TAG_ROLE.CASTER)));
						focusTargets.Add(StrategyUtils.FindMaxHealthTarget(targets_opposite_valid.FindAll((Target t) => t.Role != TAG_ROLE.NEUTRAL && t.Role != TAG_ROLE.INVALID)));
						focusTargets.Add(StrategyUtils.FindMaxHealthTarget(targets_opposite_valid));
						Target common_target = StrategyUtils.GetTarget(focusTargets);

						list.Add(new BattleTarget()
						{
							SkillId = StrategyUtils.FindSkillForName("刀扇", merc_iter)?.Id ?? -1,
							SkillName = "刀扇",
						});
						list.Add(new BattleTarget()
						{
							SkillId = StrategyUtils.FindSkillForName("影袭", merc_iter)?.Id ?? -1,
							SkillName = "影袭",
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


		public string Name()
		{
			return FireStrategy.StrategyName;
		}

		
		public static string StrategyName = "PVE策略";
	}
}
