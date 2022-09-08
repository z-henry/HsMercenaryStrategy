using System;
using System.Collections.Generic;

namespace HsMercenaryStrategy
{
	
	public class PvpArcaneDragon : IStrategy
	{

		public (int hand_index, int play_index) GetEnterOrder(List<Target> hand_mercenaries, List<Target> play_mercenaries)
		{
			int 鞭笞者特里高雷 = StrategyUtils.FindMercenaryIndexForName("鞭笞者特里高雷", play_mercenaries);
			if (鞭笞者特里高雷 == 0)
				return (0, 鞭笞者特里高雷);
			else if (鞭笞者特里高雷 > 0)
				return (0, 鞭笞者特里高雷 + 1);
			return (0, play_mercenaries.Count);
		}
		public List<BattleTarget> GetBattleTargets(int turn, List<Target> targets_opposite_all, List<Target> targets_friendly_all, List<Target> targets_opposite_graveyrad)
		{

			List<BattleTarget> list = new List<BattleTarget>();

			try
			{
				var targets_opposite = targets_opposite_all.FindAll((Target t) => t.Enable == true);
				var targets_friendly = targets_friendly_all.FindAll((Target t) => t.Enable == true);
				Target 奈法利安 = StrategyUtils.FindMercenaryForName("奈法利安", targets_friendly_all);
				Target 鞭笞者特里高雷 = StrategyUtils.FindMercenaryForName("鞭笞者特里高雷", targets_friendly_all);
				Target 雷诺 = StrategyUtils.FindMercenaryForName("雷诺·杰克逊", targets_friendly_all);
				Target 穆克拉 = StrategyUtils.FindMercenaryForName("穆克拉", targets_friendly_all);
				Target 米尔豪斯 = StrategyUtils.FindMercenaryForName("米尔豪斯·法力风暴", targets_friendly_all);
				Target 凯恩 = StrategyUtils.FindMercenaryForName("凯恩·血蹄", targets_friendly_all);
				Target 珑心 = StrategyUtils.FindMercenaryForName("珑心", targets_friendly_all);
				Target 泰兰德 = StrategyUtils.FindMercenaryForName("泰兰德·语风", targets_friendly_all);
				Target 龙人5 = StrategyUtils.FindMercenaryForName("龙人5", targets_friendly_all);
				Target 盔中寄居蟹 = StrategyUtils.FindMercenaryForNameInclude("盔中寄居蟹", targets_friendly_all);
				Target 剑鱼 = StrategyUtils.FindMercenaryForNameInclude("剑鱼", targets_friendly_all);
				Target 闪光翻车鱼 = StrategyUtils.FindMercenaryForNameInclude("闪光翻车鱼", targets_friendly_all);


				if (鞭笞者特里高雷 != null)
				{
					list.Add(new BattleTarget()
					{
						SkillId = StrategyUtils.FindSkillForName("反冲", 鞭笞者特里高雷)?.Id ?? -1,
						SkillName = "反冲",
					});
				}
				if (龙人5 != null)
				{
					List<Target> focusTargets = new List<Target>();
					focusTargets.Add(StrategyUtils.FindMinHealthTarget(targets_opposite));
					Target common_target = StrategyUtils.GetTarget(focusTargets);

					list.Add(new BattleTarget()
					{
						TargetId = common_target?.Id ?? -1,
						TargetName = common_target?.Name ?? "",
						SkillId = StrategyUtils.FindSkillForName("攻击", 龙人5)?.Id ?? -1,
						SkillName = "攻击",
					});
				}
				if (奈法利安 != null)
				{
					List<Target> focusTargets = new List<Target>();
					focusTargets.Add(StrategyUtils.FindSpecNameTarget("鞭笞者特里高雷", targets_opposite));
					focusTargets.Add(StrategyUtils.FindSpecNameTarget("吉安娜·普罗德摩尔", targets_opposite));
					focusTargets.Add(StrategyUtils.FindSpecNameTarget("冰雪之王洛克霍拉", targets_opposite));
					focusTargets.Add(StrategyUtils.FindSpecNameTarget("珑心", targets_opposite));
					focusTargets.Add(StrategyUtils.FindSpecNameTarget("米尔豪斯·法力风暴", targets_opposite));
					focusTargets.Add(StrategyUtils.FindSpecNameTarget("希尔瓦娜斯·风行者", targets_opposite));
					focusTargets.Add(StrategyUtils.FindSpecNameTarget("沃金", targets_opposite));
					focusTargets.Add(StrategyUtils.FindSpecNameTarget("周卓", targets_opposite));
					focusTargets.Add(StrategyUtils.FindSpecNameTarget("恩佐斯", targets_opposite));
					focusTargets.Add(StrategyUtils.FindSpecNameTarget("魔像师卡扎库斯", targets_opposite));
					focusTargets.Add(StrategyUtils.FindMinHealthTarget(targets_opposite.FindAll((Target t) => t.Role != TAG_ROLE.NEUTRAL)));
					focusTargets.Add(StrategyUtils.FindMinHealthTarget(targets_opposite));
					Target common_target = StrategyUtils.GetTarget(focusTargets);

					list.Add(new BattleTarget()
					{
						TargetId = common_target?.Id ?? -1,
						TargetName = common_target?.Name ?? "",
						SkillId = StrategyUtils.FindSkillForName("龙人突袭", 奈法利安)?.Id ?? -1,
						SkillName = "龙人突袭",
					});
				}
				if (穆克拉 != null)
				{
					List<Target> focusTargets = new List<Target>();
					focusTargets.Add(StrategyUtils.FindMinHealthTarget(targets_opposite.FindAll((Target t) => t.Role != TAG_ROLE.NEUTRAL)));
					focusTargets.Add(StrategyUtils.FindMinHealthTarget(targets_opposite));
					Target common_target = StrategyUtils.GetTarget(focusTargets);

					list.Add(new BattleTarget()
					{
						TargetId = common_target?.Id ?? -1,
						TargetName = common_target?.Name ?? "",
						SkillId = StrategyUtils.FindSkillForName("暴食香蕉", 穆克拉)?.Id ?? -1,
						SkillName = "暴食香蕉",
					});
				}
				if (凯恩 != null)
				{
					List<Target> focusTargets = new List<Target>();
					focusTargets.Add(StrategyUtils.FindSpecNameTarget("泰兰德·语风", targets_opposite));
					focusTargets.Add(StrategyUtils.FindSpecNameTarget("希奈丝特拉", targets_opposite));
					focusTargets.Add(StrategyUtils.FindSpecNameTarget("迪亚波罗", targets_opposite));
					focusTargets.Add(StrategyUtils.FindMinHealthTarget(targets_opposite.FindAll((Target t) => t.Role != TAG_ROLE.NEUTRAL)));
					focusTargets.Add(StrategyUtils.FindMinHealthTarget(targets_opposite));
					Target common_target = StrategyUtils.GetTarget(focusTargets);

					if (珑心 != null || 奈法利安 != null)
					{
						list.Add(new BattleTarget()
						{
							SkillId = StrategyUtils.FindSkillForName("大地践踏", 凯恩)?.Id ?? -1,
							SkillName = "大地践踏",
						});
						list.Add(new BattleTarget()
						{
							SkillId = StrategyUtils.FindSkillForName("坚韧光环", 凯恩)?.Id ?? -1,
							SkillName = "坚韧光环",
						});
					}
					else if (珑心 == null)
					{
						list.Add(new BattleTarget()
						{
							SkillId = StrategyUtils.FindSkillForName("大地践踏", 凯恩)?.Id ?? -1,
							SkillName = "大地践踏",
						});
						list.Add(new BattleTarget()
						{
							TargetId = common_target?.Id ?? -1,
							TargetName = common_target?.Name ?? "",
							SkillId = StrategyUtils.FindSkillForName("先祖勾拳", 凯恩)?.Id ?? -1,
							SkillName = "先祖勾拳",
						});
					}
				}
				if (泰兰德 != null)
				{
					list.Add(new BattleTarget()
					{
						SkillId = StrategyUtils.FindSkillForName("奥术齐射", 泰兰德)?.Id ?? -1,
						SkillName = "奥术齐射",
					});
				}
				if (米尔豪斯 != null)
				{
					List<Target> focusTargets = new List<Target>();
					focusTargets.Add(StrategyUtils.FindMinHealthTarget(targets_opposite.FindAll((Target t) => t.Role != TAG_ROLE.NEUTRAL)));
					focusTargets.Add(StrategyUtils.FindMinHealthTarget(targets_opposite));
					Target common_target = StrategyUtils.GetTarget(focusTargets);

					list.Add(new BattleTarget()
					{
						TargetId = common_target?.Id ?? -1,
						TargetName = common_target?.Name ?? "",
						SkillId = StrategyUtils.FindSkillForName("奥术箭", 米尔豪斯)?.Id ?? -1,
						SkillName = "奥术箭",
					});
				}
				if (珑心 != null)
				{
					List<Target> focusTargets = new List<Target>();
					focusTargets.Add(StrategyUtils.FindMinHealthTarget(targets_opposite, TAG_ROLE.TANK));
					Target common_target = StrategyUtils.GetTarget(focusTargets);

					if (targets_opposite_all.Count > 2)
					{
						list.Add(new BattleTarget()
						{
							SkillId = StrategyUtils.FindSkillForName("星火祝福", 珑心)?.Id ?? -1,
							SkillName = "星火祝福",
						});
					}
					list.Add(new BattleTarget()
					{
						TargetId = common_target?.Id ?? -1,
						TargetName = common_target?.Name ?? "",
						SkillId = StrategyUtils.FindSkillForName("天神之息", 珑心)?.Id ?? -1,
						SkillName = "天神之息",
					});
				}
				if (雷诺 != null)
				{
					List<Target> focusTargets = new List<Target>();
					focusTargets.Add(StrategyUtils.FindSpecNameTarget("奈法利安", targets_opposite));
					focusTargets.Add(StrategyUtils.FindSpecNameTarget("鞭笞者特里高雷", targets_opposite));
					focusTargets.Add(StrategyUtils.FindSpecNameTarget("吉安娜·普罗德摩尔", targets_opposite));
					focusTargets.Add(StrategyUtils.FindSpecNameTarget("冰雪之王洛克霍拉", targets_opposite));
					focusTargets.Add(StrategyUtils.FindSpecNameTarget("米尔豪斯·法力风暴", targets_opposite));
					focusTargets.Add(StrategyUtils.FindSpecNameTarget("玉珑", targets_opposite));
					focusTargets.Add(StrategyUtils.FindSpecNameTarget("沃金", targets_opposite));
					focusTargets.Add(StrategyUtils.FindMinHealthTarget(targets_opposite.FindAll((Target t) => t.Role != TAG_ROLE.NEUTRAL)));
					focusTargets.Add(StrategyUtils.FindMinHealthTarget(targets_opposite));
					Target common_target = StrategyUtils.GetTarget(focusTargets);
					var target_雷诺 = StrategyUtils.FindSpecNameTarget("雷诺·杰克逊", targets_friendly_all);
					if (target_雷诺.DefHealth - target_雷诺.Health >= 15)
					{
						list.Add(new BattleTarget()
						{
							SkillId = StrategyUtils.FindSkillForName("宝藏是我的", 雷诺)?.Id ?? -1,
							SkillName = "宝藏是我的",
						});
					}
					list.Add(new BattleTarget()
					{
						TargetId = common_target?.Id ?? -1,
						TargetName = common_target?.Name ?? "",
						SkillId = StrategyUtils.FindSkillForName("傲人肌肉", 雷诺)?.Id ?? -1,
						SkillName = "傲人肌肉",
					});

				}

				if (盔中寄居蟹 != null)
				{
					list.Add(new BattleTarget()
					{
						MercName = 盔中寄居蟹.Name,
						NeedActive = false,
					});
				}
				if (剑鱼 != null)
				{
					list.Add(new BattleTarget()
					{
						MercName = 剑鱼.Name,
						NeedActive = false,
					});
				}
				if (闪光翻车鱼 != null)
				{
					list.Add(new BattleTarget()
					{
						MercName = 闪光翻车鱼.Name,
						NeedActive = false,
					});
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
			return PvpArcaneDragon.StrategyName;
		}

		
		public static string StrategyName = "奥术龙";
	}
}
