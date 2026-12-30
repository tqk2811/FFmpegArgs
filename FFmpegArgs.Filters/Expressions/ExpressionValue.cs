using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;

namespace FFmpegArgs.Filters.Expressions
{
#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member
    /// <summary>
    /// An expression of a filter option.<br></br>
    /// An interpolated string passed directly (<c>X($"iw*{0.5}")</c>) always writes numbers with a dot (needs C# 10 or later).
    /// A <see cref="string"/> built before that, such as <c>string s = $"{0.5}"</c>, <c>"iw*" + $"{0.5}"</c> <c>a ? $"{0.5}" : "1"</c> or <c>new ExpressionValue($"{0.5}")</c>,
    /// uses the current culture: build it with <see cref="FormattableString.Invariant(FormattableString)"/>.
    /// </summary>
    [InterpolatedStringHandler]
    public class ExpressionValue
    {
        readonly string? _value;
        readonly StringBuilder? _builder;

        public string Value
        {
            get
            {
                if (_builder is null) return _value!;
                string value = _builder.ToString();
                if (string.IsNullOrWhiteSpace(value)) throw new ArgumentNullException(nameof(value));
                return value;
            }
        }

        #region Called by the compiler for interpolated strings
        [EditorBrowsable(EditorBrowsableState.Never)]
        public ExpressionValue(int literalLength, int formattedCount)
        {
            _builder = new StringBuilder(literalLength + formattedCount * 8);
        }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void AppendLiteral(string value) => Append(value);
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void AppendFormatted<T>(T value) => AppendFormatted(value, 0, null);
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void AppendFormatted<T>(T value, string? format) => AppendFormatted(value, 0, format);
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void AppendFormatted<T>(T value, int alignment) => AppendFormatted(value, alignment, null);
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void AppendFormatted<T>(T value, int alignment, string? format)
        {
            string text = (value is IFormattable formattable
                ? formattable.ToString(format, CultureInfo.InvariantCulture)
                : value?.ToString()) ?? string.Empty;
            Append(alignment < 0 ? text.PadRight(-alignment) : text.PadLeft(alignment));
        }

        void Append(string text)
        {
            if (_builder is null) throw new InvalidOperationException("Only an interpolated string can be appended to.");
            _builder.Append(text);
        }
        #endregion

        public ExpressionValue(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) throw new ArgumentNullException(nameof(value));
            _value = value;
        }
        public ExpressionValue(UInt16 value)
        {
            _value = value.ToString(CultureInfo.InvariantCulture);
        }
        public ExpressionValue(UInt32 value)
        {
            _value = value.ToString(CultureInfo.InvariantCulture);
        }
        public ExpressionValue(UInt64 value)
        {
            _value = value.ToString(CultureInfo.InvariantCulture);
        }
#if NET7_0_OR_GREATER
        public ExpressionValue(UInt128 value)
        {
            _value = value.ToString(CultureInfo.InvariantCulture);
        }
#endif


        public ExpressionValue(Int16 value)
        {
            _value = value.ToString(CultureInfo.InvariantCulture);
        }
        public ExpressionValue(Int32 value)
        {
            _value = value.ToString(CultureInfo.InvariantCulture);
        }
        public ExpressionValue(Int64 value)
        {
            _value = value.ToString(CultureInfo.InvariantCulture);
        }
#if NET7_0_OR_GREATER
        public ExpressionValue(Int128 value)
        {
            _value = value.ToString(CultureInfo.InvariantCulture);
        }
#endif

        public ExpressionValue(float value)
        {
            _value = value.ToString(CultureInfo.InvariantCulture);
        }
        public ExpressionValue(double value)
        {
            _value = value.ToString(CultureInfo.InvariantCulture);
        }
        public ExpressionValue(decimal value)
        {
            _value = value.ToString(CultureInfo.InvariantCulture);
        }
        public ExpressionValue(Rational value)
        {
            _value = value.ToString();
        }

        public override string ToString() => this.Value;


        public static implicit operator ExpressionValue(string value) => new ExpressionValue(value);
        public static implicit operator ExpressionValue(FormattableString value) => new ExpressionValue(FormattableString.Invariant(value));
        public static implicit operator ExpressionValue(Int16 value) => new ExpressionValue(value);
        public static implicit operator ExpressionValue(Int32 value) => new ExpressionValue(value);
        public static implicit operator ExpressionValue(Int64 value) => new ExpressionValue(value);
#if NET7_0_OR_GREATER
        public static implicit operator ExpressionValue(Int128 value) => new ExpressionValue(value);
#endif
        public static implicit operator ExpressionValue(UInt16 value) => new ExpressionValue(value);
        public static implicit operator ExpressionValue(UInt32 value) => new ExpressionValue(value);
        public static implicit operator ExpressionValue(UInt64 value) => new ExpressionValue(value);
#if NET7_0_OR_GREATER
        public static implicit operator ExpressionValue(UInt128 value) => new ExpressionValue(value);
#endif
        public static implicit operator ExpressionValue(float value) => new ExpressionValue(value);
        public static implicit operator ExpressionValue(double value) => new ExpressionValue(value);
        public static implicit operator ExpressionValue(decimal value) => new ExpressionValue(value);
        public static implicit operator ExpressionValue(Rational value) => new ExpressionValue(value);


        public static explicit operator string(ExpressionValue expressionValue) => expressionValue.Value;
#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member
    }
}
