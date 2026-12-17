#pragma warning disable IDE0005 // Global usings differ per test project.
#pragma warning disable IDE2001 // One-line lambdas keep the scenario catalog scannable.
using System.Globalization;
using System.Net;
using System.Numerics;
using System.Text.RegularExpressions;
using Softly.Logging;

namespace Softly.TestCatalog;

/// <summary>One data-driven assertion scenario shared by every test framework project.</summary>
public sealed record AssertionCase(string Name, bool ExpectPass, Action<BaseLog> Act);

[Flags]
public enum Access
{
    None = 0,
    Read = 1,
    Write = 2,
    Execute = 4,
    All = Read | Write | Execute,
}

public enum Color
{
    Red,
    Green,
    Blue,
}

public sealed record Person(string Name, int Age, Person? Friend = null, List<string>? Tags = null);

/// <summary>
/// Oracle-based scenario catalog. Expected outcomes come from plain BCL operations, never from Softly itself,
/// so each case independently checks one assertion against its documented semantics.
/// </summary>
public static class SharedCases
{
    private static readonly string?[] Texts =
    [
        null, string.Empty, " ", "a", "A", "abc", "ABC", "Abc", "a b", "abc ", " abc", "ab\nc", "tab\t", "héllo", "HÉLLO", "😀", "a😀", "0", "00", "abcabc",
    ];

    private static readonly Lazy<IReadOnlyList<AssertionCase>> AllCases = new(Build);

    public static IReadOnlyList<AssertionCase> All => AllCases.Value;

    public static IEnumerable<int> Indexes => Enumerable.Range(0, All.Count);

    public static string NameOf(int index) => All[index].Name;

    /// <summary>Runs a case with its own log and returns the log for inspection.</summary>
    public static BaseLog Run(int index)
    {
        var log = new BaseLog();
        All[index].Act(log);
        return log;
    }

    private static List<AssertionCase> Build()
    {
        var cases = new List<AssertionCase>();
        void Add(string name, bool pass, Action<BaseLog> act) => cases.Add(new AssertionCase(name, pass, act));
        static string Q(string? s) => s is null ? "null" : "'" + s.Replace("\n", "\\n", StringComparison.Ordinal).Replace("\t", "\\t", StringComparison.Ordinal) + "'";

        AddStrings(Add, Q);
        AddNumbers(Add);
        AddBooleans(Add);
        AddDateTimes(Add);
        AddEnums(Add);
        AddStatusCodes(Add);
        AddEnumerables(Add);
        AddDictionaries(Add);
        AddMisc(Add);
        return cases;
    }

    private static void AddStrings(Action<string, bool, Action<BaseLog>> add, Func<string?, string> q)
    {
        foreach (var a in Texts)
        {
            add($"String {q(a)} IsNullOrEmpty", string.IsNullOrEmpty(a), l => Assertions.Verify(a, l).IsNullOrEmpty());
            add($"String {q(a)} IsNotNullOrEmpty", !string.IsNullOrEmpty(a), l => Assertions.Verify(a, l).IsNotNullOrEmpty());
            add($"String {q(a)} IsNullOrWhiteSpace", string.IsNullOrWhiteSpace(a), l => Assertions.Verify(a, l).IsNullOrWhiteSpace());
            add($"String {q(a)} IsNotNullOrWhiteSpace", !string.IsNullOrWhiteSpace(a), l => Assertions.Verify(a, l).IsNotNullOrWhiteSpace());

            foreach (var e in Texts)
            {
                foreach (var ic in new[] { false, true })
                {
                    var cmp = ic ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
                    var tag = ic ? "ignoring case" : "case-sensitive";
                    add($"String {q(a)} Equals {q(e)} {tag}", string.Equals(a, e, cmp), l => Assertions.Verify(a, l).Equals(e, null, ic));
                    add($"String {q(a)} DoesNotEqual {q(e)} {tag}", !string.Equals(a, e, cmp), l => Assertions.Verify(a, l).DoesNotEqual(e, null, ic));
                    if (e is null)
                    {
                        continue;
                    }

                    add($"String {q(a)} Contains {q(e)} {tag}", a?.Contains(e, cmp) == true, l => Assertions.Verify(a, l).Contains(e, null, ic));
                    add($"String {q(a)} DoesNotContain {q(e)} {tag}", a?.Contains(e, cmp) != true, l => Assertions.Verify(a, l).DoesNotContain(e, null, ic));
                    add($"String {q(a)} StartsWith {q(e)} {tag}", a?.StartsWith(e, cmp) == true, l => Assertions.Verify(a, l).StartsWith(e, null, ic));
                    add($"String {q(a)} EndsWith {q(e)} {tag}", a?.EndsWith(e, cmp) == true, l => Assertions.Verify(a, l).EndsWith(e, null, ic));
                }
            }
        }

        foreach (var a in Texts)
        {
            foreach (var pattern in new[] { "^abc$", "a.c", @"^\s*$", @"\d+", "^$" })
            {
                add($"String {q(a)} Matches /{pattern}/", a is not null && Regex.IsMatch(a, pattern), l => Assertions.Verify(a, l).Matches(pattern));
            }

            add($"String {q(a)} Matches /^abc$/ ignoring case option", a is not null && Regex.IsMatch(a, "^abc$", RegexOptions.IgnoreCase), l => Assertions.Verify(a, l).Matches("^abc$", null, RegexOptions.IgnoreCase));
        }
    }

