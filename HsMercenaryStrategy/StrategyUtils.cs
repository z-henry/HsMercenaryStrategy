using System;
using System.Collections.Generic;
using System.Linq;

namespace HsMercenaryStrategy
{
	// Token: 0x02000005 RID: 5
	public static class StrategyUtils
	{
		// Token: 0x0600000B RID: 11 RVA: 0x00002A98 File Offset: 0x00000C98
		public static Mercenary FindMercenaryForName(string name, List<Mercenary> mercenaries)
		{
			return mercenaries.Find((Mercenary m) => m.Name.Contains(name) || name.Contains(m.Name));
		}

		// Token: 0x0600000C RID: 12 RVA: 0x00002ACC File Offset: 0x00000CCC
		public static Skill FindSkillForName(string name, Mercenary mercenary)
		{
			return mercenary.Skills.Find((Skill s) => s.Name.Contains(name) || name.Contains(s.Name));
		}

		// Token: 0x0600000D RID: 13 RVA: 0x00002B04 File Offset: 0x00000D04
		public static Target FindSlowestTarget(List<Target> targetEntities)
		{
			bool flag = targetEntities.Count == 0;
			Target result;
			if (flag)
			{
				result = null;
			}
			else
			{
				int speed = targetEntities.Max((Target i) => i.Speed);
				result = targetEntities.Find((Target i) => i.Speed == speed);
			}
			return result;
		}

		// Token: 0x0600000E RID: 14 RVA: 0x00002B6C File Offset: 0x00000D6C
		public static Target FindMaxHealthTarget(List<Target> targetEntities)
		{
			bool flag = targetEntities.Count == 0;
			Target result;
			if (flag)
			{
				result = null;
			}
			else
			{
				int health = targetEntities.Max((Target i) => i.Health);
				result = targetEntities.Find((Target i) => i.Health == health);
			}
			return result;
		}

		// Token: 0x0600000F RID: 15 RVA: 0x00002BD4 File Offset: 0x00000DD4
		public static Target FindMinHealthTarget(List<Target> targetEntities)
		{
			bool flag = targetEntities.Count == 0;
			Target result;
			if (flag)
			{
				result = null;
			}
			else
			{
				int health = Enumerable.Min<Target>(targetEntities, (Target i) => i.Health);
				result = targetEntities.Find((Target i) => i.Health == health);
			}
			return result;
		}

		public static Target FindMaxLossHealthTarget(List<Target> targetEntities)
		{
			Target result = null;
			if (targetEntities.Count > 0)
			{
				int losshealth = Enumerable.Max<Target>(targetEntities, (Target i) => i.DefHealth - i.Health);
				if (losshealth > 0)
					result = targetEntities.Find((Target i) => i.DefHealth - i.Health == losshealth);
			}
			return result;
		}

	}
}
