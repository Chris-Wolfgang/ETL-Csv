using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Xunit;

namespace Wolfgang.Etl.Csv.Tests.Unit;

/// <summary>
/// CsvHelper is an implementation detail (#797): no public or protected member of the library may
/// take, return, inherit, implement or be annotated with a type from the CsvHelper assembly.
/// </summary>
public sealed class CsvHelperIsNotPublicTests
{
    private const BindingFlags Declared = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;



    [Fact]
    public void No_public_or_protected_signature_in_the_library_involves_a_CsvHelper_type()
    {
        var leaks = typeof(CsvExtractor<>).Assembly
            .GetExportedTypes()
            .SelectMany(Leaks)
            .ToList();

        Assert.True
        (
            leaks.Count == 0,
            "CsvHelper types are visible in the public API:\n" + string.Join("\n", leaks)
        );
    }



    [Fact]
    public void The_check_finds_a_CsvHelper_type_inside_a_generic_argument()
    {
        Assert.True(InvolvesCsvHelper(typeof(List<CsvHelper.CsvReader[]>)));
    }



    [Fact]
    public void The_check_passes_a_type_without_CsvHelper()
    {
        Assert.False(InvolvesCsvHelper(typeof(Dictionary<string, List<int>>)));
    }



    [Fact]
    public void The_check_reports_every_way_a_type_can_expose_CsvHelper()
    {
        var leaks = Leaks(typeof(ILeakingContract<>))
            .Concat(Leaks(typeof(LeakingType)))
            .ToList();

        Assert.All
        (
            new[]
            {
                "ILeakingContract`1[T]: base type or interface",
                "ILeakingContract`1[T]: generic constraint",
                "ILeakingContract`1[T].Exposed",
                "ILeakingContract`1[T].Write",
                "LeakingType: attribute CsvHelper.Configuration.Attributes.DelimiterAttribute",
                "LeakingType.BadData",
                "LeakingType.Named",
            },
            expected => Assert.Contains(leaks, leak => leak.EndsWith(expected, StringComparison.Ordinal))
        );
    }



    private static IEnumerable<string> Leaks(Type type)
    {
        if (InvolvesCsvHelper(type.BaseType) || type.GetInterfaces().Any(InvolvesCsvHelper))
        {
            yield return $"{type}: base type or interface";
        }

        foreach (var attribute in type.CustomAttributes.Where(a => InvolvesCsvHelper(a.AttributeType)))
        {
            yield return $"{type}: attribute {attribute.AttributeType}";
        }

        if (type.IsGenericTypeDefinition && type.GetGenericArguments().SelectMany(a => a.GetGenericParameterConstraints()).Any(InvolvesCsvHelper))
        {
            yield return $"{type}: generic constraint";
        }

        foreach (var member in type.GetMembers(Declared).Where(IsVisible))
        {
            if (SignatureTypes(member).Any(InvolvesCsvHelper) || member.CustomAttributes.Any(a => InvolvesCsvHelper(a.AttributeType)))
            {
                yield return $"{type}.{member.Name}";
            }
        }
    }



    private static bool IsVisible(MemberInfo member) => member switch
    {
        MethodBase m => m.IsPublic || m.IsFamily || m.IsFamilyOrAssembly,
        FieldInfo f => f.IsPublic || f.IsFamily || f.IsFamilyOrAssembly,
        PropertyInfo p => p.GetAccessors(nonPublic: true).Any(IsVisible),
        EventInfo e => e.AddMethod is not null && IsVisible(e.AddMethod),
        _ => member is Type { IsNestedPublic: true } or Type { IsNestedFamily: true } or Type { IsNestedFamORAssem: true },
    };



    private static IEnumerable<Type?> SignatureTypes(MemberInfo member)
    {
        switch (member)
        {
            case MethodInfo m:
                yield return m.ReturnType;
                foreach (var p in m.GetParameters())
                {
                    yield return p.ParameterType;
                }

                foreach (var constraint in m.IsGenericMethodDefinition ? m.GetGenericArguments().SelectMany(a => a.GetGenericParameterConstraints()) : Enumerable.Empty<Type>())
                {
                    yield return constraint;
                }

                break;
            case ConstructorInfo c:
                foreach (var p in c.GetParameters())
                {
                    yield return p.ParameterType;
                }

                break;
            case PropertyInfo p:
                yield return p.PropertyType;
                break;
            case FieldInfo f:
                yield return f.FieldType;
                break;
            case EventInfo e:
                yield return e.EventHandlerType;
                break;
            case Type t:
                yield return t;
                break;
        }
    }



    private static bool InvolvesCsvHelper(Type? type)
    {
        if (type is null || type.IsGenericParameter)
        {
            return false;
        }

        if (type.HasElementType)
        {
            return InvolvesCsvHelper(type.GetElementType());
        }

        if (string.Equals(type.Assembly.GetName().Name, "CsvHelper", StringComparison.Ordinal))
        {
            return true;
        }

        return type.IsGenericType && type.GetGenericArguments().Any(InvolvesCsvHelper);
    }



    /// <summary>Exposes CsvHelper through an interface, a generic constraint (used by Read), a property and a method (Write).</summary>
    public interface ILeakingContract<T> : CsvHelper.IReaderRow
        where T : CsvHelper.CsvContext
    {
        CsvHelper.CsvContext Exposed { get; }

        void Read(T context);

        void Write(CsvHelper.CsvContext context);
    }



    /// <summary>Exposes CsvHelper through a type attribute, an event and a member attribute; also has a clean event and a public nested type.</summary>
    [CsvHelper.Configuration.Attributes.Delimiter(";")]
    public abstract class LeakingType
    {
        public abstract event EventHandler<LeakingEventArgs<CsvHelper.CsvContext>>? BadData;

        public abstract event EventHandler? Clean;

        [CsvHelper.Configuration.Attributes.Name("n")]
        public abstract string Named { get; }



        public abstract class Nested
        {
            public abstract int Value { get; }
        }
    }



    /// <summary>Event data that carries a CsvHelper type through its generic argument.</summary>
    public abstract class LeakingEventArgs<T> : EventArgs
    {
        public abstract T Value { get; }
    }
}