    private static void AddNumbers(Action<string, bool, Action<BaseLog>> add)
    {
        Numeric<int>(add, [0, 1, -1, 5, 10, int.MaxValue, int.MinValue]);
        Numeric<long>(add, [0L, 1L, -1L, 100L, long.MaxValue, long.MinValue]);
        Numeric<short>(add, [0, 1, -1, short.MaxValue, short.MinValue]);
        Numeric<byte>(add, [0, 1, 5, 200, byte.MaxValue]);
        Numeric<double>(add, [0d, 1d, -1d, 0.5, 1.5, 1e300, -1e300, double.Epsilon]);
        Numeric<float>(add, [0f, 1f, -1f, 0.5f, 1.5f, 1e30f]);
        Numeric<decimal>(add, [0m, 1m, -1m, 0.5m, 1.5m, 79228162514264337593543950335m]);
#if !SOFTLY_NETSTANDARD
        Numeric<BigInteger>(add, [BigInteger.Zero, BigInteger.One, BigInteger.MinusOne, BigInteger.Pow(10, 30)]);
#endif

        foreach (var nan in new[] { double.NaN, double.PositiveInfinity, double.NegativeInfinity })
        {
            add($"Double {nan} IsCloseTo itself", !double.IsNaN(nan) && nan.Equals(nan), l => Assertions.Verify(nan, l).IsCloseTo(nan, 0.1));
            add($"Double {nan} IsCloseTo 1", false, l => Assertions.Verify(nan, l).IsCloseTo(1d, double.MaxValue));
            add($"Double 1 IsCloseTo {nan}", false, l => Assertions.Verify(1d, l).IsCloseTo(nan, double.MaxValue));
        }
    }

    private static void Numeric<T>(Action<string, bool, Action<BaseLog>> add, T[] values)
#if SOFTLY_NETSTANDARD
        where T : struct, IComparable<T>, IConvertible, IFormattable
#else
        where T : INumber<T>, IFormattable
#endif
    {
        var kind = typeof(T).Name;
        foreach (var a in values)
        {
            foreach (var e in values)
            {
                var n = $"{kind} {a.ToString(null, CultureInfo.InvariantCulture)} vs {e.ToString(null, CultureInfo.InvariantCulture)}";
                add($"{n} Equals", a.CompareTo(e) == 0, l => Assertions.Verify(a, l).Equals(e));
                add($"{n} DoesNotEqual", a.CompareTo(e) != 0, l => Assertions.Verify(a, l).DoesNotEqual(e));
                add($"{n} IsGreaterThan", a.CompareTo(e) > 0, l => Assertions.Verify(a, l).IsGreaterThan(e));
                add($"{n} IsGreaterThanOrEqualTo", a.CompareTo(e) >= 0, l => Assertions.Verify(a, l).IsGreaterThanOrEqualTo(e));
                add($"{n} IsLessThan", a.CompareTo(e) < 0, l => Assertions.Verify(a, l).IsLessThan(e));
                add($"{n} IsLessThanOrEqualTo", a.CompareTo(e) <= 0, l => Assertions.Verify(a, l).IsLessThanOrEqualTo(e));
            }
        }

        var sorted = values.OrderBy(v => v).ToArray();
        var min = sorted[0];
        var max = sorted[^1];
        foreach (var a in values)
        {
            add($"{kind} {a.ToString(null, CultureInfo.InvariantCulture)} IsInRange [min,max]", true, l => Assertions.Verify(a, l).IsInRange(min, max));
            add($"{kind} {a.ToString(null, CultureInfo.InvariantCulture)} IsInRange [a,a]", true, l => Assertions.Verify(a, l).IsInRange(a, a));
            add($"{kind} {a.ToString(null, CultureInfo.InvariantCulture)} IsCloseTo itself with zero tolerance", true, l => Assertions.Verify(a, l).IsCloseTo(a, default(T)!));
        }
    }

    private static void AddBooleans(Action<string, bool, Action<BaseLog>> add)
    {
        add("Bool true IsTrue", true, l => Assertions.Verify(true, l).IsTrue());
        add("Bool false IsTrue", false, l => Assertions.Verify(false, l).IsTrue());
        add("Bool true IsFalse", false, l => Assertions.Verify(true, l).IsFalse());
        add("Bool false IsFalse", true, l => Assertions.Verify(false, l).IsFalse());
        add("Bool with explicit message", false, l => Assertions.Verify(false, l).IsTrue("custom message"));
    }

