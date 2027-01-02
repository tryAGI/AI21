#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace AI21
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct QueryFilter : global::System.IEquatable<QueryFilter>
    {
        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::AI21.ComparisonOperator? ComparisonOperator { get; init; }
#else
        public global::AI21.ComparisonOperator? ComparisonOperator { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ComparisonOperator))]
#endif
        public bool IsComparisonOperator => ComparisonOperator != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickComparisonOperator(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::AI21.ComparisonOperator? value)
        {
            value = ComparisonOperator;
            return IsComparisonOperator;
        }

        /// <summary>
        ///
        /// </summary>
        public global::AI21.ComparisonOperator PickComparisonOperator() => ComparisonOperator is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ComparisonOperator' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::System.Collections.Generic.Dictionary<string, global::AI21.ComparisonOperator>? QueryFilterVariant2 { get; init; }
#else
        public global::System.Collections.Generic.Dictionary<string, global::AI21.ComparisonOperator>? QueryFilterVariant2 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(QueryFilterVariant2))]
#endif
        public bool IsQueryFilterVariant2 => QueryFilterVariant2 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickQueryFilterVariant2(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::System.Collections.Generic.Dictionary<string, global::AI21.ComparisonOperator>? value)
        {
            value = QueryFilterVariant2;
            return IsQueryFilterVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, global::AI21.ComparisonOperator> PickQueryFilterVariant2() => QueryFilterVariant2 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'QueryFilterVariant2' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator QueryFilter(global::AI21.ComparisonOperator value) => new QueryFilter((global::AI21.ComparisonOperator?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::AI21.ComparisonOperator?(QueryFilter @this) => @this.ComparisonOperator;

        /// <summary>
        ///
        /// </summary>
        public QueryFilter(global::AI21.ComparisonOperator? value)
        {
            ComparisonOperator = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static QueryFilter FromComparisonOperator(global::AI21.ComparisonOperator? value) => new QueryFilter(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator QueryFilter(global::System.Collections.Generic.Dictionary<string, global::AI21.ComparisonOperator> value) => new QueryFilter((global::System.Collections.Generic.Dictionary<string, global::AI21.ComparisonOperator>?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::System.Collections.Generic.Dictionary<string, global::AI21.ComparisonOperator>?(QueryFilter @this) => @this.QueryFilterVariant2;

        /// <summary>
        ///
        /// </summary>
        public QueryFilter(global::System.Collections.Generic.Dictionary<string, global::AI21.ComparisonOperator>? value)
        {
            QueryFilterVariant2 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static QueryFilter FromQueryFilterVariant2(global::System.Collections.Generic.Dictionary<string, global::AI21.ComparisonOperator>? value) => new QueryFilter(value);

        /// <summary>
        ///
        /// </summary>
        public QueryFilter(
            global::AI21.ComparisonOperator? comparisonOperator,
            global::System.Collections.Generic.Dictionary<string, global::AI21.ComparisonOperator>? queryFilterVariant2
            )
        {
            ComparisonOperator = comparisonOperator;
            QueryFilterVariant2 = queryFilterVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            QueryFilterVariant2 as object ??
            ComparisonOperator as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            ComparisonOperator?.ToString() ??
            QueryFilterVariant2?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsComparisonOperator || IsQueryFilterVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::AI21.ComparisonOperator, TResult>? comparisonOperator = null,
            global::System.Func<global::System.Collections.Generic.Dictionary<string, global::AI21.ComparisonOperator>, TResult>? queryFilterVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (ComparisonOperator is { } __value0 && comparisonOperator != null)
            {
                return comparisonOperator(__value0);
            }
            else if (QueryFilterVariant2 is { } __value1 && queryFilterVariant2 != null)
            {
                return queryFilterVariant2(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::AI21.ComparisonOperator>? comparisonOperator = null,

            global::System.Action<global::System.Collections.Generic.Dictionary<string, global::AI21.ComparisonOperator>>? queryFilterVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (ComparisonOperator is { } __value0)
            {
                comparisonOperator?.Invoke(__value0);
            }
            else if (QueryFilterVariant2 is { } __value1)
            {
                queryFilterVariant2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::AI21.ComparisonOperator>? comparisonOperator = null,
            global::System.Action<global::System.Collections.Generic.Dictionary<string, global::AI21.ComparisonOperator>>? queryFilterVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (ComparisonOperator is { } __value0)
            {
                comparisonOperator?.Invoke(__value0);
            }
            else if (QueryFilterVariant2 is { } __value1)
            {
                queryFilterVariant2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                ComparisonOperator,
                typeof(global::AI21.ComparisonOperator),
                QueryFilterVariant2,
                typeof(global::System.Collections.Generic.Dictionary<string, global::AI21.ComparisonOperator>),
            };
            const int offset = unchecked((int)2166136261);
            const int prime = 16777619;
            static int HashCodeAggregator(int hashCode, object? value) => value == null
                ? (hashCode ^ 0) * prime
                : (hashCode ^ value.GetHashCode()) * prime;

            return global::System.Linq.Enumerable.Aggregate(fields, offset, HashCodeAggregator);
        }

        /// <summary>
        ///
        /// </summary>
        public bool Equals(QueryFilter other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::AI21.ComparisonOperator?>.Default.Equals(ComparisonOperator, other.ComparisonOperator) &&
                global::System.Collections.Generic.EqualityComparer<global::System.Collections.Generic.Dictionary<string, global::AI21.ComparisonOperator>?>.Default.Equals(QueryFilterVariant2, other.QueryFilterVariant2)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(QueryFilter obj1, QueryFilter obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<QueryFilter>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(QueryFilter obj1, QueryFilter obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is QueryFilter o && Equals(o);
        }
    }
}
