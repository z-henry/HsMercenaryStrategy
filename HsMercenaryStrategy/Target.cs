using System;

namespace HsMercenaryStrategy
{
	public enum TAG_ROLE
	{
		INVALID,
		CASTER,
		FIGHTER,
		TANK,
		NEUTRAL
	}
	// Token: 0x02000006 RID: 6
	public class Target
	{
		// Token: 0x04000003 RID: 3
		public int Id = -1;

		// Token: 0x04000004 RID: 4
		public string Name;

		// Token: 0x04000005 RID: 5
		public int Health;

		// Token: 0x04000006 RID: 6
		public int Speed;

		public int DefHealth;
		public TAG_ROLE Role;
	}
}