    private static void AddDateTimes(Action<string, bool, Action<BaseLog>> add)
    {
        var baseTime = new DateTime(2024, 2, 29, 12, 0, 0, DateTimeKind.Utc);
        var offsets = new[] { TimeSpan.Zero, TimeSpan.FromTicks(1), TimeSpan.FromSeconds(1), TimeSpan.FromMinutes(-5), TimeSpan.FromDays(366) };
        foreach (var delta in offsets)
        {
            var other = baseTime + delta;
            var n = $"DateTime base vs base+{delta}";
            add($"{n} Equals", baseTime == other, l => Assertions.Verify(baseTime, l).Equals(other));
            add($"{n} IsBefore", baseTime < other, l => Assertions.Verify(baseTime, l).IsBefore(other));
            add($"{n} IsAfter", baseTime > other, l => Assertions.Verify(baseTime, l).IsAfter(other));
            foreach (var tol in new[] { TimeSpan.Zero, TimeSpan.FromSeconds(1), TimeSpan.FromHours(1) })
            {
                add($"{n} IsWithin {tol}", (baseTime - other).Duration() <= tol, l => Assertions.Verify(baseTime, l).IsWithin(other, tol));
            }

            var dto = new DateTimeOffset(baseTime);
            var dtoOther = dto + delta;
            add($"DateTimeOffset base vs base+{delta} Equals", dto == dtoOther, l => Assertions.Verify(dto, l).Equals(dtoOther));
            add($"DateTimeOffset base vs base+{delta} IsBefore", dto < dtoOther, l => Assertions.Verify(dto, l).IsBefore(dtoOther));
            add($"DateTimeOffset base vs base+{delta} IsAfter", dto > dtoOther, l => Assertions.Verify(dto, l).IsAfter(dtoOther));
        }

        var plusTwo = new DateTimeOffset(2024, 1, 1, 14, 0, 0, TimeSpan.FromHours(2));
        var utc = new DateTimeOffset(2024, 1, 1, 12, 0, 0, TimeSpan.Zero);
        add("DateTimeOffset same instant in different zones Equals", true, l => Assertions.Verify(plusTwo, l).Equals(utc));
        add("DateTimeOffset same instant in different zones IsBefore", false, l => Assertions.Verify(plusTwo, l).IsBefore(utc));
        add("DateTime MinValue IsBefore MaxValue", true, l => Assertions.Verify(DateTime.MinValue, l).IsBefore(DateTime.MaxValue));
        add("DateTime MaxValue IsAfter MinValue", true, l => Assertions.Verify(DateTime.MaxValue, l).IsAfter(DateTime.MinValue));

        var spans = new[] { TimeSpan.Zero, TimeSpan.FromSeconds(1), TimeSpan.FromSeconds(-1), TimeSpan.MaxValue, TimeSpan.MinValue };
        foreach (var a in spans)
        {
            foreach (var e in spans)
            {
                var n = $"TimeSpan {a} vs {e}";
                add($"{n} Equals", a.CompareTo(e) == 0, l => Assertions.Verify(a, l).Equals(e));
                add($"{n} DoesNotEqual", a.CompareTo(e) != 0, l => Assertions.Verify(a, l).DoesNotEqual(e));
                add($"{n} IsGreaterThan", a.CompareTo(e) > 0, l => Assertions.Verify(a, l).IsGreaterThan(e));
                add($"{n} IsLessThan", a.CompareTo(e) < 0, l => Assertions.Verify(a, l).IsLessThan(e));
                add($"{n} IsInRange [e,e]", a.CompareTo(e) == 0, l => Assertions.Verify(a, l).IsInRange(e, e));
            }
        }

        add("TimeSpan 1s IsCloseTo 1.5s within 1s", true, l => Assertions.Verify(TimeSpan.FromSeconds(1), l).IsCloseTo(TimeSpan.FromSeconds(1.5), TimeSpan.FromSeconds(1)));
        add("TimeSpan 1s IsCloseTo 3s within 1s", false, l => Assertions.Verify(TimeSpan.FromSeconds(1), l).IsCloseTo(TimeSpan.FromSeconds(3), TimeSpan.FromSeconds(1)));
        add("TimeSpan 1s IsCloseTo 2s within exactly 1s", true, l => Assertions.Verify(TimeSpan.FromSeconds(1), l).IsCloseTo(TimeSpan.FromSeconds(2), TimeSpan.FromSeconds(1)));
    }

    private static void AddEnums(Action<string, bool, Action<BaseLog>> add)
    {
        foreach (var a in Enum.GetValues<Color>())
        {
            foreach (var e in Enum.GetValues<Color>())
            {
                add($"Enum Color.{a} Equals {e}", a.CompareTo(e) == 0, l => Assertions.VerifyEnums(a, l).Equals(e));
                add($"Enum Color.{a} DoesNotEqual {e}", a.CompareTo(e) != 0, l => Assertions.VerifyEnums(a, l).DoesNotEqual(e));
                add($"Enum Color.{a} IsOneOf [{e}]", a.CompareTo(e) == 0, l => Assertions.VerifyEnums(a, l).IsOneOf([e]));
            }

            add($"Enum Color.{a} IsDefined", true, l => Assertions.VerifyEnums(a, l).IsDefined());
            add($"Enum Color.{a} IsNotDefined", false, l => Assertions.VerifyEnums(a, l).IsNotDefined());
            add($"Enum Color.{a} IsOneOf empty", false, l => Assertions.VerifyEnums(a, l).IsOneOf([]));
        }

        add("Enum Color 99 IsDefined", false, l => Assertions.VerifyEnums((Color)99, l).IsDefined());
        add("Enum Color 99 IsNotDefined", true, l => Assertions.VerifyEnums((Color)99, l).IsNotDefined());
        add("Enum Color -1 IsNotDefined", true, l => Assertions.VerifyEnums((Color)(-1), l).IsNotDefined());

        foreach (var a in new[] { Access.None, Access.Read, Access.Write, Access.Execute, Access.Read | Access.Write, Access.All })
        {
            foreach (var flag in new[] { Access.Read, Access.Write, Access.Execute, Access.All, Access.Read | Access.Write })
            {
                add($"Flags {a} HasFlag {flag}", (a & flag) == flag, l => Assertions.VerifyEnums(a, l).HasFlag(flag));
            }

            add($"Flags {a} IsDefined only for named members", Enum.IsDefined(a), l => Assertions.VerifyEnums(a, l).IsDefined());
        }

        add("Flags 8 IsNotDefined", true, l => Assertions.VerifyEnums((Access)8, l).IsNotDefined());
        add("Flags None HasFlag None", true, l => Assertions.VerifyEnums(Access.None, l).HasFlag(Access.None));
    }

