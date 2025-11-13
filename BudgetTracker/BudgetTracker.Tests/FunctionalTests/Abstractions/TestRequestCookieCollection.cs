using Microsoft.AspNetCore.Http;
using System.Collections;
using System.Diagnostics.CodeAnalysis;

namespace BudgetTracker.Tests.FunctionalTests.Abstractions
{
    public class TestRequestCookieCollection : IRequestCookieCollection
    {
        private readonly IDictionary<string, string> _inner;
        public TestRequestCookieCollection(IDictionary<string, string> dict)
        {
            _inner = new Dictionary<string, string>(dict, StringComparer.OrdinalIgnoreCase);
        }
        public string? this[string key] => _inner.TryGetValue(key, out var v) ? v : null;
        public int Count => _inner.Count;

        public ICollection<string> Keys => _inner.Keys;

        public bool ContainsKey(string key)
        {
            return _inner.ContainsKey(key);
        }

        public IEnumerator<KeyValuePair<string, string>> GetEnumerator()
        {
            return _inner.GetEnumerator();
        }

        public bool TryGetValue(string key, [NotNullWhen(true)] out string? value)
        {
            return _inner.TryGetValue(key, out value);
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
