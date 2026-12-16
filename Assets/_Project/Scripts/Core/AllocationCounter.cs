using System;
using UnityEngine.Profiling;

namespace LastArk.Core
{
    /// <summary>
    /// 코드 한 구간에서 메모리(GC) 할당이 몇 번 일어났는지 센다. Profiler 창 없이 할당을 확인하는 도구.
    /// Unity 테스트 도구의 "Is.Not.AllocatingGCMemory"와 같은 방식(Recorder "GC.Alloc")을 쓴다.
    /// 에디터와 개발 빌드에서만 동작한다 (IsAvailable). 정식 빌드에서는 아무 일도 하지 않는다.
    /// </summary>
    public sealed class AllocationCounter
    {
        private readonly Recorder recorder;

        public AllocationCounter()
        {
            recorder = Recorder.Get("GC.Alloc");
            if (recorder.isValid)
            {
                recorder.enabled = false;
                recorder.FilterToCurrentThread();
            }
        }

        public bool IsAvailable => recorder.isValid;

        /// <summary>세기 시작.</summary>
        public void Begin()
        {
            if (!recorder.isValid)
            {
                return;
            }

            recorder.enabled = false;
            recorder.enabled = true;
        }

        /// <summary>세기 끝. Begin 이후 일어난 할당 횟수.</summary>
        public int End()
        {
            if (!recorder.isValid)
            {
                return 0;
            }

            recorder.enabled = false;
            recorder.CollectFromAllThreads();
            return recorder.sampleBlockCount;
        }

        /// <summary>action을 실행하는 동안의 할당 횟수.</summary>
        public int Count(Action action)
        {
            Begin();
            action();
            return End();
        }
    }
}