    private static void AddStatusCodes(Action<string, bool, Action<BaseLog>> add)
    {
        foreach (var code in new[] { 100, 101, 199, 200, 201, 202, 204, 206, 299, 300, 301, 302, 304, 307, 308, 399, 400, 401, 403, 404, 409, 418, 422, 429, 499, 500, 501, 502, 503, 504, 599, 600 })
        {
            var s = (HttpStatusCode)code;
            add($"Status {code} IsSuccess", code is >= 200 and < 300, l => Assertions.Verify(s, l).IsSuccess());
            add($"Status {code} IsRedirection", code is >= 300 and < 400, l => Assertions.Verify(s, l).IsRedirection());
            add($"Status {code} IsClientError", code is >= 400 and < 500, l => Assertions.Verify(s, l).IsClientError());
            add($"Status {code} IsServerError", code is >= 500 and < 600, l => Assertions.Verify(s, l).IsServerError());
            add($"Status {code} IsOk", code == 200, l => Assertions.Verify(s, l).IsOk());
            add($"Status {code} IsCreated", code == 201, l => Assertions.Verify(s, l).IsCreated());
            add($"Status {code} IsNoContent", code == 204, l => Assertions.Verify(s, l).IsNoContent());
            add($"Status {code} IsBadRequest", code == 400, l => Assertions.Verify(s, l).IsBadRequest());
            add($"Status {code} IsUnauthorized", code == 401, l => Assertions.Verify(s, l).IsUnauthorized());
            add($"Status {code} IsForbidden", code == 403, l => Assertions.Verify(s, l).IsForbidden());
            add($"Status {code} IsNotFound", code == 404, l => Assertions.Verify(s, l).IsNotFound());
            add($"Status {code} Equals 200", code == 200, l => Assertions.Verify(s, l).Equals(HttpStatusCode.OK));
            add($"Status {code} IsInRange 200-299", code is >= 200 and <= 299, l => Assertions.Verify(s, l).IsInRange(HttpStatusCode.OK, (HttpStatusCode)299));
            add($"Status {code} IsInRange 400-404 inclusive", code is >= 400 and <= 404, l => Assertions.Verify(s, l).IsInRange(HttpStatusCode.BadRequest, HttpStatusCode.NotFound));
        }
    }

