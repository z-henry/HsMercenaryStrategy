using System;
using System.Collections.Generic;

namespace HsMercenaryStrategy
{
	
	public class PvpArcaneDragon : IStrategy
	{

		public (int hand_index, int play_index) GetEnterOrder(List<Target> hand_mercenaries, List<Target> play_mercenaries, Dictionary<HsMercenaryStrategy.TAG_ROLE, int> dictOppositeRoleCount,
			List<Target> targets_opposite, List<Target> targets_opposite_graveyrad)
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
				var targets_opposite_valid = targets_opposite_all.FindAll((Target t) => t.Enable == true);
				var targets_friendly = targets_friendly_all.FindAll((Target t) => t.Enable == true);

				foreach (var merc_iter in targets_friendly_all)
				{
					if (merc_iter.Name == "奈法利安")
					{
						List<Target> focusTargets = new List<Target>();
						string[] preKills = new string[]
						{   "鞭笞者特里高雷",
							"梦魇毒蛇","安娜科德拉", "游学者周卓","玛法里奥·怒风","古夫·符文图腾",
							"沃金","魔像师卡扎库斯","艾萨拉女王","恩佐斯","希尔瓦娜斯·风行者",
							"伊莉斯·逐星",
							"冰雪之王洛克霍拉","巴琳达·斯通赫尔斯","泰兰德·语风", "希奈丝特拉",
							"珑心", "米尔豪斯·法力风暴",
						};
						for (int i = 0; i < preKills.Length; i++)
						{
							focusTargets.Add(StrategyUtils.FindSpecNameTarget(preKills[i], targets_opposite_valid));
						}
						focusTargets.Add(StrategyUtils.FindMinHealthTarget(targets_opposite_valid));
						Target common_target = StrategyUtils.GetTarget(focusTargets);

						list.Add(new BattleTarget()
						{
							TargetId = common_target?.Id ?? -1,
							TargetName = common_target?.Name ?? "",
							SkillId = StrategyUtils.FindSkillForName("龙人突袭", merc_iter)?.Id ?? -1,
							SkillName = "龙人突袭",
						});
					}
					else if (merc_iter.Name == "鞭笞者特里高雷")
					{
						list.Add(new BattleTarget()
						{
							SkillId = StrategyUtils.FindSkillForName("反冲", merc_iter)?.Id ?? -1,
							SkillName = "反冲",
						});
					}
					else if (merc_iter.Name == "雷诺·杰克逊")
					{
						var target_雷诺 = StrategyUtils.FindSpecNameTarget("雷诺·杰克逊", targets_friendly_all);
						if (target_雷诺.DefHealth - target_雷诺.Health >= 15)
						{
							list.Add(new BattleTarget()
							{
								SkillId = StrategyUtils.FindSkillForName("宝藏是我的", merc_iter)?.Id ?? -1,
								SkillName = "宝藏是我的",
							});
						}

						List<Target> focusTargets = new List<Target>();
						string[] preKills = new string[]
						{   "奈法利安","鞭笞者特里高雷",
							"梦魇毒蛇", "安娜科德拉",
							"沃金",
							"吉安娜·普罗德摩尔", "冰雪之王洛克霍拉",
							"米尔豪斯·法力风暴" , "安东尼达斯"
						};
						for (int i = 0; i < preKills.Length; i++)
						{
							focusTargets.Add(StrategyUtils.FindSpecNameTarget(preKills[i], targets_opposite_valid));
						}
						focusTargets.Add(StrategyUtils.FindMinHealthTarget(targets_opposite_valid.FindAll((Target t) => t.Role == TAG_ROLE.TANK)));
						focusTargets.Add(StrategyUtils.FindMinHealthTarget(targets_opposite_valid.FindAll((Target t) => t.Role != TAG_ROLE.NEUTRAL && t.Role != TAG_ROLE.INVALID)));
						focusTargets.Add(StrategyUtils.FindMinHealthTarget(targets_opposite_valid));
						Target common_target = StrategyUtils.GetTarget(focusTargets);
						list.Add(new BattleTarget()
						{
							TargetId = common_target?.Id ?? -1,
							TargetName = common_target?.Name ?? "",
							SkillId = StrategyUtils.FindSkillForName("傲人肌肉", merc_iter)?.Id ?? -1,
							SkillName = "傲人肌肉",
						});
					}
					else if (merc_iter.Name == "奥妮克希亚")
					{
						List<Target> focusTargets = new List<Target>();
						string[] preKills = new string[]
						{   "鞭笞者特里高雷",
							"梦魇毒蛇","安娜科德拉", "游学者周卓","玛法里奥·怒风",
							"沃金","魔像师卡扎库斯","艾萨拉女王","恩佐斯","希尔瓦娜斯·风行者",
							"伊莉斯·逐星",
							"冰雪之王洛克霍拉","巴琳达·斯通赫尔斯",
						};
						for (int i = 0; i < preKills.Length; i++)
						{
							focusTargets.Add(StrategyUtils.FindSpecNameTarget(preKills[i], targets_opposite_valid));
						}
						focusTargets.Add(StrategyUtils.FindMinHealthTarget(targets_opposite_valid.FindAll((Target t) => t.Role == TAG_ROLE.TANK)));
						focusTargets.Add(StrategyUtils.FindMinHealthTarget(targets_opposite_valid.FindAll((Target t) => t.Role != TAG_ROLE.NEUTRAL && t.Role != TAG_ROLE.INVALID)));
						focusTargets.Add(StrategyUtils.FindMinHealthTarget(targets_opposite_valid));
						Target common_target = StrategyUtils.GetTarget(focusTargets);

						list.Add(new BattleTarget()
						{
							SkillId = StrategyUtils.FindSkillForName("深呼吸", merc_iter)?.Id ?? -1,
							SkillName = "深呼吸",
						});
						list.Add(new BattleTarget()
						{
							SkillId = StrategyUtils.FindSkillForName("清理巢穴", merc_iter)?.Id ?? -1,
							SkillName = "清理巢穴",
						});
						list.Add(new BattleTarget()
						{
							TargetId = common_target?.Id ?? -1,
							TargetName = common_target?.Name ?? "",
							SkillId = StrategyUtils.FindSkillForName("傲慢的凡人", merc_iter)?.Id ?? -1,
							SkillName = "傲慢的凡人",
						});
					}
					else if (merc_iter.Name == "凯恩·血蹄")
					{
						List<Target> focusTargets = new List<Target>();

						//打绿色
						focusTargets.Add(StrategyUtils.FindMinHealthTarget(
							targets_opposite_valid.FindAll((Target t) => t.Role == TAG_ROLE.CASTER)));
						//打佣兵
						focusTargets.Add(StrategyUtils.FindMinHealthTarget(
							targets_opposite_valid.FindAll((Target t) => t.Role != TAG_ROLE.NEUTRAL && t.Role != TAG_ROLE.INVALID)));

						Target common_target = StrategyUtils.GetTarget(focusTargets);

						if (null != StrategyUtils.FindSpecNameTarget("奥妮克希亚", targets_friendly_all))
						{
							list.Add(new BattleTarget()
							{
								SkillId = StrategyUtils.FindSkillForName("坚韧光环", merc_iter)?.Id ?? -1,
								SkillName = "坚韧光环",
							});

							list.Add(new BattleTarget()
							{
								SkillId = StrategyUtils.FindSkillForName("大地践踏", merc_iter)?.Id ?? -1,
								SkillName = "大地践踏",
							});
						}
						else
						{
							list.Add(new BattleTarget()
							{
								SkillId = StrategyUtils.FindSkillForName("大地践踏", merc_iter)?.Id ?? -1,
								SkillName = "大地践踏",
							});
							if (targets_friendly_all.Count > 1)//如果有人需要加速
								list.Add(new BattleTarget()
								{
									SkillId = StrategyUtils.FindSkillForName("坚韧光环", merc_iter)?.Id ?? -1,
									SkillName = "坚韧光环",
								});
						}

						list.Add(new BattleTarget()
						{
							TargetId = common_target?.Id ?? -1,
							TargetName = common_target?.Name ?? "",
							SkillId = StrategyUtils.FindSkillForName("先祖勾拳", merc_iter)?.Id ?? -1,
							SkillName = "先祖勾拳",
						});

					}
					else if (merc_iter.Name == "泰兰德·语风")
					{
						list.Add(new BattleTarget()
						{
							SkillId = StrategyUtils.FindSkillForName("奥术齐射", merc_iter)?.Id ?? -1,
							SkillName = "奥术齐射",
						});
					}
					else if (merc_iter.Name == "米尔豪斯·法力风暴")
					{
						list.Add(new BattleTarget()
						{
							SkillId = StrategyUtils.FindSkillForName("魔爆术", merc_iter)?.Id ?? -1,
							SkillName = "魔爆术",
						});
					}
					else if (merc_iter.Name == "穆克拉")
					{
						List<Target> focusTargets = new List<Target>();
						string[] preKills = new string[]
						{   "鞭笞者特里高雷",
							"梦魇毒蛇","安娜科德拉", "游学者周卓","玛法里奥·怒风","古夫·符文图腾",
							"沃金","魔像师卡扎库斯","艾萨拉女王","恩佐斯","希尔瓦娜斯·风行者",
							"伊莉斯·逐星",
							"冰雪之王洛克霍拉","巴琳达·斯通赫尔斯","泰兰德·语风", "希奈丝特拉",
							"珑心", "米尔豪斯·法力风暴",
						};
						for (int i = 0; i < preKills.Length; i++)
						{
							focusTargets.Add(StrategyUtils.FindSpecNameTarget(preKills[i], targets_opposite_valid));
						}
						focusTargets.Add(StrategyUtils.FindMinHealthTarget(targets_opposite_valid));
						Target common_target = StrategyUtils.GetTarget(focusTargets);

						list.Add(new BattleTarget()
						{
							TargetId = common_target?.Id ?? -1,
							TargetName = common_target?.Name ?? "",
							SkillId = StrategyUtils.FindSkillForName("暴食香蕉", merc_iter)?.Id ?? -1,
							SkillName = "暴食香蕉",
						});
					}
					else if (merc_iter.Name == "珑心")
					{
						if (targets_opposite_all.Count > 2)
						{
							list.Add(new BattleTarget()
							{
								SkillId = StrategyUtils.FindSkillForName("星火祝福", merc_iter)?.Id ?? -1,
								SkillName = "星火祝福",
							});
						}

						List<Target> focusTargets = new List<Target>();
						string[] preKills = new string[]
						{
							"黄金猿5","鞭笞者特里高雷","玉珑","冰雪之王洛克霍拉", "凯恩·血蹄" ,
							"伊莉斯·逐星","巫妖王","穆克拉"
						};
						for (int i = 0; i < preKills.Length; i++)
						{
							focusTargets.Add(StrategyUtils.FindSpecNameTarget(preKills[i], targets_opposite_valid));
						}
						focusTargets.Add(StrategyUtils.FindMinHealthTarget(targets_opposite_valid, TAG_ROLE.TANK));
						Target common_target = StrategyUtils.GetTarget(focusTargets);
						list.Add(new BattleTarget()
						{
							TargetId = common_target?.Id ?? -1,
							TargetName = common_target?.Name ?? "",
							SkillId = StrategyUtils.FindSkillForName("天神之息", merc_iter)?.Id ?? -1,
							SkillName = "天神之息",
						});
					}
					else if (
						merc_iter.Name.IndexOf("龙人") == 0 ||
						merc_iter.Name.IndexOf("奥妮克希亚雏龙") == 0 ||
						merc_iter.Name.IndexOf("穆克拉的大表哥") == 0
						)
					{
						List<Target> focusTargets = new List<Target>();
						string[] preKills = new string[]
						{   "鞭笞者特里高雷",
							"梦魇毒蛇","安娜科德拉", "游学者周卓","玛法里奥·怒风",
							"沃金","魔像师卡扎库斯","艾萨拉女王","恩佐斯","希尔瓦娜斯·风行者",
							"伊莉斯·逐星",
							"冰雪之王洛克霍拉","巴琳达·斯通赫尔斯","泰兰德·语风", "希奈丝特拉",
							"珑心", "米尔豪斯·法力风暴",
						};
						for (int i = 0; i < preKills.Length; i++)
						{
							focusTargets.Add(StrategyUtils.FindSpecNameTarget(preKills[i], targets_opposite_valid));
						}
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
						merc_iter.Name.IndexOf("闪光翻车鱼") == 0 ||
						merc_iter.Name.IndexOf("黄金猿") == 0)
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
			return PvpArcaneDragon.StrategyName;
		}

		
		public static string StrategyName = "奥术龙";
	}
}
