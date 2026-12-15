namespace LastArk.Data.Runtime
{
    /// <summary>능력치 종류 목록. 반복문에서 매번 새 배열을 만들지 않도록 한 번만 만들어 둔다.</summary>
    public static class StatTypes
    {
        public static readonly StatType[] All =
        {
            StatType.Str, StatType.Agi, StatType.Vit, StatType.Int, StatType.Sen, StatType.Wil, StatType.Luk
        };
    }
}
