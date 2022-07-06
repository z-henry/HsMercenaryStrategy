using System;
using System.Collections.Generic;

namespace HsMercenaryStrategy
{
	// Token: 0x02000004 RID: 4
	public interface IStrategy
	{
		// Token: 0x06000009 RID: 9
		List<BattleTarget> GetBattleTargets(List<Mercenary> mercenaries, List<Target> targets_opposite, List<Target> targets_friendly);

		// Token: 0x0600000A RID: 10
		string Name();
	}
}