    private static void AddEnumerables(Action<string, bool, Action<BaseLog>> add)
    {
        var inputs = new Dictionary<string, int[]?>
        {
            ["null"] = null,
            ["empty"] = [],
            ["single"] = [1],
            ["ascending"] = [1, 2, 3],
            ["descending"] = [3, 2, 1],
            ["duplicates"] = [1, 1, 2],
            ["unsorted"] = [2, 1, 3],
            ["negatives"] = [-3, -2, -1],
        };

        foreach (var (name, a) in inputs)
        {
            var n = $"Enumerable {name}";
            add($"{n} IsNull", a is null, l => Assertions.Verify<int>(a, l).IsNull());
            add($"{n} IsNotNull", a is not null, l => Assertions.Verify<int>(a, l).IsNotNull());
            add($"{n} IsEmpty", a is { Length: 0 }, l => Assertions.Verify<int>(a, l).IsEmpty());
            add($"{n} IsNotEmpty", a is { Length: > 0 }, l => Assertions.Verify<int>(a, l).IsNotEmpty());
            add($"{n} HasNoDuplicates", a is not null && a.Distinct().Count() == a.Length, l => Assertions.Verify<int>(a, l).HasNoDuplicates());
            add($"{n} IsInOrder", a is not null && a.SequenceEqual(a.Order()), l => Assertions.Verify<int>(a, l).IsInOrder());
            add($"{n} IsInDescendingOrder", a is not null && a.SequenceEqual(a.OrderDescending()), l => Assertions.Verify<int>(a, l).IsInDescendingOrder());
            add($"{n} AllSatisfy positive", a is not null && a.All(x => x > 0), l => Assertions.Verify<int>(a, l).AllSatisfy(x => x > 0));
            add($"{n} AnySatisfy positive", a is not null && a.Any(x => x > 0), l => Assertions.Verify<int>(a, l).AnySatisfy(x => x > 0));
            add($"{n} NoneSatisfy positive", a is not null && !a.Any(x => x > 0), l => Assertions.Verify<int>(a, l).NoneSatisfy(x => x > 0));
            for (var count = 0; count <= 4; count++)
            {
                var c = count;
                add($"{n} HasCount {c}", a is not null && a.Length == c, l => Assertions.Verify<int>(a, l).HasCount(c));
            }

            foreach (var item in new[] { 0, 1, 3 })
            {
                add($"{n} Contains {item}", a?.Contains(item) == true, l => Assertions.Verify<int>(a, l).Contains(item));
                add($"{n} DoesNotContain {item}", a is not null && !a.Contains(item), l => Assertions.Verify<int>(a, l).DoesNotContain(item));
            }

            foreach (var (otherName, e) in inputs.Where(p => p.Value is not null))
            {
                var m = $"{n} vs {otherName}";
                add($"{m} Equals ordered", a is not null && a.SequenceEqual(e!), l => Assertions.Verify<int>(a, l).Equals(e!));
                add($"{m} Equals ignoring order", a is not null && a.Order().SequenceEqual(e!.Order()), l => Assertions.Verify<int>(a, l).Equals(e!, null, true));
                add($"{m} ContainsAll", a is not null && e!.All(a.Contains), l => Assertions.Verify<int>(a, l).ContainsAll(e!));
            }
        }

        add("Enumerable strings Contains ignoring case via comparer", true, l => Assertions.Verify<string>(["Apple", "Pear"], l).Contains("APPLE", null, StringComparer.OrdinalIgnoreCase));
        add("Enumerable strings Contains is case-sensitive by default", false, l => Assertions.Verify<string>(["Apple"], l).Contains("APPLE"));
        add("Enumerable strings HasNoDuplicates with ignore-case comparer", false, l => Assertions.Verify<string>(["a", "A"], l).HasNoDuplicates(null, StringComparer.OrdinalIgnoreCase));
        add("Enumerable strings HasNoDuplicates case-sensitive", true, l => Assertions.Verify<string>(["a", "A"], l).HasNoDuplicates());
        add("Enumerable IsInOrder with reversing comparer", true, l => Assertions.Verify<int>([3, 2, 1], l).IsInOrder(null, Comparer<int>.Create((x, y) => y.CompareTo(x))));
        add("Enumerable IsInOrder on null elements", true, l => Assertions.Verify<string?>([null, "a", "b"], l).IsInOrder());
        add("Enumerable of nulls Equals", true, l => Assertions.Verify<string?>([null, null], l).Equals([null, null]));
        add("Enumerable lazy sequence is enumerated", true, l => Assertions.Verify<int>(Enumerable.Range(1, 5), l).HasCount(5));
        add("Enumerable large sequence", true, l => Assertions.Verify<int>(Enumerable.Range(0, 10_000), l).IsInOrder());
        add("Enumerable nested list equals", true, l => Assertions.Verify([["a", "b"], ["c"]], l).Equals([["a", "b"], ["c"]]));
        add("Enumerable nested list different row count", false, l => Assertions.Verify([["a"], ["c"]], l).Equals([["a"]]));
        add("Enumerable nested list different column count", false, l => Assertions.Verify([["a", "b"]], l).Equals([["a"]]));
        add("Enumerable nested list empty vs empty", true, l => Assertions.Verify(new List<List<string>>(), l).Equals([]));
        add("Enumerable nested list empty row vs missing row", false, l => Assertions.Verify([new List<string>()], l).Equals([]));
        add("List<string> Contains", true, l => Assertions.Verify(new List<string> { "x", "y" }, l).Contains("y"));
        add("List<string> HasCount mismatch", false, l => Assertions.Verify(new List<string> { "x" }, l).HasCount(2));
    }

