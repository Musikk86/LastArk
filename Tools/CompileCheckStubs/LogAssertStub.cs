// compile-check.ps1 전용 대체 코드. Unity 프로젝트(Assets)에는 포함되지 않는다.
// 실제 LogAssert는 Unity Test Framework 패키지에 있다.
namespace UnityEngine.TestTools
{
    public static class LogAssert
    {
        public static bool ignoreFailingMessages;
        public static void Expect(UnityEngine.LogType type, System.Text.RegularExpressions.Regex message) { }
        public static void Expect(UnityEngine.LogType type, string message) { }
    }
}
