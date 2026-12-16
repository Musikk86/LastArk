namespace LastArk.Systems.Heroes
{
    public enum JobChangeStatus
    {
        Ok,
        InvalidJob,          // 없는 직업이거나 적성으로 전직할 수 없는 직업
        AlreadyHasJob,       // 이미 직업이 있음 (상위 전직은 이후 단계)
        NotEnoughAptitude,   // 적성 점수 부족
        HeroUnavailable      // 사망했거나 부상 중
    }
}