    private static void AddDictionaries(Action<string, bool, Action<BaseLog>> add)
    {
        var map = new Dictionary<string, int> { ["one"] = 1, ["two"] = 2 };
        var empty = new Dictionary<string, int>();
        Dictionary<string, int>? none = null;
        add("Dictionary IsNull on null", true, l => Assertions.VerifyDictionary(none, l).IsNull());
        add("Dictionary IsNotNull on null", false, l => Assertions.VerifyDictionary(none, l).IsNotNull());
        add("Dictionary IsEmpty on empty", true, l => Assertions.VerifyDictionary(empty, l).IsEmpty());
        add("Dictionary IsEmpty on populated", false, l => Assertions.VerifyDictionary(map, l).IsEmpty());
        add("Dictionary IsNotEmpty on populated", true, l => Assertions.VerifyDictionary(map, l).IsNotEmpty());
        add("Dictionary IsNotEmpty on null", false, l => Assertions.VerifyDictionary(none, l).IsNotEmpty());
        add("Dictionary HasCount 2", true, l => Assertions.VerifyDictionary(map, l).HasCount(2));
        add("Dictionary HasCount 3", false, l => Assertions.VerifyDictionary(map, l).HasCount(3));
        add("Dictionary HasCount 0 on null", false, l => Assertions.VerifyDictionary(none, l).HasCount(0));
        add("Dictionary ContainsKey present", true, l => Assertions.VerifyDictionary(map, l).ContainsKey("one"));
        add("Dictionary ContainsKey absent", false, l => Assertions.VerifyDictionary(map, l).ContainsKey("three"));
        add("Dictionary ContainsKey is case-sensitive", false, l => Assertions.VerifyDictionary(map, l).ContainsKey("ONE"));
        add("Dictionary DoesNotContainKey absent", true, l => Assertions.VerifyDictionary(map, l).DoesNotContainKey("three"));
        add("Dictionary DoesNotContainKey present", false, l => Assertions.VerifyDictionary(map, l).DoesNotContainKey("one"));
        add("Dictionary ContainsValue present", true, l => Assertions.VerifyDictionary(map, l).ContainsValue(2));
        add("Dictionary ContainsValue absent", false, l => Assertions.VerifyDictionary(map, l).ContainsValue(3));
        add("Dictionary HasValue match", true, l => Assertions.VerifyDictionary(map, l).HasValue("one", 1));
        add("Dictionary HasValue wrong value", false, l => Assertions.VerifyDictionary(map, l).HasValue("one", 2));
        add("Dictionary HasValue missing key", false, l => Assertions.VerifyDictionary(map, l).HasValue("zzz", 1));
        add("Dictionary ContainsAll subset", true, l => Assertions.VerifyDictionary(map, l).ContainsAll([new("one", 1)]));
        add("Dictionary ContainsAll empty expectation", true, l => Assertions.VerifyDictionary(map, l).ContainsAll([]));
        add("Dictionary ContainsAll wrong value", false, l => Assertions.VerifyDictionary(map, l).ContainsAll([new("one", 9)]));
        add("Dictionary ContainsAll missing key", false, l => Assertions.VerifyDictionary(map, l).ContainsAll([new("x", 1)]));
        add("Dictionary ContainsValue with comparer", true, l => Assertions.VerifyDictionary(new Dictionary<string, string> { ["k"] = "V" }, l).ContainsValue("v", null, StringComparer.OrdinalIgnoreCase));
        add("Dictionary HasValue with comparer", true, l => Assertions.VerifyDictionary(new Dictionary<string, string> { ["k"] = "V" }, l).HasValue("k", "v", null, StringComparer.OrdinalIgnoreCase));
        add("Dictionary null value present", true, l => Assertions.VerifyDictionary(new Dictionary<string, string?> { ["k"] = null }, l).HasValue("k", null));
    }

