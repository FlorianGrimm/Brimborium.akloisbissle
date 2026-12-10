namespace Brimborium.Akloisbissle.SQLGeneration;

//SQLGenerator.GetSQLProcedureMerge
public static partial class StringBuilderExtension {
    extension(StringBuilder result) {
        public StringBuilder AppendLinesJoin(
            IEnumerable<string?> lines,
            string join = "",
            string prefix = "",
            string prefixFirst = "",
            string prefixMiddle = "",
            string prefixLast = "",
            string suffix = "",
            string suffixFirst = "",
            string suffixMiddle = "",
            string suffixLast = ""
            ) {
            var linesNotEmpty = lines.Where(line => !string.IsNullOrWhiteSpace(line)).ToList();
            var count = linesNotEmpty.Count;
            for (var index = 0; index < count; index++) {
                var line = linesNotEmpty[index];
                {
                    if (index == 0) {
                        result.Append(prefix).Append(prefixFirst);
                    } else if (index == (count - 1)) {
                        result.Append(prefix).Append(prefixLast);
                    } else {
                        result.Append(prefix).Append(prefixMiddle);
                    }
                }
                result.Append(line);
                {
                    if (index == 0) {
                        result.Append(suffixFirst).Append(suffix);
                    } else if (index == (count - 1)) {
                        result.Append(suffixLast).Append(suffix);
                    } else {
                        result.Append(suffixMiddle).Append(suffix);
                    }
                }
                {
                    if (index == (count - 1)) {
                        result.AppendLine();
                    } else {
                        result.Append(join).AppendLine();
                    }
                }
            }
            //
            return result;
        }

        public StringBuilder AppendLineCondition(
            bool condition,
            string line
            ) { 
            if (condition) {
                result.AppendLine(line);
            }
            return result;
        }

        public StringBuilder AppendLineNotNull<T>(
            T? value,
            Func<T, string?> fn
            ) {
            if (value is { }) {
                var line = fn(value);
                if (line is not null) {
                    result.AppendLine(line);
                }
            }
            return result;
        }
    }
}
