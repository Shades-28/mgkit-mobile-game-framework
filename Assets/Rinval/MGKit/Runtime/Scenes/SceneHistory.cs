using System.Collections.Generic;

namespace Rinval.MSKit
{
    public static class SceneHistory
    {
        private static readonly Stack<string> _stack = new Stack<string>();

        public static void Push(string s) => _stack.Push(s);

        public static bool TryPop(out string s)
        {
            s = null;
            if (_stack.Count <= 1) return false;
            _stack.Pop();
            s = _stack.Peek();
            return true;
        }

        public static int Count => _stack.Count;

        public static void Clear() => _stack.Clear();
    }
}
