using System;
using System.Collections.Generic;
using System.Linq;

namespace HsMercenaryStrategy
{
	
	public class PvpShadowTeam : IStrategy
	{

		public (int hand_index, int play_index) GetEnterOrder(List<Target> hand_mercenaries, List<Target> play_mercenaries, Dictionary<HsMercenaryStrategy.TAG_ROLE, int> dictOppositeRoleCount,
			List<Target> targets_opposite, List<Target> targets_opposite_graveyrad)
		{
			//古神队变阵
			//蛇龙周
			// 3绿
			if ((dictOppositeRoleCount[TAG_ROLE.TANK] == 1 && dictOppositeRoleCount[TAG_ROLE.FIGHTER] == 1 && dictOppositeRoleCount[TAG_ROLE.CASTER] == 4) ||
// 				(dictOppositeRoleCount[TAG_ROLE.TANK] == 2 && dictOppositeRoleCount[TAG_ROLE.FIGHTER] == 1 && dictOppositeRoleCount[TAG_ROLE.CASTER] == 3) ||
				dictOppositeRoleCount[TAG_ROLE.FIGHTER] >= 3)
			{
				int 亚煞极 = StrategyUtils.FindMercenaryIndexForName("亚煞极", hand_mercenaries);
				if (亚煞极 != -1)
					return (亚煞极, play_mercenaries.Count);
				int 魔像师卡扎库斯 = StrategyUtils.FindMercenaryIndexForName("魔像师卡扎库斯", hand_mercenaries);
				if (魔像师卡扎库斯 != -1)
					return (魔像师卡扎库斯, play_mercenaries.Count);
				int 沃金 = StrategyUtils.FindMercenaryIndexForName("沃金", hand_mercenaries);
				if (沃金 != -1)
					return (沃金, play_mercenaries.Count);
			}

			// 王冰冰 先上女王
			if (StrategyUtils.Relevance_SnowKing(targets_opposite.Concat(targets_opposite_graveyrad).ToList<Target>()) >= 3)
			{
				int 希尔瓦娜斯 = StrategyUtils.FindMercenaryIndexForName("希尔瓦娜斯·风行者", hand_mercenaries);
				if (希尔瓦娜斯 != -1)
					return (希尔瓦娜斯, play_mercenaries.Count);
			}

			// 有
			if (null != StrategyUtils.FindMercenaryForName("克苏恩", targets_opposite))
			{
				int 巫妖王 = StrategyUtils.FindMercenaryIndexForName("巫妖王", hand_mercenaries);
				if (巫妖王 != -1)
					return (巫妖王, play_mercenaries.Count);
			}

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
						// 古神队
						// 第二回合亵渎恩佐斯
						// 其余通解
						if (StrategyUtils.Relevance_ElderGods(targets_opposite_all.Concat(targets_opposite_graveyrad).ToList<Target>()) >= 3)
						{
							if (turn == 2)
							{
								Target spec_target = StrategyUtils.FindSpecNameTarget("恩佐斯", targets_opposite_valid);
								list.Add(new BattleTarget()
								{
									TargetId = spec_target?.Id ?? -1,
									TargetName = spec_target?.Name ?? "",
									SkillId = StrategyUtils.FindSkillForName("亵渎攻击", merc_iter)?.Id ?? -1,
									SkillName = "亵渎攻击",
								});
								continue;
							}
						}
						//通解
						if (null != StrategyUtils.FindMercenaryForName("魔像师卡扎库斯", targets_friendly_all) ||
							targets_friendly_all.Count >= 3)
						{
							List<Target> focusTargets = new List<Target>();
							string[] preKills = new string[]
							{
								"克苏恩",
								"瓦莉拉·萨古纳尔",
								"安娜科德拉",
								"希尔瓦娜斯·风行者",
								"艾德温，迪菲亚首脑","伊莉斯·逐星","尤朵拉",
								"巴琳达·斯通赫尔斯",
								"鞭笞者特里高雷",
								"沃金","亚煞极","艾萨拉女王","魔像师卡扎库斯","恩佐斯",
								"玉珑","周卓",
								"冰雪之王洛克霍拉",

							};
							for (int i = 0; i < preKills.Length; i++)
							{
								focusTargets.Add(StrategyUtils.FindSpecNameTarget(preKills[i], targets_opposite_all));
							}
							focusTargets.Add(StrategyUtils.FindMinHealthTarget(targets_opposite_valid, TAG_ROLE.FIGHTER));
							Target common_target = StrategyUtils.GetTarget(focusTargets);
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
						// 纳迦探险
						// 坟场内魔像>5个 一直挠
						// 整局都特殊
						if (StrategyUtils.Relevance_NagaAdvanture(targets_opposite_all.Concat(targets_opposite_graveyrad).ToList<Target>()) >= 3)
						{
							if (turn < 3)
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
							continue;
						}
						// 王冰冰，
						// 第一回合不动
						// 其余通解
						else if (StrategyUtils.Relevance_SnowKing(targets_opposite_all.Concat(targets_opposite_graveyrad).ToList<Target>()) >= 3)
						{
							if (turn == 1)
							{
								list.Add(new BattleTarget()
								{
									MercName = merc_iter.Name,
									NeedActive = false,
								});
								continue;
							}
						}
						// 暗影队
						// 坟场内魔像>5个 一直挠
						// 整局都特殊
						else if (StrategyUtils.Relevance_Shadow(targets_opposite_all.Concat(targets_opposite_graveyrad).ToList<Target>()) >= 3)
						{
							if (turn < 3)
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
							continue;
						}

						// 通解
						if (null != StrategyUtils.FindMercenaryForName("亚煞极", targets_friendly_all))
						{
							if (targets_friendly_all.Count >= 6)
							{
								list.Add(new BattleTarget()
								{
									SkillId = StrategyUtils.FindSkillForName("暗影之爪", merc_iter)?.Id ?? -1,
									SkillName = "暗影之爪",
								});
							}
							else if (targets_friendly_all.Count >= 5)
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
									SkillId = StrategyUtils.FindSkillForName("构筑魔像", merc_iter)?.Id ?? -1,
									SubSkillIndex = 1,
									SkillName = "构筑魔像-1",
								});
							}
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
							if (targets_friendly_all.Count >= 6)
							{
								list.Add(new BattleTarget()
								{
									SkillId = StrategyUtils.FindSkillForName("暗影之爪", merc_iter)?.Id ?? -1,
									SkillName = "暗影之爪",
								});
							}
							else if (targets_friendly_all.Count >= 5)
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
									SkillId = StrategyUtils.FindSkillForName("构筑魔像", merc_iter)?.Id ?? -1,
									SubSkillIndex = 2,
									SkillName = "构筑魔像-2",
								});
							}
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
						//蛇龙周
						//第一回合打对安娜
						//其余通解
						if (StrategyUtils.Relevance_Snake(targets_opposite_all.Concat(targets_opposite_graveyrad).ToList<Target>()) >= 3)
						{
							if (turn == 1)
							{
								Target spec_target = StrategyUtils.FindSpecNameTarget("安娜科德拉", targets_opposite_valid);
								list.Add(new BattleTarget()
								{
									TargetId = spec_target?.Id ?? -1,
									TargetName = spec_target?.Name ?? "",
									SkillId = StrategyUtils.FindSkillForName("暗影震击", merc_iter)?.Id ?? -1,
									SkillName = "暗影震击",
								});
								continue;
							}
						}
						// 王冰冰，
						// 第一回合不动
						// 其余通解
						else if (StrategyUtils.Relevance_SnowKing(targets_opposite_all.Concat(targets_opposite_graveyrad).ToList<Target>()) >= 3)
						{
							if (turn == 1)
							{
								list.Add(new BattleTarget()
								{
									MercName = merc_iter.Name,
									NeedActive = false,
								});
								continue;
							}
						}
						// 暗影队
						// 第二回合减速卡扎 确保第三回合先挠
						// 第三回合对面 配合卡扎挠人
						// 其余通解
						else if (StrategyUtils.Relevance_Shadow(targets_opposite_all.Concat(targets_opposite_graveyrad).ToList<Target>()) >= 3)
						{
							if (turn == 2)
							{
								Target spec_target = StrategyUtils.FindSpecNameTarget("魔像师卡扎库斯", targets_opposite_valid);
								list.Add(new BattleTarget()
								{
									TargetId = spec_target?.Id ?? -1,
									TargetName = spec_target?.Name ?? "",
									SkillId = StrategyUtils.FindSkillForName("暗影震击", merc_iter)?.Id ?? -1,
									SkillName = "暗影震击",
								});
								continue;
							}
							else if (turn == 3)
							{
								list.Add(new BattleTarget()
								{
									SkillId = StrategyUtils.FindSkillForName("虚弱诅咒", merc_iter)?.Id ?? -1,
									SkillName = "虚弱诅咒",
								});
								continue;
							}
						}


						//通解
						List<Target> focusTargets = new List<Target>();
						string[] preKills = new string[]
						{   "黄金猿5","鞭笞者特里高雷", "艾德温，迪菲亚首脑",
							"伊莉斯·逐星","冰雪之王洛克霍拉","希尔瓦娜斯·风行者","沃金",
							"玉珑", "周卓", "亚煞极","恩佐斯"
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
						string[] preKills = new string[]
						{   "黄金猿5", "沃金", "巴琳达·斯通赫尔斯","变装大师", "鞭笞者特里高雷", "伊莉斯·逐星", "嘉顿男爵",
							"吉安娜·普罗德摩尔", "瓦尔登·晨拥", "珑心", "米尔豪斯·法力风暴", "克苏恩",
							"希尔瓦娜斯·风行者", "滑矛领主","游学者周卓","尤格-萨隆", "恩佐斯","希奈丝特拉"
						};
						for (int i = 0; i < preKills.Length; i++)
						{
							focusTargets.Add(StrategyUtils.FindSpecNameTarget(preKills[i], targets_opposite_valid));
						}
						focusTargets.Add(StrategyUtils.FindMinHealthTarget(targets_opposite_valid.FindAll((Target t) => t.Role == TAG_ROLE.CASTER)));
						focusTargets.Add(StrategyUtils.FindMinHealthTarget(targets_opposite_valid.FindAll((Target t) => t.Role != TAG_ROLE.NEUTRAL && t.Role != TAG_ROLE.INVALID)));
						focusTargets.Add(StrategyUtils.FindMinHealthTarget(targets_opposite_valid));
						Target common_target = StrategyUtils.GetTarget(focusTargets);

						if (merc_iter.Attack < 45)
						{
							list.Add(new BattleTarget()
							{
								SkillId = StrategyUtils.FindSkillForName("重拾灵魂", merc_iter)?.Id ?? -1,
								SkillName = "重拾灵魂",
							});
						}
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
						// 王冰冰，
						// 第二回合特殊，
						// 其余通解
						if (StrategyUtils.Relevance_SnowKing(targets_opposite_all.Concat(targets_opposite_graveyrad).ToList<Target>()) >= 3)
						{
							if (turn == 2)
							{
								list.Add(new BattleTarget()
								{
									SkillId = StrategyUtils.FindSkillForName("傲人训诫", merc_iter)?.Id ?? -1,
									SkillName = "傲人训诫",
								});
								continue;
							}
						}
						// 蛇龙周
						// 杀玉珑
						// 其余通解
						else if (StrategyUtils.Relevance_Snake(targets_opposite_all.Concat(targets_opposite_graveyrad).ToList<Target>()) >= 3)
						{
							if (null != StrategyUtils.FindSpecNameTarget("玉珑", targets_opposite_valid))
							{
								Target spec_target = StrategyUtils.FindSpecNameTarget("玉珑", targets_opposite_valid);
								list.Add(new BattleTarget()
								{
									TargetId = spec_target?.Id ?? -1,
									TargetName = spec_target?.Name ?? "",
									SkillId = StrategyUtils.FindSkillForName("变换之潮", merc_iter)?.Id ?? -1,
									SkillName = "变换之潮",
								});
								continue;
							}
						}

						//通解
						List<Target> focusTargets = new List<Target>();
						string[] preKills = new string[]
						{   "黄金猿5","鞭笞者特里高雷","玉珑","冰雪之王洛克霍拉", "凯恩·血蹄" ,
							"伊莉斯·逐星","巫妖王","穆克拉"
						};
						for (int i = 0; i < preKills.Length; i++)
						{
							focusTargets.Add(StrategyUtils.FindSpecNameTarget(preKills[i], targets_opposite_valid));
						}
						focusTargets.Add(StrategyUtils.FindMinHealthTarget(targets_opposite_valid.FindAll((Target t) => t.Role == TAG_ROLE.TANK)));
						focusTargets.Add(StrategyUtils.FindMinHealthTarget(targets_opposite_valid.FindAll((Target t) => t.Role != TAG_ROLE.NEUTRAL && t.Role != TAG_ROLE.INVALID)));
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

						List<Target> focusTargets = new List<Target>();
						string[] preKills = new string[]
						{
								"黄金猿5", "泰兰德·语风", "迪亚波罗", "希奈丝特拉", "冰雪之王洛克霍拉"
						};
						for (int i = 0; i < preKills.Length; i++)
						{
							focusTargets.Add(StrategyUtils.FindSpecNameTarget(preKills[i], targets_opposite_valid));
						}
						focusTargets.Add(StrategyUtils.FindMinHealthTarget(targets_opposite_valid.FindAll((Target t) => t.Role == TAG_ROLE.FIGHTER)));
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
					else if (merc_iter.Name.IndexOf("大型魔像") == 0 ||
						merc_iter.Name.IndexOf("超级魔像") == 0 ||
						merc_iter.Name.IndexOf("小型魔像") == 0)
					{
						if (null != StrategyUtils.FindMercenaryForName("亚煞极", targets_friendly_all))
						{
							list.Add(new BattleTarget()
							{
								MercName = merc_iter.Name,
								NeedActive = false,
							});
						}
						else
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