    private static void AddMisc(Action<string, bool, Action<BaseLog>> add)
    {
        var id = Guid.NewGuid();
        var other = Guid.NewGuid();
        add("Guid Equals same", true, l => Assertions.Verify(id, l).Equals(id));
        add("Guid Equals different", false, l => Assertions.Verify(id, l).Equals(other));
        add("Guid DoesNotEqual different", true, l => Assertions.Verify(id, l).DoesNotEqual(other));
        add("Guid DoesNotEqual same", false, l => Assertions.Verify(id, l).DoesNotEqual(id));
        add("Guid IsEmpty on Empty", true, l => Assertions.Verify(Guid.Empty, l).IsEmpty());
        add("Guid IsEmpty on value", false, l => Assertions.Verify(id, l).IsEmpty());
        add("Guid IsNotEmpty on value", true, l => Assertions.Verify(id, l).IsNotEmpty());
        add("Guid IsNotEmpty on Empty", false, l => Assertions.Verify(Guid.Empty, l).IsNotEmpty());
        add("Guid parsed from upper case equals", true, l => Assertions.Verify(Guid.Parse(id.ToString().ToUpperInvariant()), l).Equals(id));

        var uri = new Uri("https://api.example.com:8443/v1/users?id=42&flag=&name=a%20b");
        Uri? nullUri = null;
        add("Uri IsNull on null", true, l => Assertions.Verify(nullUri, l).IsNull());
        add("Uri IsNotNull on value", true, l => Assertions.Verify(uri, l).IsNotNull());
        add("Uri IsNotNull on null", false, l => Assertions.Verify(nullUri, l).IsNotNull());
        add("Uri Equals same", true, l => Assertions.Verify(uri, l).Equals(new Uri(uri.ToString())));
        add("Uri Equals different", false, l => Assertions.Verify(uri, l).Equals(new Uri("https://example.com")));
        add("Uri Equals on null actual", false, l => Assertions.Verify(nullUri, l).Equals(uri));
        add("Uri HasScheme https", true, l => Assertions.Verify(uri, l).HasScheme("https"));
        add("Uri HasScheme http", false, l => Assertions.Verify(uri, l).HasScheme("http"));
        add("Uri HasScheme on null", false, l => Assertions.Verify(nullUri, l).HasScheme("https"));
        add("Uri HasHost", true, l => Assertions.Verify(uri, l).HasHost("api.example.com"));
        add("Uri HasHost wrong", false, l => Assertions.Verify(uri, l).HasHost("example.com"));
        add("Uri HasPath", true, l => Assertions.Verify(uri, l).HasPath("/v1/users"));
        add("Uri HasPath wrong", false, l => Assertions.Verify(uri, l).HasPath("/v2/users"));
        add("Uri HasQueryParameter present", true, l => Assertions.Verify(uri, l).HasQueryParameter("id"));
        add("Uri HasQueryParameter value", true, l => Assertions.Verify(uri, l).HasQueryParameter("id", "42"));
        add("Uri HasQueryParameter wrong value", false, l => Assertions.Verify(uri, l).HasQueryParameter("id", "43"));
        add("Uri HasQueryParameter missing", false, l => Assertions.Verify(uri, l).HasQueryParameter("nope"));
        add("Uri HasQueryParameter empty value", true, l => Assertions.Verify(uri, l).HasQueryParameter("flag", string.Empty));
        add("Uri HasQueryParameter decoded value", true, l => Assertions.Verify(uri, l).HasQueryParameter("name", "a b"));
        add("Uri HasQueryParameter on no query", false, l => Assertions.Verify(new Uri("https://example.com/"), l).HasQueryParameter("id"));
        add("Uri relative HasPath is not supported", false, l => Assertions.Verify(new Uri("/a/b", UriKind.Relative), l).HasPath("/a/b"));
        add("Uri relative HasHost fails", false, l => Assertions.Verify(new Uri("/a/b", UriKind.Relative), l).HasHost("x"));

        var person = new Person("Ann", 30, new Person("Bob", 31), ["a", "b"]);
        add("Object IsNull on null", true, l => Assertions.Verify((object?)null, l).IsNull());
        add("Object IsNull on value", false, l => Assertions.Verify(person, l).IsNull());
        add("Object IsNotNull on value", true, l => Assertions.Verify(person, l).IsNotNull());
        add("Object IsNotNull on null", false, l => Assertions.Verify((object?)null, l).IsNotNull());
        add("Object IsInstanceOf matching", true, l => Assertions.Verify(person, l).IsInstanceOf<Person>());
        add("Object IsInstanceOf base type", true, l => Assertions.Verify((object)"text", l).IsInstanceOf<object>());
        add("Object IsInstanceOf wrong type", false, l => Assertions.Verify(person, l).IsInstanceOf<string>());
        add("Object IsInstanceOf on null", false, l => Assertions.Verify((object?)null, l).IsInstanceOf<Person>());
        add("Object IsNotInstanceOf wrong type", true, l => Assertions.Verify(person, l).IsNotInstanceOf<string>());
        add("Object IsNotInstanceOf matching", false, l => Assertions.Verify(person, l).IsNotInstanceOf<Person>());
        add("Object AreSame identical", true, l => Assertions.Verify(person, l).AreSame(person));
        add("Object AreSame equal copy", false, l => Assertions.Verify(person, l).AreSame(person with { }));
        add("Object AreNotSame equal copy", true, l => Assertions.Verify(person, l).AreNotSame(person with { }));
        add("Object AreSame null and null", true, l => Assertions.Verify((object?)null, l).AreSame(null));
        add("Object Equals structurally equal", true, l => Assertions.Verify(person, l).Equals(new Person("Ann", 30, new Person("Bob", 31), ["a", "b"])));
        add("Object Equals differing nested value", false, l => Assertions.Verify(person, l).Equals(new Person("Ann", 30, new Person("Bob", 99), ["a", "b"])));
        add("Object Equals differing list order", false, l => Assertions.Verify(person, l).Equals(new Person("Ann", 30, new Person("Bob", 31), ["b", "a"])));
        add("Object Equals null vs value", false, l => Assertions.Verify((object?)null, l).Equals(person));
        add("Object Equals value vs null", false, l => Assertions.Verify(person, l).Equals(null));
        add("Object Equals null vs null", true, l => Assertions.Verify((object?)null, l).Equals(null));
        add("Object IsEquivalentTo ignoring a member", true, l => Assertions.Verify(person, l).IsEquivalentTo(person with { Age = 1 }, null, ["Age"]));
        add("Object IsEquivalentTo ignoring a member case-insensitively", true, l => Assertions.Verify(person, l).IsEquivalentTo(person with { Age = 1 }, null, ["age"]));
        add("Object IsEquivalentTo without ignoring", false, l => Assertions.Verify(person, l).IsEquivalentTo(person with { Age = 1 }));
        add("Object IsEquivalentTo ignoring nested member", true, l => Assertions.Verify(person, l).IsEquivalentTo(new Person("Ann", 30, new Person("Bob", 5), ["a", "b"]), null, ["Age", "Friend"]));
        add("Object IsEquivalentTo anonymous types", true, l => Assertions.Verify(new { X = 1, Y = "a" }, l).IsEquivalentTo(new { X = 1, Y = "a" }));
        add("Object IsEquivalentTo anonymous types differ", false, l => Assertions.Verify(new { X = 1, Y = "a" }, l).IsEquivalentTo(new { X = 1, Y = "b" }));
        add("Object IsEquivalentTo boxed primitives", true, l => Assertions.Verify((object)5, l).IsEquivalentTo(5));
        add("Object IsEquivalentTo string vs number", false, l => Assertions.Verify((object)"5", l).IsEquivalentTo(5));

        foreach (var (status, expectPass) in new[] { (HttpStatusCode.OK, true), (HttpStatusCode.NotFound, false) })
        {
            add($"HttpResponse {status} IsSuccess", expectPass, l => { using var r = new HttpResponseMessage(status); Assertions.Verify(r, l).IsSuccess(); });
            add($"HttpResponse {status} HasStatus OK", expectPass, l => { using var r = new HttpResponseMessage(status); Assertions.Verify(r, l).HasStatus(HttpStatusCode.OK); });
        }

        add("HttpResponse null IsSuccess", false, l => Assertions.Verify((HttpResponseMessage?)null, l).IsSuccess());
        add("HttpResponse null HasStatus", false, l => Assertions.Verify((HttpResponseMessage?)null, l).HasStatus(HttpStatusCode.OK));
        add("HttpResponse null HasHeader", false, l => Assertions.Verify((HttpResponseMessage?)null, l).HasHeader("X"));
        add("HttpResponse HasHeader present", true, l => { using var r = new HttpResponseMessage(); r.Headers.Add("X-Id", "7"); Assertions.Verify(r, l).HasHeader("X-Id"); });
        add("HttpResponse HasHeader is case-insensitive", true, l => { using var r = new HttpResponseMessage(); r.Headers.Add("X-Id", "7"); Assertions.Verify(r, l).HasHeader("x-id"); });
        add("HttpResponse HasHeader absent", false, l => { using var r = new HttpResponseMessage(); Assertions.Verify(r, l).HasHeader("X-Id"); });
        add("HttpResponse HasHeaderValue match", true, l => { using var r = new HttpResponseMessage(); r.Headers.Add("X-Id", "7"); Assertions.Verify(r, l).HasHeaderValue("X-Id", "7"); });
        add("HttpResponse HasHeaderValue mismatch", false, l => { using var r = new HttpResponseMessage(); r.Headers.Add("X-Id", "7"); Assertions.Verify(r, l).HasHeaderValue("X-Id", "8"); });
        add("HttpResponse HasHeaderValue multiple values", true, l => { using var r = new HttpResponseMessage(); r.Headers.Add("X-Id", ["7", "8"]); Assertions.Verify(r, l).HasHeaderValue("X-Id", "8"); });
        add("HttpResponse HasHeaderValue content header", true, l => { using var r = new HttpResponseMessage { Content = new StringContent("x") }; r.Content.Headers.Add("X-C", "1"); Assertions.Verify(r, l).HasHeaderValue("X-C", "1"); });
        add("HttpResponse HasContentType json", true, l => { using var r = new HttpResponseMessage { Content = new StringContent("{}", System.Text.Encoding.UTF8, "application/json") }; Assertions.Verify(r, l).HasContentType("application/json"); });
        add("HttpResponse HasContentType mismatch", false, l => { using var r = new HttpResponseMessage { Content = new StringContent("{}", System.Text.Encoding.UTF8, "application/json") }; Assertions.Verify(r, l).HasContentType("text/plain"); });
        add("HttpResponse HasContentType without content", false, l => { using var r = new HttpResponseMessage(); Assertions.Verify(r, l).HasContentType("text/plain"); });
        add("HttpResponse ContentContainsAsync match", true, l => { using var r = new HttpResponseMessage { Content = new StringContent("hello world") }; Assertions.Verify(r, l).ContentContainsAsync("world").GetAwaiter().GetResult(); });
        add("HttpResponse ContentContainsAsync miss", false, l => { using var r = new HttpResponseMessage { Content = new StringContent("hello") }; Assertions.Verify(r, l).ContentContainsAsync("world").GetAwaiter().GetResult(); });
        add("HttpResponse ContentContainsAsync null response", false, l => Assertions.Verify((HttpResponseMessage?)null, l).ContentContainsAsync("x").GetAwaiter().GetResult());

        add("Throws expected exception", true, l => Assertions.Throws<InvalidOperationException>(() => throw new InvalidOperationException("x"), l, "throws"));
        add("Throws derived exception, non-exact", true, l => Assertions.Throws<Exception>(() => throw new ArgumentException("x"), l, "throws", false, false));
        add("Throws derived exception, exact type", false, l => Assertions.Throws<Exception>(() => throw new ArgumentException("x"), l, "throws", false, true));
        add("Throws nothing", false, l => Assertions.Throws<Exception>(() => { }, l, "throws"));
        add("Throws wrong exception", false, l => Assertions.Throws<ArgumentException>(() => throw new InvalidOperationException("x"), l, "throws"));
        add("DoesNotThrow clean", true, l => Assertions.DoesNotThrow(() => { }, "clean", l));
        add("DoesNotThrow throwing", false, l => Assertions.DoesNotThrow(() => throw new InvalidOperationException("boom"), "clean", l));
        add("ThrowsWithMessage matching", true, l => Assertions.ThrowsWithMessage<InvalidOperationException>(() => throw new InvalidOperationException("bad input here"), "bad input", null, l));
        add("ThrowsWithMessage mismatching", false, l => Assertions.ThrowsWithMessage<InvalidOperationException>(() => throw new InvalidOperationException("other"), "bad input", null, l));
        add("ThrowsWithMessage wrong type", false, l => Assertions.ThrowsWithMessage<ArgumentException>(() => throw new InvalidOperationException("bad input"), "bad input", null, l));
        add("ThrowsWithMessage no throw", false, l => Assertions.ThrowsWithMessage<Exception>(() => { }, "x", null, l));
    }
}
