using System;

namespace HsMercenaryStrategy
{
	public enum TARGETTYPE
	{
		UNSPECIFIED = 0,
		FRIENDLY = 1
	}

	// Token: 0x02000007 RID: 7
	public class BattleTarget
	{

		// Token: 0x04000007 RID: 7
		public int TargetId = -1;

		// Token: 0x04000008 RID: 8
		public int SkillId = -1;

		public TARGETTYPE TargetType = TARGETTYPE.UNSPECIFIED;
	}
}
