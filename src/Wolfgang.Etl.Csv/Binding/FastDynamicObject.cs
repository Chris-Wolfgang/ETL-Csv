using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Dynamic;
using System.Linq.Expressions;
using System.Reflection;

namespace Wolfgang.Etl.Csv.Binding;

/// <summary>
/// A row read as <see cref="object"/> (#931): the fields of one record keyed by their column names, readable
/// as a dictionary or through <see langword="dynamic"/> member access.
/// </summary>
/// <remarks>
/// <para>
/// It behaves exactly as the dynamic row CsvHelper 33 returned, whose type name it keeps:
/// </para>
/// <list type="bullet">
/// <item>every dictionary member is implemented explicitly, so a <see langword="dynamic"/> member access
/// always reads a field, whatever its name (<c>row.Count</c> reads the column <c>Count</c>);</item>
/// <item>getting a member, or invoking one as a method, returns the field; setting a member sets it;</item>
/// <item>a field that does not exist throws <see cref="CsvHelper.CsvHelperException"/>, from the indexer
/// and from member access alike;</item>
/// <item>removing an entry removes its key whatever the value given.</item>
/// </list>
/// </remarks>
[SuppressMessage("Naming", "CA1710:Identifiers should have correct suffix", Justification = "Keeps the type name rows read as object have always had.")]
[SuppressMessage("Design", "MA0016:Prefer using collection abstraction instead of implementation", Justification = "The field is private; the abstraction is what the type implements.")]
internal sealed class FastDynamicObject : IDynamicMetaObjectProvider, IDictionary<string, object?>
{
    // CsvHelperException's constructor that takes a message alone is not public; the rows always threw
    // through it, so the exception is built the same way.
    [SuppressMessage("Major Code Smell", "S3011:Reflection should not be used to increase accessibility of classes, methods, or fields", Justification = "Builds the exception rows read as object have always thrown, through the constructor CsvHelper used.")]
    private static readonly ConstructorInfo NoSuchFieldConstructor =
        typeof(CsvHelper.CsvHelperException).GetConstructor(BindingFlags.Instance | BindingFlags.NonPublic, binder: null, new[] { typeof(string) }, modifiers: null)!;

    private readonly Dictionary<string, object?> _fields = new(StringComparer.Ordinal);



    ICollection<string> IDictionary<string, object?>.Keys => _fields.Keys;



    ICollection<object?> IDictionary<string, object?>.Values => _fields.Values;



    int ICollection<KeyValuePair<string, object?>>.Count => _fields.Count;



    bool ICollection<KeyValuePair<string, object?>>.IsReadOnly => false;



    object? IDictionary<string, object?>.this[string key]
    {
        get
        {
            if (!_fields.ContainsKey(key))
            {
                throw (Exception)NoSuchFieldConstructor.Invoke(new object[] { "FastDynamicObject does not contain a definition for '" + key + "'." });
            }

            return _fields[key];
        }

        set => SetValue(key, value);
    }



    DynamicMetaObject IDynamicMetaObjectProvider.GetMetaObject(Expression parameter) =>
        new MetaObject(parameter, this);



    void IDictionary<string, object?>.Add(string key, object? value) => SetValue(key, value);



    void ICollection<KeyValuePair<string, object?>>.Add(KeyValuePair<string, object?> item) => SetValue(item.Key, item.Value);



    void ICollection<KeyValuePair<string, object?>>.Clear() => _fields.Clear();



    bool ICollection<KeyValuePair<string, object?>>.Contains(KeyValuePair<string, object?> item) =>
        ((ICollection<KeyValuePair<string, object?>>)_fields).Contains(item);



    bool IDictionary<string, object?>.ContainsKey(string key) => _fields.ContainsKey(key);



    [SuppressMessage("Usage", "CA2208:Instantiate argument exceptions correctly", Justification = "The messages are the ones rows read as object have always thrown, word for word, the first passed as the parameter name as it always was.")]
    [SuppressMessage("Usage", "MA0015:Specify the parameter name in ArgumentException", Justification = "The messages are the ones rows read as object have always thrown, word for word.")]
    [SuppressMessage("Major Code Smell", "S3928:Parameter names used into ArgumentException constructors should match an existing one", Justification = "The messages are the ones rows read as object have always thrown, word for word.")]
    void ICollection<KeyValuePair<string, object?>>.CopyTo(KeyValuePair<string, object?>[] array, int arrayIndex)
    {
        if (arrayIndex < 0 || arrayIndex >= array.Length)
        {
            // ReSharper disable once NotResolvedInText -- the message rows read as object have always thrown, passed as the parameter name as it always was
            throw new ArgumentOutOfRangeException("arrayIndex must be greater than or equal to 0 and less then array length.");
        }

        if (_fields.Count + arrayIndex > array.Length)
        {
            throw new ArgumentException("The number of elements in FastDynamicMetaObject is greater than the available space from arrayIndex to the end of the destination array.");
        }

        var index = arrayIndex;
        foreach (var field in _fields)
        {
            array[index] = field;
            index++;
        }
    }



    IEnumerator<KeyValuePair<string, object?>> IEnumerable<KeyValuePair<string, object?>>.GetEnumerator() => _fields.GetEnumerator();



    IEnumerator IEnumerable.GetEnumerator() => _fields.GetEnumerator();



    bool IDictionary<string, object?>.Remove(string key) => _fields.Remove(key);



    bool ICollection<KeyValuePair<string, object?>>.Remove(KeyValuePair<string, object?> item) => _fields.Remove(item.Key);



    bool IDictionary<string, object?>.TryGetValue(string key, out object? value) => _fields.TryGetValue(key, out value);



    // Called by the compiled member assignment, which needs the assigned value back.
    private object? SetValue(string key, object? value)
    {
        _fields[key] = value;
        return value;
    }



    // Binds member access on the row to its fields: getting or invoking a member reads the field through the
    // indexer, setting one writes it. Every other operation binds as on any object.
    private sealed class MetaObject : DynamicMetaObject
    {
        private static readonly MethodInfo GetField = typeof(IDictionary<string, object>).GetProperty("Item")!.GetGetMethod()!;

        // Stryker disable once String : the key only names the method the expression calls; it is never evaluated
        private static readonly MethodInfo SetField = ((MethodCallExpression)((Expression<Func<FastDynamicObject, object?>>)(row => row.SetValue(string.Empty, value: null))).Body).Method;

        private readonly FastDynamicObject _row;



        public MetaObject(Expression expression, FastDynamicObject row)
            : base(expression, BindingRestrictions.Empty, row)
        {
            _row = row;
        }



        public override DynamicMetaObject BindGetMember(GetMemberBinder binder) =>
            Call(GetField, Expression.Constant(binder.Name));



        public override DynamicMetaObject BindSetMember(SetMemberBinder binder, DynamicMetaObject value) =>
            Call(SetField, Expression.Constant(binder.Name), Expression.Convert(value.Expression, typeof(object)));



        public override DynamicMetaObject BindInvokeMember(InvokeMemberBinder binder, DynamicMetaObject[] args) =>
            Call(GetField, Expression.Constant(binder.Name));



        public override IEnumerable<string> GetDynamicMemberNames() => ((IDictionary<string, object?>)_row).Keys;



        private DynamicMetaObject Call(MethodInfo method, params Expression[] arguments) =>
            new
            (
                Expression.Call(Expression.Convert(Expression, LimitType), method, arguments),
                BindingRestrictions.GetTypeRestriction(Expression, LimitType)
            );
    }
}
